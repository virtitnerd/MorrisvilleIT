using System;
using System.Diagnostics;
using System.DirectoryServices.Protocols;
using System.Net;
using System.Net.NetworkInformation;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MorrisvilleIT
{
    public partial class Main : Form
    {
        internal const string Domain = "csntprod.morrisville.edu";
        internal const string DomainNetbios = "CSNTPROD";

        private string _username;
        private string _password;

        public Main()
        {
            InitializeComponent();
        }

        private async void Main_Load(object sender, EventArgs e)
        {
            // Load remembered credentials before doing any network work
            var (savedUser, savedPass) = CredentialManager.Load();
            if (savedUser != null)
            {
                msc_username.Text = savedUser;
                msc_password.Text = savedPass;
                checkBoxRememberMe.Checked = true;
            }

            // Run startup checks without blocking the UI thread
            connectionstatus_text.Text = "Checking FortiClient...";
            await EnsureFortiClientInstalledAsync();

            connectionstatus_text.Text = "Checking VPN profile...";
            await EnsureVpnProfileExistsAsync();

            connectionstatus_text.Text = "Enter your username to login";

            // Check for updates in the background — don't block login
            _ = new Updater();
        }

        private void Button2_Click(object sender, EventArgs e)
        {
            msc_username.Text = string.Empty;
            msc_password.Text = string.Empty;
            connectionstatus_text.Text = "Enter your username to login";
        }

        private async void Button1_Click(object sender, EventArgs e)
        {
            _username = msc_username.Text.Trim();
            _password = msc_password.Text;

            if (string.IsNullOrEmpty(_username) || string.IsNullOrEmpty(_password))
            {
                connectionstatus_text.Text = "Invalid Login. Please check your username and password.";
                return;
            }

            // Disable the login button while working
            button1.Enabled = false;

            if (!await PingTestAsync())
            {
                connectionstatus_text.Text = "Connecting to VPN...";
                bool connected = await ConnectVpnAsync(_username, _password);
                if (!connected)
                {
                    connectionstatus_text.Text = "Invalid Login. Please check your username and password.";
                    button1.Enabled = true;
                    return;
                }
            }

            connectionstatus_text.Text = "Verifying credentials...";
            await LDAPConnectAsync(Domain, _username, _password);

            button1.Enabled = true;
        }

        private async Task<bool> PingTestAsync()
        {
            return await Task.Run(() =>
            {
                try
                {
                    var result = new Ping().Send(Domain);
                    return result.Status == IPStatus.Success;
                }
                catch
                {
                    return false;
                }
            });
        }

        private async Task<bool> ConnectVpnAsync(string username, string password)
        {
            return await Task.Run(() =>
            {
                // rasdial is the only supported way to programmatically trigger a
                // third-party VPN plugin connection on Windows — WMI/RASAPI don't
                // support plugin-based connections like FortiClient.
                var vpnstart = new Process
                {
                    StartInfo = new ProcessStartInfo
                    {
                        FileName = "rasdial.exe",
                        Arguments = $"\"Morrisville\" \"{username}\" \"{password}\"",
                        UseShellExecute = false,
                        RedirectStandardOutput = true,
                        CreateNoWindow = true
                    }
                };
                vpnstart.Start();
                string output = vpnstart.StandardOutput.ReadToEnd();
                vpnstart.WaitForExit();
                return output.Contains("Successfully connected to");
            });
        }

        private async Task LDAPConnectAsync(string domain, string username, string password)
        {
            try
            {
                await Task.Run(() =>
                {
                    var connection = new LdapConnection(domain)
                    {
                        Credential = new NetworkCredential(username, password)
                    };
                    connection.Bind();
                });

                // Persist or clear Remember Me
                if (checkBoxRememberMe.Checked)
                    CredentialManager.Save(username, password);
                else
                    CredentialManager.Delete();

                var config = new Configure(this, username, password);
                Hide();
                config.Show();
            }
            catch (LdapException lexc)
            {
                connectionstatus_text.Text = LdapErrorMessage(lexc.ServerErrorMessage);
            }
            catch (Exception exc)
            {
                connectionstatus_text.Text = "Error: " + exc.Message;
            }
        }

        private static string LdapErrorMessage(string serverError)
        {
            if (serverError.Contains("52e")) return "Invalid Login. Please check your username and password.";
            if (serverError.Contains("530") || serverError.Contains("531")) return "Unable to login at this time. Contact the Help Desk.";
            if (serverError.Contains("532")) return "Your password has expired. Please login to WebForStudents and change your password.";
            if (serverError.Contains("533")) return "Your account is disabled. Contact the Help Desk.";
            if (serverError.Contains("701")) return "Your account has expired. Contact the Help Desk.";
            if (serverError.Contains("773")) return "You must reset your password. Please login to Office 365 to reset it.";
            if (serverError.Contains("775")) return "Your account is locked. Contact the Help Desk.";
            return "Login error. Contact the Help Desk.";
        }

        private async Task EnsureFortiClientInstalledAsync()
        {
            bool installed = await Task.Run(() =>
            {
                var check = new Process
                {
                    StartInfo = new ProcessStartInfo
                    {
                        FileName = "powershell.exe",
                        Arguments = "Get-AppxPackage -Name FortinetInc.FortiClient",
                        UseShellExecute = false,
                        RedirectStandardOutput = true,
                        CreateNoWindow = true
                    }
                };
                check.Start();
                string output = check.StandardOutput.ReadToEnd();
                check.WaitForExit();
                return !string.IsNullOrWhiteSpace(output);
            });

            if (installed) return;

            connectionstatus_text.Text = "Installing FortiClient...";
            bool success = await Task.Run(() =>
            {
                // winget installs from the MS Store (ID: 9WZDNCRDH6MC), always gets the latest version
                var install = new Process
                {
                    StartInfo = new ProcessStartInfo
                    {
                        FileName = "winget.exe",
                        Arguments = "install --id 9WZDNCRDH6MC --silent --accept-package-agreements --accept-source-agreements",
                        UseShellExecute = false,
                        RedirectStandardOutput = true,
                        RedirectStandardError = true,
                        CreateNoWindow = true
                    }
                };
                install.Start();
                install.WaitForExit();
                return install.ExitCode == 0;
            });

            if (!success)
            {
                MessageBox.Show(
                    "FortiClient failed to install. Please check your internet connection and try again.",
                    "Installation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                Application.Exit();
            }
        }

        private async Task EnsureVpnProfileExistsAsync()
        {
            await Task.Run(() =>
            {
                var check = new Process
                {
                    StartInfo = new ProcessStartInfo
                    {
                        FileName = "powershell.exe",
                        Arguments = "Get-VpnConnection -Name 'Morrisville'",
                        UseShellExecute = false,
                        RedirectStandardError = true,
                        CreateNoWindow = true
                    }
                };
                check.Start();
                string error = check.StandardError.ReadToEnd();
                check.WaitForExit();

                if (!error.Contains("was not found")) return;

                var add = new Process
                {
                    StartInfo = new ProcessStartInfo
                    {
                        FileName = "powershell.exe",
                        Arguments = "Add-VpnConnection -Name 'Morrisville' -ServerAddress 'mustangvpn.morrisville.edu' " +
                                    "-PlugInApplicationID 'FortinetInc.FortiClient_sq9g7krz3c65j' " +
                                    "-CustomConfiguration '<xml></xml>' -SplitTunneling -RememberCredential",
                        UseShellExecute = false,
                        RedirectStandardOutput = true,
                        CreateNoWindow = true
                    }
                };
                add.Start();
                add.WaitForExit();
            });
        }

        private void msc_username_TextChanged(object sender, EventArgs e)
        {
            connectionstatus_text.Text = msc_username.Text.Length > 0
                ? "Enter your password to login"
                : "Enter your username to login";
        }

        private void msc_password_TextChanged(object sender, EventArgs e)
        {
            connectionstatus_text.Text = msc_password.Text.Length > 0
                ? "Press Login to proceed"
                : "Enter your password to login";
        }
    }
}
