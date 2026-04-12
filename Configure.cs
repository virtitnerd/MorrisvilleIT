using System;
using System.Diagnostics;
using System.DirectoryServices;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MorrisvilleIT
{
    public partial class Configure : Form
    {
        private readonly Form _opener;
        private readonly string _username;
        private readonly string _password;

        // Drive letters and their UNC paths, in order
        private static readonly (string Letter, string UNC)[] Drives =
        {
            ("P", @"\\cisnts1\public"),
            ("Q", @"\\cisnts1\ag_nrc"),
            ("R", @"\\cisnts1\business"),
            ("S", @"\\cisnts1\lib_arts"),
            ("T", @"\\engernt1\sci_tech"),
        };

        // Per-user drives built at runtime
        private (string Letter, string UNC)[] UserDrives => new[]
        {
            ("U", $@"\\MyFiles\{_username}$"),
            ("W", $@"\\MyWebFiles\{_username}$"),
        };

        public Configure(Form parent, string username, string password)
        {
            InitializeComponent();
            _opener = parent;
            _username = username;
            _password = password;

            ldapName.Text = "Welcome " + GetUserFirstName(Main.Domain, username, password);
        }

        private string GetUserFirstName(string domain, string username, string password)
        {
            try
            {
                using (var entry = new DirectoryEntry("LDAP://" + domain, username, password))
                using (var search = new DirectorySearcher(entry))
                {
                    // Escape the username to prevent LDAP injection
                    search.Filter = $"(&(objectClass=user)(SAMAccountName={EscapeLdapFilter(username)}))";
                    search.PropertiesToLoad.Add("givenname");
                    SearchResult result = search.FindOne();
                    return result?.Properties["givenname"]?[0]?.ToString() ?? username;
                }
            }
            catch
            {
                return username;
            }
        }

        /// <summary>Escapes special characters in an LDAP filter value per RFC 4515.</summary>
        private static string EscapeLdapFilter(string value)
        {
            return value
                .Replace("\\", "\\5c")
                .Replace("*",  "\\2a")
                .Replace("(",  "\\28")
                .Replace(")",  "\\29")
                .Replace("\0", "\\00");
        }

        // Map all drives
        private async void Button1_Click(object sender, EventArgs e)
        {
            button1.Enabled = false;
            button2.Enabled = false;
            drives_progressbar.Value = 0;
            drives_progressbar.Maximum = 100;

            var allDrives = new System.Collections.Generic.List<(string Letter, string UNC)>(Drives);
            allDrives.AddRange(UserDrives);

            int increment = 100 / allDrives.Count;
            var tasks = new System.Collections.Generic.List<Task<uint>>();

            foreach (var (letter, unc) in allDrives)
                tasks.Add(NetworkHelper.MapDriveAsync(letter, unc, Main.DomainNetbios, _username, _password));

            foreach (var task in tasks)
            {
                await task;
                drives_progressbar.Value = Math.Min(drives_progressbar.Value + increment, 100);
            }

            drives_progressbar.Value = 100;
            button1.Enabled = true;
            button2.Enabled = true;
        }

        // Unmap all drives
        private async void Button2_Click(object sender, EventArgs e)
        {
            button1.Enabled = false;
            button2.Enabled = false;
            drives_progressbar.Value = 0;
            drives_progressbar.Maximum = 100;

            var allDrives = new System.Collections.Generic.List<(string Letter, string UNC)>(Drives);
            allDrives.AddRange(UserDrives);

            int increment = 100 / allDrives.Count;
            var tasks = new System.Collections.Generic.List<Task<uint>>();

            foreach (var (letter, _) in allDrives)
                tasks.Add(NetworkHelper.UnmapDriveAsync(letter));

            foreach (var task in tasks)
            {
                await task;
                drives_progressbar.Value = Math.Min(drives_progressbar.Value + increment, 100);
            }

            drives_progressbar.Value = 100;
            button1.Enabled = true;
            button2.Enabled = true;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            var print = new Printers(_username, _password);
            print.Show();
        }

        private async void button6_Click(object sender, EventArgs e)
        {
            await Task.Run(() =>
            {
                var vpnend = new Process
                {
                    StartInfo = new ProcessStartInfo
                    {
                        FileName = "rasdial.exe",
                        Arguments = "\"Morrisville\" /d",
                        UseShellExecute = false,
                        RedirectStandardOutput = true,
                        CreateNoWindow = true
                    }
                };
                vpnend.Start();
                vpnend.WaitForExit();
            });

            _opener.Show();
            Close();
        }

        private void webmail_btn_Click(object sender, EventArgs e)
        {
            Process.Start($"https://outlook.office365.com/owa/{_username}@morrisville.edu");
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var aboutBox = new AboutBox();
            aboutBox.Show();
        }

        private void Configure_Load(object sender, EventArgs e) { }
    }
}
