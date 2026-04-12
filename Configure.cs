using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.DirectoryServices;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MorrisvilleIT
{
    public partial class Configure : Form
    {
        private readonly Form _opener;
        private readonly string _username;
        private readonly string _password;

        private bool _vpnConnected;
        private bool _exitFromMenu;

        private List<SoftwareEntry> _softwareCatalog = new List<SoftwareEntry>();

        // Departmental shares mapped to fixed letters
        private static readonly (string Letter, string UNC)[] Drives =
        {
            ("P", @"\\cisnts1\public"),
            ("Q", @"\\cisnts1\ag_nrc"),
            ("R", @"\\cisnts1\business"),
            ("S", @"\\cisnts1\lib_arts"),
            ("T", @"\\engernt1\sci_tech"),
        };

        // Per-user shares built at runtime from the logged-in username
        private (string Letter, string UNC)[] UserDrives => new[]
        {
            ("U", $@"\\MyFiles\{_username}$"),
            ("W", $@"\\MyWebFiles\{_username}$"),
        };

        public Configure(Form parent, string username, string password)
        {
            InitializeComponent();
            _opener   = parent;
            _username = username;
            _password = password;

            // Assign the tray icon from the form's own icon (set via resources in Designer)
            notifyIcon1.Icon = this.Icon;

            ldapName.Text = "Welcome " + GetUserFirstName(Main.Domain, username, password);
        }

        // ─── Form lifecycle ────────────────────────────────────────────────────────

        private async void Configure_Load(object sender, EventArgs e)
        {
            // Initial VPN status check, then start the poll timer
            await UpdateVpnStatusAsync();
            vpnPollTimer.Start();

            // Load software catalog in background without blocking the form
            await LoadSoftwareCatalogAsync();
        }

        private void Configure_FormClosing(object sender, FormClosingEventArgs e)
        {
            // When the user clicks X, minimize to tray rather than closing —
            // unless the close was triggered by an explicit exit action.
            if (_exitFromMenu) return;

            e.Cancel = true;
            Hide();
            notifyIcon1.Visible = true;
            notifyIcon1.ShowBalloonTip(2000, "MorrisvilleIT", "Minimized to tray.", ToolTipIcon.Info);
        }

        // ─── Drive Mapping ─────────────────────────────────────────────────────────

        private async void Button1_Click(object sender, EventArgs e)
        {
            SetDriveButtonsEnabled(false);
            drives_progressbar.Value = 0;
            driveStatusLabel.Text = "Mapping drives...";
            driveStatusLabel.ForeColor = SystemColors.ControlText;

            var allDrives = AllDrives();
            int increment = 100 / allDrives.Count;
            var tasks = new List<(string Letter, Task<uint> Task)>();

            foreach (var (letter, unc) in allDrives)
                tasks.Add((letter, NetworkHelper.MapDriveAsync(letter, unc, Main.DomainNetbios, _username, _password)));

            var results = new Dictionary<string, uint>();
            foreach (var (letter, task) in tasks)
            {
                uint code = await task;
                results[letter] = code;
                drives_progressbar.Value = Math.Min(drives_progressbar.Value + increment, 100);
                if (code != 0)
                    Logger.Warn($"Drive map failed: {letter}: Win32 error {code}");
            }

            drives_progressbar.Value = 100;
            UpdateDriveStatusLabel(results, mapped: true);
            SetDriveButtonsEnabled(true);
        }

        private async void Button2_Click(object sender, EventArgs e)
        {
            SetDriveButtonsEnabled(false);
            drives_progressbar.Value = 0;
            driveStatusLabel.Text = "Removing drives...";
            driveStatusLabel.ForeColor = SystemColors.ControlText;

            var allDrives = AllDrives();
            int increment = 100 / allDrives.Count;
            var tasks = new List<(string Letter, Task<uint> Task)>();

            foreach (var (letter, _) in allDrives)
                tasks.Add((letter, NetworkHelper.UnmapDriveAsync(letter)));

            var results = new Dictionary<string, uint>();
            foreach (var (letter, task) in tasks)
            {
                uint code = await task;
                results[letter] = code;
                drives_progressbar.Value = Math.Min(drives_progressbar.Value + increment, 100);
            }

            drives_progressbar.Value = 100;
            UpdateDriveStatusLabel(results, mapped: false);
            SetDriveButtonsEnabled(true);
        }

        private List<(string Letter, string UNC)> AllDrives()
        {
            var all = new List<(string, string)>(Drives);
            all.AddRange(UserDrives);
            return all;
        }

        private void SetDriveButtonsEnabled(bool enabled)
        {
            button1.Enabled = enabled;
            button2.Enabled = enabled;
        }

        private void UpdateDriveStatusLabel(Dictionary<string, uint> results, bool mapped)
        {
            var failed = new List<string>();
            foreach (var kvp in results)
                if (kvp.Value != 0) failed.Add(kvp.Key);

            string verb = mapped ? "mapped" : "removed";
            int succeeded = results.Count - failed.Count;

            if (failed.Count == 0)
            {
                driveStatusLabel.Text = $"All {results.Count} drives {verb}.";
                driveStatusLabel.ForeColor = Color.Green;
            }
            else
            {
                driveStatusLabel.Text = $"{succeeded}/{results.Count} {verb}. Failed: {string.Join(", ", failed)}";
                driveStatusLabel.ForeColor = Color.Red;
            }
        }

        // ─── Software Installation ──────────────────────────────────────────────────

        private async Task LoadSoftwareCatalogAsync()
        {
            // Connect to the software share so the network CSV path is reachable
            await NetworkHelper.ConnectShareAsync(@"\\software", Main.DomainNetbios, _username, _password);

            _softwareCatalog = await Task.Run(() => SoftwareCatalog.Load());

            if (_softwareCatalog.Count > 0)
            {
                softwareList.Items.Clear();
                foreach (var entry in _softwareCatalog)
                    softwareList.Items.Add(entry.Name);
                softwareList.SelectedIndex = 0;
                groupBox2.Enabled = true;
            }
            else
            {
                groupBox2.Enabled = false;
            }
        }

        private async void button3_Click_1(object sender, EventArgs e)
        {
            if (softwareList.SelectedItem == null) return;

            string selection = softwareList.SelectedItem.ToString();
            SoftwareEntry entry = _softwareCatalog.Find(s => s.Name == selection);
            if (entry == null) return;

            button3.Enabled = false;
            button3.Text = "Installing...";

            bool success = await Task.Run(() => RunInstall(entry));

            button3.Text = "Install";
            button3.Enabled = true;

            if (success)
            {
                MessageBox.Show($"{entry.Name} launched successfully.", "Install", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Logger.Info($"Software install launched: {entry.Name}");
            }
            else
            {
                MessageBox.Show($"Failed to install {entry.Name}. Check the log for details.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static bool RunInstall(SoftwareEntry entry)
        {
            try
            {
                switch (entry.Type)
                {
                    case InstallType.Chocolatey:
                        return RunAndWait("choco.exe", entry.Command.Substring("choco ".Length));

                    case InstallType.Winget:
                        return RunAndWait("winget.exe", entry.Command.Substring("winget ".Length));

                    default: // NetworkExe — launch the installer and return immediately;
                             // the installer manages its own UI and may take a long time.
                        var proc = new Process
                        {
                            StartInfo = new ProcessStartInfo
                            {
                                FileName        = entry.Command,
                                UseShellExecute = true
                            }
                        };
                        proc.Start();
                        return true;
                }
            }
            catch (Exception ex)
            {
                Logger.Error($"Install exception for '{entry.Name}': {ex.Message}");
                return false;
            }
        }

        private static bool RunAndWait(string fileName, string arguments)
        {
            var proc = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName               = fileName,
                    Arguments              = arguments,
                    UseShellExecute        = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError  = true,
                    CreateNoWindow         = true
                }
            };
            proc.Start();
            string stderr = proc.StandardError.ReadToEnd();
            proc.WaitForExit();

            if (proc.ExitCode != 0)
                Logger.Error($"RunAndWait '{fileName}' exit={proc.ExitCode} stderr={stderr}");

            return proc.ExitCode == 0;
        }

        // ─── VPN Status & Reconnect ────────────────────────────────────────────────

        private async void vpnPollTimer_Tick(object sender, EventArgs e) =>
            await UpdateVpnStatusAsync();

        private async Task UpdateVpnStatusAsync()
        {
            _vpnConnected = await Task.Run(() =>
            {
                try
                {
                    var result = new System.Net.NetworkInformation.Ping().Send(Main.Domain);
                    return result.Status == System.Net.NetworkInformation.IPStatus.Success;
                }
                catch { return false; }
            });

            if (_vpnConnected)
            {
                vpnStatusLabel.Text      = "VPN: Connected";
                vpnStatusLabel.ForeColor = Color.Green;
                button6.Text             = "Disconnect";
            }
            else
            {
                vpnStatusLabel.Text      = "VPN: Disconnected";
                vpnStatusLabel.ForeColor = Color.Red;
                button6.Text             = "Reconnect";
            }
        }

        private async void button6_Click(object sender, EventArgs e)
        {
            button6.Enabled = false;

            if (_vpnConnected)
            {
                // Disconnect and return to the login screen
                await DisconnectVpnAsync();
                Logger.Info("VPN disconnected by user.");
                vpnPollTimer.Stop();
                _exitFromMenu = true;
                notifyIcon1.Visible = false;
                _opener.Show();
                Close();
            }
            else
            {
                // Reconnect in place
                vpnStatusLabel.Text      = "VPN: Connecting...";
                vpnStatusLabel.ForeColor = Color.Orange;

                bool connected = await Task.Run(() =>
                {
                    var proc = new Process
                    {
                        StartInfo = new ProcessStartInfo
                        {
                            FileName               = "rasdial.exe",
                            Arguments              = $"\"Morrisville\" \"{_username}\" \"{_password}\"",
                            UseShellExecute        = false,
                            RedirectStandardOutput = true,
                            CreateNoWindow         = true
                        }
                    };
                    proc.Start();
                    string output = proc.StandardOutput.ReadToEnd();
                    proc.WaitForExit();
                    return output.Contains("Successfully connected to");
                });

                Logger.Info(connected ? "VPN reconnected successfully." : "VPN reconnect failed.");
                await UpdateVpnStatusAsync();
                button6.Enabled = true;
            }
        }

        private Task DisconnectVpnAsync() => Task.Run(() =>
        {
            var proc = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName        = "rasdial.exe",
                    Arguments       = "\"Morrisville\" /d",
                    UseShellExecute = false,
                    CreateNoWindow  = true
                }
            };
            proc.Start();
            proc.WaitForExit();
        });

        // ─── Printers & Webmail ─────────────────────────────────────────────────────

        private void button5_Click(object sender, EventArgs e)
        {
            new Printers(_username, _password).Show();
        }

        private void webmail_btn_Click(object sender, EventArgs e)
        {
            Process.Start($"https://outlook.office365.com/owa/{_username}@morrisville.edu");
        }

        // ─── File Menu ──────────────────────────────────────────────────────────────

        private void settingsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (var form = new SettingsForm())
                form.ShowDialog(this);
        }

        private async void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_vpnConnected)
            {
                var answer = MessageBox.Show(
                    "Disconnect VPN and exit?",
                    "Confirm Exit",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);
                if (answer != DialogResult.Yes) return;

                await DisconnectVpnAsync();
            }

            _exitFromMenu = true;
            notifyIcon1.Visible = false;
            Application.Exit();
        }

        // ─── About ─────────────────────────────────────────────────────────────────

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new AboutBox().Show();
        }

        // ─── System Tray ───────────────────────────────────────────────────────────

        private void notifyIcon1_DoubleClick(object sender, EventArgs e) => RestoreFromTray();

        private void trayOpenMenuItem_Click(object sender, EventArgs e) => RestoreFromTray();

        private void trayMapDrivesMenuItem_Click(object sender, EventArgs e)
        {
            RestoreFromTray();
            Button1_Click(sender, e);
        }

        private void trayPrintersMenuItem_Click(object sender, EventArgs e)
        {
            RestoreFromTray();
            button5_Click(sender, e);
        }

        private async void trayDisconnectMenuItem_Click(object sender, EventArgs e)
        {
            vpnPollTimer.Stop();
            await DisconnectVpnAsync();
            Logger.Info("VPN disconnected from tray exit.");
            _exitFromMenu = true;
            notifyIcon1.Visible = false;
            Application.Exit();
        }

        private void RestoreFromTray()
        {
            Show();
            WindowState = FormWindowState.Normal;
            Activate();
            notifyIcon1.Visible = false;
        }

        // ─── LDAP helpers ───────────────────────────────────────────────────────────

        private string GetUserFirstName(string domain, string username, string password)
        {
            try
            {
                using (var entry = new DirectoryEntry("LDAP://" + domain, username, password))
                using (var search = new DirectorySearcher(entry))
                {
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
    }
}
