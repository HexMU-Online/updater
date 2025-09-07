using System;
using System.IO;
using System.Net;
using System.IO.Compression;
using System.Windows.Forms;
using System.Drawing;

class Updater : Form
{
    ProgressBar progressBar;
    Label statusLabel;
    PictureBox logo;

    string versionUrl = "http://hexmu.com/update/version.txt";
    string localVersionFile = "version.txt";
    string updateZipUrl = "http://hexmu.com/update/files.zip";
    string tempZip = "update.zip";
    string clientPath = AppDomain.CurrentDomain.BaseDirectory;

    public Updater()
    {
        Text = "HexMU Online Updater";
        Size = new Size(400, 200);
        BackColor = Color.FromArgb(30, 30, 30);

        logo = new PictureBox()
        {
            Image = Image.FromFile("hexmu-logo.png"),
            SizeMode = PictureBoxSizeMode.Zoom,
            Anchor = AnchorStyles.Top
        };
        Controls.Add(logo);

        statusLabel = new Label()
        {
            Text = "Checking for updates...",
            AutoSize = true,
            ForeColor = Color.White,
            TextAlign = ContentAlignment.MiddleCenter,
            Anchor = AnchorStyles.Top
        };
        Controls.Add(statusLabel);

        progressBar = new ProgressBar()
        {
            Dock = DockStyle.Bottom,
            Minimum = 0,
            Maximum = 100,
            ForeColor = Color.Lime,
            BackColor = Color.Gray
        };
        Controls.Add(progressBar);

        void CenterControls()
        {
            int maxWidth = this.ClientSize.Width / 2;
            int maxHeight = this.ClientSize.Height / 3;
            double ratio = Math.Min((double)maxWidth / logo.Image.Width, (double)maxHeight / logo.Image.Height);
            logo.Width = (int)(logo.Image.Width * ratio);
            logo.Height = (int)(logo.Image.Height * ratio);

            logo.Left = (this.ClientSize.Width - logo.Width) / 2;
            logo.Top = 10;

            statusLabel.Left = (this.ClientSize.Width - statusLabel.PreferredWidth) / 2;
            statusLabel.Top = logo.Bottom + 10;
        }
        CenterControls();
        this.Resize += (s, e) => CenterControls();

        Load += async (s, e) =>
        {
            using (WebClient wc = new WebClient())
            {
                string serverVersion = (await wc.DownloadStringTaskAsync(versionUrl + "?v=" + Guid.NewGuid())).Trim();
                string localVersion = File.Exists(localVersionFile) ? File.ReadAllText(localVersionFile).Trim() : "0";

                if (serverVersion != localVersion)
                {
                    statusLabel.Text = "Downloading update...";
                    CenterControls();
                    wc.DownloadProgressChanged += (ws, ev) => progressBar.Value = ev.ProgressPercentage;
                    await wc.DownloadFileTaskAsync(new Uri(updateZipUrl + "?v=" + Guid.NewGuid()), tempZip);

                    statusLabel.Text = "Extracting update...";
                    CenterControls();
                    ZipFile.ExtractToDirectory(tempZip, clientPath, true);
                    File.Delete(tempZip);
                    File.WriteAllText(localVersionFile, serverVersion);

                    statusLabel.Text = "Update complete!";
                    CenterControls();
                    progressBar.Value = 100;
                }
                else
                {
                    statusLabel.Text = "Already up to date.";
                    CenterControls();
                    progressBar.Value = 100;
                }
            }
        };
    }

    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();
        Application.Run(new Updater());
    }
}
