using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace MorrisvilleIT
{
    /// <summary>
    /// Simple settings dialog. Built entirely in code — no Designer file needed.
    /// </summary>
    internal class SettingsForm : Form
    {
        public SettingsForm()
        {
            Text = "Settings";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox    = false;
            MinimizeBox    = false;
            ShowInTaskbar  = false;
            StartPosition  = FormStartPosition.CenterParent;
            ClientSize     = new Size(320, 220);

            // ── Credentials group ────────────────────────────────────────────
            var credGroup = new GroupBox
            {
                Text     = "Saved Credentials",
                Location = new Point(10, 10),
                Size     = new Size(298, 90)
            };

            var (savedUser, _) = CredentialManager.Load();
            var credUserLabel = new Label
            {
                Text     = savedUser != null ? $"Saved username: {savedUser}" : "No credentials saved.",
                Location = new Point(10, 22),
                AutoSize = true
            };

            var clearBtn = new Button
            {
                Text     = "Clear Saved Credentials",
                Location = new Point(10, 50),
                Size     = new Size(185, 28)
            };
            clearBtn.Click += (s, e) =>
            {
                CredentialManager.Delete();
                credUserLabel.Text = "No credentials saved.";
                Logger.Info("Settings: user cleared saved credentials.");
            };

            credGroup.Controls.AddRange(new Control[] { credUserLabel, clearBtn });

            // ── Logging group ────────────────────────────────────────────────
            var logGroup = new GroupBox
            {
                Text     = "Logging",
                Location = new Point(10, 112),
                Size     = new Size(298, 88)
            };

            var logPathBox = new TextBox
            {
                Text      = Logger.LogFilePath,
                Location  = new Point(10, 22),
                Size      = new Size(275, 22),
                ReadOnly  = true,
                BackColor = SystemColors.Control
            };

            var openLogBtn = new Button
            {
                Text     = "Open Log Folder",
                Location = new Point(10, 52),
                Size     = new Size(135, 28)
            };
            openLogBtn.Click += (s, e) =>
            {
                try
                {
                    string dir = Path.GetDirectoryName(Logger.LogFilePath);
                    if (Directory.Exists(dir))
                        Process.Start("explorer.exe", dir);
                }
                catch { }
            };

            logGroup.Controls.AddRange(new Control[] { logPathBox, openLogBtn });

            Controls.AddRange(new Control[] { credGroup, logGroup });
        }
    }
}
