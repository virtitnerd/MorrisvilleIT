using Octokit;
using System;
using System.Net;
using System.Reflection;
using System.Windows.Forms;

namespace MorrisvilleIT
{
    public partial class Updater : Form
    {
        public Updater()
        {
            InitializeComponent();
            _ = CheckGitHubNewerVersionAsync();
        }

        private async System.Threading.Tasks.Task CheckGitHubNewerVersionAsync()
        {
            try
            {
                var client = new GitHubClient(new ProductHeaderValue("MorrisvilleIT"));
                var releases = await client.Repository.Release.GetAll("colin0998", "MorrisvilleIT");
                if (releases == null || releases.Count == 0) return;

                // Read the running assembly's version rather than hardcoding it
                Version localVersion = Assembly.GetExecutingAssembly().GetName().Version;
                Version latestVersion = new Version(releases[0].TagName);

                if (localVersion.CompareTo(latestVersion) < 0)
                {
                    CurrentVersion.Text += localVersion.ToString();
                    LatestVersion.Text += releases[0].TagName;
                    ReleaseNotesText.Text = releases[0].Body;
                    DownloadURL.Text = releases[0].Assets[0].BrowserDownloadUrl;
                    Show();
                }
            }
            catch
            {
                // Update check failing is non-fatal — silently skip
            }
        }

        private void btnDownload_Click(object sender, EventArgs e)
        {
            var dialog = new SaveFileDialog
            {
                Filter = "exe files (*.exe)|*.exe",
                FileName = "MorrisvilleIT"
            };

            if (dialog.ShowDialog() != DialogResult.OK) return;

#pragma warning disable SYSLIB0014 // WebClient is available on .NET Framework 4.7
            var wClient = new WebClient();
#pragma warning restore SYSLIB0014
            wClient.DownloadProgressChanged += (s, args) =>
            {
                BeginInvoke((MethodInvoker)delegate
                {
                    double pct = (double)args.BytesReceived / args.TotalBytesToReceive * 100;
                    DownloadProgress.Value = (int)Math.Truncate(pct);
                });
            };
            wClient.DownloadFileAsync(new Uri(DownloadURL.Text), dialog.FileName);
        }
    }
}
