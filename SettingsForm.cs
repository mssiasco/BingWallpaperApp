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
            txtJsonUrl.Text = _settings.JsonUrl;
            txtBaseUrl.Text = _settings.BaseUrl;
            numInterval.Value = _settings.IntervalMinutes;
            cmbImageSize.Text = _settings.ImageSize;
            txtInventoryPath.Text = _settings.InventoryPath;
            chkUseProxy.Checked = _settings.UseProxy;
            txtProxyAddress.Text = _settings.ProxyAddress;
            numProxyPort.Value = _settings.ProxyPort;
            txtProxyUsername.Text = _settings.ProxyUsername;
            txtProxyPassword.Text = _settings.ProxyPassword;
            UpdateProxyFields();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            _settings.JsonUrl = txtJsonUrl.Text;
            _settings.BaseUrl = txtBaseUrl.Text;
            _settings.IntervalMinutes = (int)numInterval.Value;
            _settings.ImageSize = cmbImageSize.Text;
            _settings.InventoryPath = txtInventoryPath.Text;
            _settings.UseProxy = chkUseProxy.Checked;
            _settings.ProxyAddress = txtProxyAddress.Text;
            _settings.ProxyPort = (int)numProxyPort.Value;
            _settings.ProxyUsername = txtProxyUsername.Text;
            _settings.ProxyPassword = txtProxyPassword.Text;
            _settings.Save();
            DialogResult = DialogResult.OK;
            Close();
        }

        private void chkUseProxy_CheckedChanged(object sender, EventArgs e)
        {
            UpdateProxyFields();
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
