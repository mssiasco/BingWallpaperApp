using System;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Windows.Forms;
using Microsoft.Win32;

namespace BingWallpaperApp
{
    public class TrayApplicationContext : ApplicationContext
    {
        private NotifyIcon trayIcon;
        private ContextMenuStrip trayMenu;
        private System.Windows.Forms.Timer wallpaperTimer;
        private AppSettings settings;
        private WallpaperService wallpaperService;
        private bool isWorking;
        private ToolStripMenuItem autoChangeItem;

        public TrayApplicationContext()
        {
            settings = AppSettings.Load();
            wallpaperService = new WallpaperService();
            SetupTrayIcon();
            SetupTimer();
        }

        private Icon LoadEmbeddedIcon(string resourceName)
        {
            var assembly = Assembly.GetExecutingAssembly();
            using (var stream = assembly.GetManifestResourceStream(resourceName))
            {
                return stream != null ? new Icon(stream) : SystemIcons.Application;
            }
        }

        private void SetupTrayIcon()
        {
            trayMenu = new ContextMenuStrip();
            trayMenu.Items.Add("Settings", null, OnSettings);
            trayMenu.Items.Add("Change Wallpaper", null, OnChangeWallpaper);
            trayMenu.Items.Add("Open Inventory Path", null, OnOpenInventoryPath);
            trayMenu.Items.Add("-");

            autoChangeItem = new ToolStripMenuItem("Auto Change Wallpaper");
            autoChangeItem.Checked = settings.AutoChange;
            autoChangeItem.Click += OnAutoChange;
            trayMenu.Items.Add(autoChangeItem);

            var autoStartItem = new ToolStripMenuItem("Auto Start with Windows");
            autoStartItem.Checked = settings.AutoStart;
            autoStartItem.Click += OnAutoStart;
            trayMenu.Items.Add(autoStartItem);

            trayMenu.Items.Add("-");
            trayMenu.Items.Add("Exit", null, OnExit);

            trayIcon = new NotifyIcon();
            trayIcon.Text = "Bing Wallpaper";
            trayIcon.Icon = LoadEmbeddedIcon("BingWallpaperApp.app.ico");
            trayIcon.ContextMenuStrip = trayMenu;
            trayIcon.Visible = true;
        }

        private void SetupTimer()
        {
            wallpaperTimer = new System.Windows.Forms.Timer();
            wallpaperTimer.Interval = settings.IntervalMinutes * 60 * 1000;
            wallpaperTimer.Tick += async (s, e) => await WallpaperTimer_TickAsync();

            if (settings.AutoChange)
                wallpaperTimer.Start();

            _ = WallpaperTimer_TickAsync();
        }

        private async System.Threading.Tasks.Task WallpaperTimer_TickAsync()
        {
            if (isWorking) return;
            isWorking = true;
            try
            {
                await wallpaperService.DownloadAndSetWallpaperAsync(settings);
            }
            finally
            {
                isWorking = false;
            }
        }

        private async void OnChangeWallpaper(object sender, EventArgs e)
        {
            if (isWorking) return;
            isWorking = true;
            try
            {
                await wallpaperService.DownloadAndSetWallpaperAsync(settings);
            }
            finally
            {
                isWorking = false;
            }
        }

        private void OnSettings(object sender, EventArgs e)
        {
            using (var form = new SettingsForm(settings))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    wallpaperTimer.Interval = settings.IntervalMinutes * 60 * 1000;

                    if (settings.AutoChange)
                        wallpaperTimer.Start();
                    else
                        wallpaperTimer.Stop();
                }
            }
        }

        private void OnAutoChange(object sender, EventArgs e)
        {
            autoChangeItem.Checked = !autoChangeItem.Checked;
            settings.AutoChange = autoChangeItem.Checked;
            settings.Save();

            if (settings.AutoChange)
                wallpaperTimer.Start();
            else
                wallpaperTimer.Stop();
        }

        private void OnAutoStart(object sender, EventArgs e)
        {
            var item = (ToolStripMenuItem)sender;
            item.Checked = !item.Checked;
            settings.AutoStart = item.Checked;
            settings.Save();
            SetAutoStart(item.Checked);
        }

        private void SetAutoStart(bool enable)
        {
            try
            {
                string appName = "BingWallpaperApp";
                string appPath = Application.ExecutablePath;

                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Run", true))
                {
                    if (enable)
                        key.SetValue(appName, appPath);
                    else
                        key.DeleteValue(appName, false);
                }
            }
            catch { }
        }

        private void OnOpenInventoryPath(object sender, EventArgs e)
        {
            var path = Environment.ExpandEnvironmentVariables(settings.InventoryPath);
            if (Directory.Exists(path))
            {
                System.Diagnostics.Process.Start("explorer.exe", path);
            }
        }

        private void OnExit(object sender, EventArgs e)
        {
            trayIcon.Visible = false;
            Application.Exit();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                trayIcon?.Dispose();
                wallpaperTimer?.Dispose();
                trayMenu?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
