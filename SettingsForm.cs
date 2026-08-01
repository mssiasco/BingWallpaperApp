using System;
using System.Windows.Forms;

namespace BingWallpaperApp
{
    public partial class SettingsForm : Form
    {
        private AppSettings _settings;

        public SettingsForm(AppSettings settings)
        {
            InitializeComponent();
            _settings = settings;
            LoadSettings();
        }

        private void LoadSettings()
        {
            numInterval.Value = _settings.IntervalMinutes;
            cmbImageSize.Text = _settings.ImageSize;
            txtInventoryPath.Text = _settings.InventoryPath;
            chkDiffMonitor.Checked = _settings.DiffMonitorWallpapers;
            chkUseLocalWhenOffline.Checked = _settings.UseLocalWhenOffline;
            chkUseProxy.Checked = _settings.UseProxy;
            txtProxyAddress.Text = _settings.ProxyAddress;
            numProxyPort.Value = _settings.ProxyPort;
            txtProxyUsername.Text = _settings.ProxyUsername;
            txtProxyPassword.Text = _settings.ProxyPassword;
            cmbImageSource.Text = _settings.ImageSource;
            txtUnsplashAccessKey.Text = _settings.UnsplashAccessKey;
            txtUnsplashQuery.Text = _settings.UnsplashQuery;
            txtUnsplashTopics.Text = _settings.UnsplashTopics;
            cmbUnsplashContentFilter.Text = _settings.UnsplashContentFilter;
            txtUnsplashCollections.Text = _settings.UnsplashCollections;
            UpdateProxyFields();
            UpdateUnsplashFields();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            _settings.IntervalMinutes = (int)numInterval.Value;
            _settings.ImageSize = cmbImageSize.Text;
            _settings.InventoryPath = txtInventoryPath.Text;
            _settings.DiffMonitorWallpapers = chkDiffMonitor.Checked;
            _settings.UseLocalWhenOffline = chkUseLocalWhenOffline.Checked;
            _settings.UseProxy = chkUseProxy.Checked;
            _settings.ProxyAddress = txtProxyAddress.Text;
            _settings.ProxyPort = (int)numProxyPort.Value;
            _settings.ProxyUsername = txtProxyUsername.Text;
            _settings.ProxyPassword = txtProxyPassword.Text;
            _settings.ImageSource = cmbImageSource.Text;
            _settings.UnsplashAccessKey = txtUnsplashAccessKey.Text;
            _settings.UnsplashQuery = txtUnsplashQuery.Text;
            _settings.UnsplashTopics = txtUnsplashTopics.Text;
            _settings.UnsplashContentFilter = cmbUnsplashContentFilter.Text;
            _settings.UnsplashCollections = txtUnsplashCollections.Text;
            _settings.Save();
            DialogResult = DialogResult.OK;
            Close();
        }

        private void chkUseProxy_CheckedChanged(object sender, EventArgs e)
        {
            UpdateProxyFields();
        }

        private void cmbImageSource_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateUnsplashFields();
        }

        private void UpdateUnsplashFields()
        {
            bool isUnsplash = cmbImageSource.Text == "Unsplash";
            grpUnsplash.Enabled = isUnsplash;
        }

        private void UpdateProxyFields()
        {
            bool enabled = chkUseProxy.Checked;
            txtProxyAddress.Enabled = enabled;
            numProxyPort.Enabled = enabled;
            txtProxyUsername.Enabled = enabled;
            txtProxyPassword.Enabled = enabled;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            using (var dialog = new FolderBrowserDialog())
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    txtInventoryPath.Text = dialog.SelectedPath;
                }
            }
        }
    }
}
