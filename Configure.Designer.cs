namespace MorrisvilleIT
{
    partial class Configure
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Configure));

            // ── Control declarations ──────────────────────────────────────────────
            this.button1                   = new System.Windows.Forms.Button();
            this.button2                   = new System.Windows.Forms.Button();
            this.groupBox1                 = new System.Windows.Forms.GroupBox();
            this.drives_progressbar        = new System.Windows.Forms.ProgressBar();
            this.driveStatusLabel          = new System.Windows.Forms.Label();
            this.groupBox2                 = new System.Windows.Forms.GroupBox();
            this.button3                   = new System.Windows.Forms.Button();
            this.softwareList              = new System.Windows.Forms.ComboBox();
            this.button5                   = new System.Windows.Forms.Button();
            this.button6                   = new System.Windows.Forms.Button();
            this.groupBox3                 = new System.Windows.Forms.GroupBox();
            this.webmail_btn               = new System.Windows.Forms.Button();
            this.groupBox4                 = new System.Windows.Forms.GroupBox();
            this.ldapName                  = new System.Windows.Forms.Label();
            this.vpnStatusLabel            = new System.Windows.Forms.Label();
            this.menuStrip1                = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem1    = new System.Windows.Forms.ToolStripMenuItem();
            this.settingsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exitToolStripMenuItem     = new System.Windows.Forms.ToolStripMenuItem();
            this.aboutToolStripMenuItem    = new System.Windows.Forms.ToolStripMenuItem();
            this.trayContextMenuStrip      = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.trayOpenMenuItem          = new System.Windows.Forms.ToolStripMenuItem();
            this.trayMapDrivesMenuItem     = new System.Windows.Forms.ToolStripMenuItem();
            this.trayPrintersMenuItem      = new System.Windows.Forms.ToolStripMenuItem();
            this.trayDisconnectMenuItem    = new System.Windows.Forms.ToolStripMenuItem();
            this.notifyIcon1               = new System.Windows.Forms.NotifyIcon(this.components);
            this.vpnPollTimer              = new System.Windows.Forms.Timer(this.components);

            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.trayContextMenuStrip.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();

            // ── button1 — Map Network Drives ─────────────────────────────────────
            this.button1.Location = new System.Drawing.Point(11, 21);
            this.button1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(172, 54);
            this.button1.TabIndex = 0;
            this.button1.Text = "Map Network Drives";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.Button1_Click);

            // ── button2 — Remove Network Drives ──────────────────────────────────
            this.button2.Location = new System.Drawing.Point(11, 81);
            this.button2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(172, 54);
            this.button2.TabIndex = 1;
            this.button2.Text = "Remove Network Drives";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.Button2_Click);

            // ── drives_progressbar ────────────────────────────────────────────────
            this.drives_progressbar.Location = new System.Drawing.Point(11, 142);
            this.drives_progressbar.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.drives_progressbar.Maximum = 100;
            this.drives_progressbar.Name = "drives_progressbar";
            this.drives_progressbar.Size = new System.Drawing.Size(172, 23);
            this.drives_progressbar.TabIndex = 2;

            // ── driveStatusLabel — per-drive result summary ───────────────────────
            this.driveStatusLabel.Location = new System.Drawing.Point(11, 168);
            this.driveStatusLabel.Name = "driveStatusLabel";
            this.driveStatusLabel.Size = new System.Drawing.Size(172, 22);
            this.driveStatusLabel.TabIndex = 11;
            this.driveStatusLabel.Text = "";
            this.driveStatusLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // ── groupBox1 — Drive Mapping ─────────────────────────────────────────
            this.groupBox1.Controls.Add(this.drives_progressbar);
            this.groupBox1.Controls.Add(this.driveStatusLabel);
            this.groupBox1.Controls.Add(this.button1);
            this.groupBox1.Controls.Add(this.button2);
            this.groupBox1.Location = new System.Drawing.Point(12, 131);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox1.Size = new System.Drawing.Size(188, 200);
            this.groupBox1.TabIndex = 3;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Drive Mapping";

            // ── button3 — Install Software ────────────────────────────────────────
            this.button3.Location = new System.Drawing.Point(141, 16);
            this.button3.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(95, 33);
            this.button3.TabIndex = 9;
            this.button3.Text = "Install";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click_1);

            // ── softwareList ──────────────────────────────────────────────────────
            this.softwareList.Location = new System.Drawing.Point(5, 21);
            this.softwareList.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.softwareList.Name = "softwareList";
            this.softwareList.Size = new System.Drawing.Size(130, 24);
            this.softwareList.TabIndex = 10;

            // ── groupBox2 — Software (enabled; populated at runtime) ──────────────
            this.groupBox2.Controls.Add(this.button3);
            this.groupBox2.Controls.Add(this.softwareList);
            this.groupBox2.Location = new System.Drawing.Point(12, 337);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox2.Size = new System.Drawing.Size(241, 64);
            this.groupBox2.TabIndex = 4;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Software";

            // ── button5 — Printers ────────────────────────────────────────────────
            this.button5.Location = new System.Drawing.Point(259, 273);
            this.button5.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(107, 44);
            this.button5.TabIndex = 4;
            this.button5.Text = "Printers";
            this.button5.UseVisualStyleBackColor = true;
            this.button5.Click += new System.EventHandler(this.button5_Click);

            // ── button6 — Disconnect / Reconnect (text toggled at runtime) ────────
            this.button6.Location = new System.Drawing.Point(247, 20);
            this.button6.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button6.Name = "button6";
            this.button6.Size = new System.Drawing.Size(109, 46);
            this.button6.TabIndex = 6;
            this.button6.Text = "Disconnect";
            this.button6.UseVisualStyleBackColor = true;
            this.button6.Click += new System.EventHandler(this.button6_Click);

            // ── webmail_btn ───────────────────────────────────────────────────────
            this.webmail_btn.BackgroundImage = global::MorrisvilleIT.Properties.Resources.webmail_logo;
            this.webmail_btn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.webmail_btn.Location = new System.Drawing.Point(9, 21);
            this.webmail_btn.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.webmail_btn.Name = "webmail_btn";
            this.webmail_btn.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.webmail_btn.Size = new System.Drawing.Size(115, 107);
            this.webmail_btn.TabIndex = 8;
            this.webmail_btn.UseVisualStyleBackColor = true;
            this.webmail_btn.Click += new System.EventHandler(this.webmail_btn_Click);

            // ── groupBox3 — Webmail ───────────────────────────────────────────────
            this.groupBox3.Controls.Add(this.webmail_btn);
            this.groupBox3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox3.Location = new System.Drawing.Point(244, 131);
            this.groupBox3.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox3.Size = new System.Drawing.Size(131, 135);
            this.groupBox3.TabIndex = 7;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Webmail";

            // ── ldapName — welcome label ──────────────────────────────────────────
            this.ldapName.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.ldapName.AutoSize = true;
            this.ldapName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ldapName.Location = new System.Drawing.Point(7, 18);
            this.ldapName.MaximumSize = new System.Drawing.Size(230, 50);
            this.ldapName.Name = "ldapName";
            this.ldapName.Size = new System.Drawing.Size(91, 20);
            this.ldapName.TabIndex = 7;
            this.ldapName.Text = "Welcome...";
            this.ldapName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // ── vpnStatusLabel — live VPN state indicator ─────────────────────────
            this.vpnStatusLabel.Location = new System.Drawing.Point(7, 48);
            this.vpnStatusLabel.Name = "vpnStatusLabel";
            this.vpnStatusLabel.Size = new System.Drawing.Size(230, 20);
            this.vpnStatusLabel.TabIndex = 12;
            this.vpnStatusLabel.Text = "VPN: Checking...";

            // ── groupBox4 — Connection Status ─────────────────────────────────────
            this.groupBox4.Controls.Add(this.ldapName);
            this.groupBox4.Controls.Add(this.vpnStatusLabel);
            this.groupBox4.Controls.Add(this.button6);
            this.groupBox4.Location = new System.Drawing.Point(12, 33);
            this.groupBox4.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox4.Size = new System.Drawing.Size(363, 92);
            this.groupBox4.TabIndex = 8;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Connection Status";

            // ── Tray context menu items ───────────────────────────────────────────
            this.trayOpenMenuItem.Name = "trayOpenMenuItem";
            this.trayOpenMenuItem.Text = "Open Dashboard";
            this.trayOpenMenuItem.Click += new System.EventHandler(this.trayOpenMenuItem_Click);

            this.trayMapDrivesMenuItem.Name = "trayMapDrivesMenuItem";
            this.trayMapDrivesMenuItem.Text = "Map Drives";
            this.trayMapDrivesMenuItem.Click += new System.EventHandler(this.trayMapDrivesMenuItem_Click);

            this.trayPrintersMenuItem.Name = "trayPrintersMenuItem";
            this.trayPrintersMenuItem.Text = "Printers";
            this.trayPrintersMenuItem.Click += new System.EventHandler(this.trayPrintersMenuItem_Click);

            this.trayDisconnectMenuItem.Name = "trayDisconnectMenuItem";
            this.trayDisconnectMenuItem.Text = "Disconnect && Exit";
            this.trayDisconnectMenuItem.Click += new System.EventHandler(this.trayDisconnectMenuItem_Click);

            // ── trayContextMenuStrip ──────────────────────────────────────────────
            this.trayContextMenuStrip.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.trayContextMenuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[]
            {
                this.trayOpenMenuItem,
                new System.Windows.Forms.ToolStripSeparator(),
                this.trayMapDrivesMenuItem,
                this.trayPrintersMenuItem,
                new System.Windows.Forms.ToolStripSeparator(),
                this.trayDisconnectMenuItem
            });
            this.trayContextMenuStrip.Name = "trayContextMenuStrip";

            // ── notifyIcon1 — system tray icon ────────────────────────────────────
            this.notifyIcon1.ContextMenuStrip = this.trayContextMenuStrip;
            this.notifyIcon1.Text = "MorrisvilleIT";
            this.notifyIcon1.Visible = false;
            this.notifyIcon1.DoubleClick += new System.EventHandler(this.notifyIcon1_DoubleClick);

            // ── vpnPollTimer — polls VPN state every 10 seconds ───────────────────
            this.vpnPollTimer.Interval = 10000;
            this.vpnPollTimer.Tick += new System.EventHandler(this.vpnPollTimer_Tick);

            // ── File menu items ───────────────────────────────────────────────────
            this.settingsToolStripMenuItem.Name = "settingsToolStripMenuItem";
            this.settingsToolStripMenuItem.Text = "Settings...";
            this.settingsToolStripMenuItem.Click += new System.EventHandler(this.settingsToolStripMenuItem_Click);

            this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            this.exitToolStripMenuItem.Text = "Exit";
            this.exitToolStripMenuItem.Click += new System.EventHandler(this.exitToolStripMenuItem_Click);

            this.fileToolStripMenuItem1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[]
            {
                this.settingsToolStripMenuItem,
                new System.Windows.Forms.ToolStripSeparator(),
                this.exitToolStripMenuItem
            });
            this.fileToolStripMenuItem1.Name = "fileToolStripMenuItem1";
            this.fileToolStripMenuItem1.Size = new System.Drawing.Size(46, 24);
            this.fileToolStripMenuItem1.Text = "File";

            // ── About menu item ───────────────────────────────────────────────────
            this.aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            this.aboutToolStripMenuItem.Size = new System.Drawing.Size(64, 24);
            this.aboutToolStripMenuItem.Text = "About";
            this.aboutToolStripMenuItem.Click += new System.EventHandler(this.aboutToolStripMenuItem_Click);

            // ── menuStrip1 ────────────────────────────────────────────────────────
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[]
            {
                this.fileToolStripMenuItem1,
                this.aboutToolStripMenuItem
            });
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(387, 28);
            this.menuStrip1.TabIndex = 10;
            this.menuStrip1.Text = "menuStrip1";

            // ── Configure form ────────────────────────────────────────────────────
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(387, 415);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.button5);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.MaximizeBox = false;
            this.Name = "Configure";
            this.Text = "Dashboard";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Configure_FormClosing);
            this.Load += new System.EventHandler(this.Configure_Load);

            this.groupBox1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.trayContextMenuStrip.ResumeLayout(false);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.Button button6;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.ComboBox softwareList;
        private System.Windows.Forms.ProgressBar drives_progressbar;
        private System.Windows.Forms.Label driveStatusLabel;
        private System.Windows.Forms.Button webmail_btn;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.Label ldapName;
        private System.Windows.Forms.Label vpnStatusLabel;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem settingsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem aboutToolStripMenuItem;
        private System.Windows.Forms.ContextMenuStrip trayContextMenuStrip;
        private System.Windows.Forms.ToolStripMenuItem trayOpenMenuItem;
        private System.Windows.Forms.ToolStripMenuItem trayMapDrivesMenuItem;
        private System.Windows.Forms.ToolStripMenuItem trayPrintersMenuItem;
        private System.Windows.Forms.ToolStripMenuItem trayDisconnectMenuItem;
        private System.Windows.Forms.NotifyIcon notifyIcon1;
        private System.Windows.Forms.Timer vpnPollTimer;
    }
}
