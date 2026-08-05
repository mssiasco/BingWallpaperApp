namespace BingWallpaperApp
{
    partial class SettingsForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblInterval = new System.Windows.Forms.Label();
            this.numInterval = new System.Windows.Forms.NumericUpDown();
            this.lblImageSize = new System.Windows.Forms.Label();
            this.cmbImageSize = new System.Windows.Forms.ComboBox();
            this.grpBing = new System.Windows.Forms.GroupBox();
            this.lblInventoryPath = new System.Windows.Forms.Label();
            this.txtInventoryPath = new System.Windows.Forms.TextBox();
            this.btnBrowse = new System.Windows.Forms.Button();
            this.grpProxy = new System.Windows.Forms.GroupBox();
            this.chkUseProxy = new System.Windows.Forms.CheckBox();
            this.lblProxyAddress = new System.Windows.Forms.Label();
            this.txtProxyAddress = new System.Windows.Forms.TextBox();
            this.lblProxyPort = new System.Windows.Forms.Label();
            this.numProxyPort = new System.Windows.Forms.NumericUpDown();
            this.lblProxyUsername = new System.Windows.Forms.Label();
            this.txtProxyUsername = new System.Windows.Forms.TextBox();
            this.lblProxyPassword = new System.Windows.Forms.Label();
            this.txtProxyPassword = new System.Windows.Forms.TextBox();
            this.chkDiffMonitor = new System.Windows.Forms.CheckBox();
            this.chkUseLocalWhenOffline = new System.Windows.Forms.CheckBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.lblImageSource = new System.Windows.Forms.Label();
            this.cmbImageSource = new System.Windows.Forms.ComboBox();
            this.grpUnsplash = new System.Windows.Forms.GroupBox();
            this.lblUnsplashAccessKey = new System.Windows.Forms.Label();
            this.txtUnsplashAccessKey = new System.Windows.Forms.TextBox();
            this.lblUnsplashQuery = new System.Windows.Forms.Label();
            this.txtUnsplashQuery = new System.Windows.Forms.TextBox();
            this.lblUnsplashTopics = new System.Windows.Forms.Label();
            this.txtUnsplashTopics = new System.Windows.Forms.TextBox();
            this.lblUnsplashContentFilter = new System.Windows.Forms.Label();
            this.cmbUnsplashContentFilter = new System.Windows.Forms.ComboBox();
            this.lblUnsplashCollections = new System.Windows.Forms.Label();
            this.txtUnsplashCollections = new System.Windows.Forms.TextBox();
            this.lblUnsplashQuality = new System.Windows.Forms.Label();
            this.chkUnsplashQuality = new System.Windows.Forms.CheckBox();
            this.numUnsplashQuality = new System.Windows.Forms.NumericUpDown();
            this.lblUnsplashNR = new System.Windows.Forms.Label();
            this.chkUnsplashNR = new System.Windows.Forms.CheckBox();
            this.numUnsplashNR = new System.Windows.Forms.NumericUpDown();
            this.lblUnsplashNRS = new System.Windows.Forms.Label();
            this.chkUnsplashNRS = new System.Windows.Forms.CheckBox();
            this.numUnsplashNRS = new System.Windows.Forms.NumericUpDown();
            this.grpSpotlight = new System.Windows.Forms.GroupBox();
            this.lblSpotlightLocale = new System.Windows.Forms.Label();
            this.cmbSpotlightLocale = new System.Windows.Forms.ComboBox();
            this.lblSpotlightApi = new System.Windows.Forms.Label();
            this.cmbSpotlightApi = new System.Windows.Forms.ComboBox();
            this.tblRoot = new System.Windows.Forms.TableLayoutPanel();
            ((System.ComponentModel.ISupportInitialize)(this.numInterval)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numUnsplashQuality)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numUnsplashNR)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numUnsplashNRS)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numProxyPort)).BeginInit();
            this.grpProxy.SuspendLayout();
            this.grpBing.SuspendLayout();
            this.grpUnsplash.SuspendLayout();
            this.grpSpotlight.SuspendLayout();
            this.tblRoot.SuspendLayout();
            this.SuspendLayout();

            this.lblInterval.AutoSize = true;
            this.lblInterval.Margin = new System.Windows.Forms.Padding(0, 8, 4, 8);
            this.lblInterval.Text = "Interval (minutes):";

            this.numInterval.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.numInterval.Size = new System.Drawing.Size(100, 20);
            this.numInterval.Minimum = 1;
            this.numInterval.Maximum = 1440;

            this.lblImageSize.AutoSize = true;
            this.lblImageSize.Location = new System.Drawing.Point(12, 24);
            this.lblImageSize.Text = "Image Size:";

            this.cmbImageSize.Location = new System.Drawing.Point(90, 21);
            this.cmbImageSize.Size = new System.Drawing.Size(100, 21);
            this.cmbImageSize.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbImageSize.Items.AddRange(new object[] { "UHD", "1920x1080", "1366x768" });

            this.grpBing.Size = new System.Drawing.Size(488, 60);
            this.grpBing.Text = "Bing";
            this.grpBing.Controls.Add(this.lblImageSize);
            this.grpBing.Controls.Add(this.cmbImageSize);

            this.lblInventoryPath.AutoSize = true;
            this.lblInventoryPath.Margin = new System.Windows.Forms.Padding(0, 8, 4, 8);
            this.lblInventoryPath.Text = "Inventory Path:";

            this.txtInventoryPath.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.txtInventoryPath.Size = new System.Drawing.Size(300, 20);

            this.btnBrowse.Margin = new System.Windows.Forms.Padding(4, 2, 0, 2);
            this.btnBrowse.Size = new System.Drawing.Size(60, 23);
            this.btnBrowse.Text = "Browse...";
            this.btnBrowse.Click += new System.EventHandler(this.btnBrowse_Click);

            this.lblImageSource.AutoSize = true;
            this.lblImageSource.Margin = new System.Windows.Forms.Padding(0, 8, 4, 8);
            this.lblImageSource.Text = "Image Source:";

            this.cmbImageSource.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.cmbImageSource.Size = new System.Drawing.Size(100, 21);
            this.cmbImageSource.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbImageSource.Items.AddRange(new object[] { "Bing", "Unsplash", "Spotlight" });
            this.cmbImageSource.SelectedIndexChanged += new System.EventHandler(this.cmbImageSource_SelectedIndexChanged);

            this.lblUnsplashAccessKey.AutoSize = true;
            this.lblUnsplashAccessKey.Location = new System.Drawing.Point(12, 27);
            this.lblUnsplashAccessKey.Text = "Access Key:";

            this.txtUnsplashAccessKey.Location = new System.Drawing.Point(120, 24);
            this.txtUnsplashAccessKey.Size = new System.Drawing.Size(360, 20);

            this.lblUnsplashQuery.AutoSize = true;
            this.lblUnsplashQuery.Location = new System.Drawing.Point(12, 57);
            this.lblUnsplashQuery.Text = "Query:";

            this.txtUnsplashQuery.Location = new System.Drawing.Point(120, 54);
            this.txtUnsplashQuery.Size = new System.Drawing.Size(360, 20);

            this.lblUnsplashTopics.AutoSize = true;
            this.lblUnsplashTopics.Location = new System.Drawing.Point(12, 87);
            this.lblUnsplashTopics.Text = "Topics:";

            this.txtUnsplashTopics.Location = new System.Drawing.Point(120, 84);
            this.txtUnsplashTopics.Size = new System.Drawing.Size(360, 20);

            this.lblUnsplashContentFilter.AutoSize = true;
            this.lblUnsplashContentFilter.Location = new System.Drawing.Point(12, 117);
            this.lblUnsplashContentFilter.Text = "Content Filter:";

            this.cmbUnsplashContentFilter.Location = new System.Drawing.Point(120, 114);
            this.cmbUnsplashContentFilter.Size = new System.Drawing.Size(100, 21);
            this.cmbUnsplashContentFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUnsplashContentFilter.Items.AddRange(new object[] { "high", "low" });

            this.lblUnsplashCollections.AutoSize = true;
            this.lblUnsplashCollections.Location = new System.Drawing.Point(12, 147);
            this.lblUnsplashCollections.Text = "Collections:";

            this.txtUnsplashCollections.Location = new System.Drawing.Point(120, 144);
            this.txtUnsplashCollections.Size = new System.Drawing.Size(360, 20);

            this.chkUnsplashQuality.AutoSize = true;
            this.chkUnsplashQuality.Location = new System.Drawing.Point(12, 174);
            this.chkUnsplashQuality.Text = "Quality (q):";
            this.chkUnsplashQuality.Checked = true;
            this.chkUnsplashQuality.CheckedChanged += new System.EventHandler(this.chkUnsplashQuality_CheckedChanged);

            this.numUnsplashQuality.Location = new System.Drawing.Point(160, 172);
            this.numUnsplashQuality.Size = new System.Drawing.Size(100, 20);
            this.numUnsplashQuality.Minimum = 1;
            this.numUnsplashQuality.Maximum = 100;
            this.numUnsplashQuality.Value = 100;

            this.chkUnsplashNR.AutoSize = true;
            this.chkUnsplashNR.Location = new System.Drawing.Point(12, 204);
            this.chkUnsplashNR.Text = "NR:";
            this.chkUnsplashNR.Checked = true;
            this.chkUnsplashNR.CheckedChanged += new System.EventHandler(this.chkUnsplashNR_CheckedChanged);

            this.numUnsplashNR.Location = new System.Drawing.Point(160, 202);
            this.numUnsplashNR.Size = new System.Drawing.Size(100, 20);
            this.numUnsplashNR.Minimum = 0;
            this.numUnsplashNR.Maximum = 100;
            this.numUnsplashNR.Value = 20;

            this.chkUnsplashNRS.AutoSize = true;
            this.chkUnsplashNRS.Location = new System.Drawing.Point(12, 234);
            this.chkUnsplashNRS.Text = "NRS:";
            this.chkUnsplashNRS.Checked = true;
            this.chkUnsplashNRS.CheckedChanged += new System.EventHandler(this.chkUnsplashNRS_CheckedChanged);

            this.numUnsplashNRS.Location = new System.Drawing.Point(160, 232);
            this.numUnsplashNRS.Size = new System.Drawing.Size(100, 20);
            this.numUnsplashNRS.Minimum = 0;
            this.numUnsplashNRS.Maximum = 100;
            this.numUnsplashNRS.Value = 20;

            this.grpUnsplash.Size = new System.Drawing.Size(488, 265);
            this.grpUnsplash.Text = "Unsplash";
            this.grpUnsplash.Controls.Add(this.lblUnsplashAccessKey);
            this.grpUnsplash.Controls.Add(this.txtUnsplashAccessKey);
            this.grpUnsplash.Controls.Add(this.lblUnsplashQuery);
            this.grpUnsplash.Controls.Add(this.txtUnsplashQuery);
            this.grpUnsplash.Controls.Add(this.lblUnsplashTopics);
            this.grpUnsplash.Controls.Add(this.txtUnsplashTopics);
            this.grpUnsplash.Controls.Add(this.lblUnsplashContentFilter);
            this.grpUnsplash.Controls.Add(this.cmbUnsplashContentFilter);
            this.grpUnsplash.Controls.Add(this.lblUnsplashCollections);
            this.grpUnsplash.Controls.Add(this.txtUnsplashCollections);
            this.grpUnsplash.Controls.Add(this.chkUnsplashQuality);
            this.grpUnsplash.Controls.Add(this.numUnsplashQuality);
            this.grpUnsplash.Controls.Add(this.chkUnsplashNR);
            this.grpUnsplash.Controls.Add(this.numUnsplashNR);
            this.grpUnsplash.Controls.Add(this.chkUnsplashNRS);
            this.grpUnsplash.Controls.Add(this.numUnsplashNRS);

            this.lblSpotlightLocale.AutoSize = true;
            this.lblSpotlightLocale.Location = new System.Drawing.Point(12, 30);
            this.lblSpotlightLocale.Text = "Locale:";

            this.cmbSpotlightLocale.Location = new System.Drawing.Point(120, 27);
            this.cmbSpotlightLocale.Size = new System.Drawing.Size(150, 21);
            this.cmbSpotlightLocale.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSpotlightLocale.Items.AddRange(new object[] { "Auto", "en-US", "zh-CN", "de-DE", "fr-FR", "ja-JP", "ru-RU", "es-ES", "it-IT", "pt-BR", "ko-KR", "nl-NL" });

            this.lblSpotlightApi.AutoSize = true;
            this.lblSpotlightApi.Location = new System.Drawing.Point(12, 60);
            this.lblSpotlightApi.Text = "API Version:";

            this.cmbSpotlightApi.Location = new System.Drawing.Point(120, 57);
            this.cmbSpotlightApi.Size = new System.Drawing.Size(100, 21);
            this.cmbSpotlightApi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSpotlightApi.Items.AddRange(new object[] { "v4", "v3" });

            this.grpSpotlight.Size = new System.Drawing.Size(488, 90);
            this.grpSpotlight.Text = "Spotlight";
            this.grpSpotlight.Controls.Add(this.lblSpotlightLocale);
            this.grpSpotlight.Controls.Add(this.cmbSpotlightLocale);
            this.grpSpotlight.Controls.Add(this.lblSpotlightApi);
            this.grpSpotlight.Controls.Add(this.cmbSpotlightApi);

            this.chkDiffMonitor.AutoSize = true;
            this.chkDiffMonitor.Margin = new System.Windows.Forms.Padding(0, 6, 0, 2);
            this.chkDiffMonitor.Text = "Different wallpaper per monitor";

            this.chkUseLocalWhenOffline.AutoSize = true;
            this.chkUseLocalWhenOffline.Margin = new System.Windows.Forms.Padding(0, 2, 0, 6);
            this.chkUseLocalWhenOffline.Text = "Use local images from inventory when offline";

            this.grpProxy.Size = new System.Drawing.Size(488, 105);
            this.grpProxy.Text = "Proxy";
            this.grpProxy.Controls.Add(this.chkUseProxy);
            this.grpProxy.Controls.Add(this.lblProxyAddress);
            this.grpProxy.Controls.Add(this.txtProxyAddress);
            this.grpProxy.Controls.Add(this.lblProxyPort);
            this.grpProxy.Controls.Add(this.numProxyPort);
            this.grpProxy.Controls.Add(this.lblProxyUsername);
            this.grpProxy.Controls.Add(this.txtProxyUsername);
            this.grpProxy.Controls.Add(this.lblProxyPassword);
            this.grpProxy.Controls.Add(this.txtProxyPassword);

            this.chkUseProxy.AutoSize = true;
            this.chkUseProxy.Location = new System.Drawing.Point(10, 22);
            this.chkUseProxy.Text = "Use Proxy";
            this.chkUseProxy.CheckedChanged += new System.EventHandler(this.chkUseProxy_CheckedChanged);

            this.lblProxyAddress.AutoSize = true;
            this.lblProxyAddress.Location = new System.Drawing.Point(10, 50);
            this.lblProxyAddress.Text = "Address:";

            this.txtProxyAddress.Location = new System.Drawing.Point(80, 47);
            this.txtProxyAddress.Size = new System.Drawing.Size(200, 20);

            this.lblProxyPort.AutoSize = true;
            this.lblProxyPort.Location = new System.Drawing.Point(290, 50);
            this.lblProxyPort.Text = "Port:";

            this.numProxyPort.Location = new System.Drawing.Point(330, 47);
            this.numProxyPort.Size = new System.Drawing.Size(70, 20);
            this.numProxyPort.Minimum = 1;
            this.numProxyPort.Maximum = 65535;
            this.numProxyPort.Value = 8080;

            this.lblProxyUsername.AutoSize = true;
            this.lblProxyUsername.Location = new System.Drawing.Point(10, 80);
            this.lblProxyUsername.Text = "Username:";

            this.txtProxyUsername.Location = new System.Drawing.Point(80, 77);
            this.txtProxyUsername.Size = new System.Drawing.Size(150, 20);

            this.lblProxyPassword.AutoSize = true;
            this.lblProxyPassword.Location = new System.Drawing.Point(240, 80);
            this.lblProxyPassword.Text = "Password:";

            this.txtProxyPassword.Location = new System.Drawing.Point(310, 77);
            this.txtProxyPassword.Size = new System.Drawing.Size(150, 20);
            this.txtProxyPassword.UseSystemPasswordChar = true;

            this.btnSave.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.btnSave.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.btnSave.Size = new System.Drawing.Size(75, 23);
            this.btnSave.Text = "Save";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            this.btnCancel.Margin = new System.Windows.Forms.Padding(6, 4, 0, 4);
            this.btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.Text = "Cancel";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);

            this.tblRoot.AutoSize = true;
            this.tblRoot.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tblRoot.ColumnCount = 3;
            this.tblRoot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tblRoot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tblRoot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tblRoot.Dock = System.Windows.Forms.DockStyle.None;
            this.tblRoot.Location = new System.Drawing.Point(0, 0);
            this.tblRoot.MinimumSize = new System.Drawing.Size(514, 0);
            this.tblRoot.Padding = new System.Windows.Forms.Padding(12);
            this.tblRoot.RowCount = 8;
            this.tblRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tblRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tblRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tblRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tblRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tblRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tblRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tblRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tblRoot.Controls.Add(this.lblInterval, 0, 0);
            this.tblRoot.Controls.Add(this.numInterval, 1, 0);
            this.tblRoot.Controls.Add(this.lblInventoryPath, 0, 1);
            this.tblRoot.Controls.Add(this.txtInventoryPath, 1, 1);
            this.tblRoot.Controls.Add(this.btnBrowse, 2, 1);
            this.tblRoot.Controls.Add(this.lblImageSource, 0, 2);
            this.tblRoot.Controls.Add(this.cmbImageSource, 1, 2);
            this.tblRoot.Controls.Add(this.grpBing, 0, 3);
            this.tblRoot.SetColumnSpan(this.grpBing, 3);
            this.tblRoot.Controls.Add(this.grpUnsplash, 0, 3);
            this.tblRoot.SetColumnSpan(this.grpUnsplash, 3);
            this.tblRoot.Controls.Add(this.grpSpotlight, 0, 3);
            this.tblRoot.SetColumnSpan(this.grpSpotlight, 3);
            this.tblRoot.Controls.Add(this.chkDiffMonitor, 0, 4);
            this.tblRoot.SetColumnSpan(this.chkDiffMonitor, 3);
            this.tblRoot.Controls.Add(this.chkUseLocalWhenOffline, 0, 5);
            this.tblRoot.SetColumnSpan(this.chkUseLocalWhenOffline, 3);
            this.tblRoot.Controls.Add(this.grpProxy, 0, 6);
            this.tblRoot.SetColumnSpan(this.grpProxy, 3);
            this.tblRoot.Controls.Add(this.btnSave, 1, 7);
            this.tblRoot.Controls.Add(this.btnCancel, 2, 7);

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.Controls.Add(this.tblRoot);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Bing Wallpaper Settings";
            ((System.ComponentModel.ISupportInitialize)(this.numInterval)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numProxyPort)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numUnsplashQuality)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numUnsplashNR)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numUnsplashNRS)).EndInit();
            this.grpProxy.ResumeLayout(false);
            this.grpProxy.PerformLayout();
            this.grpBing.ResumeLayout(false);
            this.grpBing.PerformLayout();
            this.grpUnsplash.ResumeLayout(false);
            this.grpUnsplash.PerformLayout();
            this.grpSpotlight.ResumeLayout(false);
            this.grpSpotlight.PerformLayout();
            this.tblRoot.ResumeLayout(false);
            this.tblRoot.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblInterval;
        private System.Windows.Forms.NumericUpDown numInterval;
        private System.Windows.Forms.Label lblImageSize;
        private System.Windows.Forms.ComboBox cmbImageSize;
        private System.Windows.Forms.GroupBox grpBing;
        private System.Windows.Forms.Label lblInventoryPath;
        private System.Windows.Forms.TextBox txtInventoryPath;
        private System.Windows.Forms.Button btnBrowse;
        private System.Windows.Forms.GroupBox grpProxy;
        private System.Windows.Forms.CheckBox chkUseProxy;
        private System.Windows.Forms.Label lblProxyAddress;
        private System.Windows.Forms.TextBox txtProxyAddress;
        private System.Windows.Forms.Label lblProxyPort;
        private System.Windows.Forms.NumericUpDown numProxyPort;
        private System.Windows.Forms.Label lblProxyUsername;
        private System.Windows.Forms.TextBox txtProxyUsername;
        private System.Windows.Forms.Label lblProxyPassword;
        private System.Windows.Forms.TextBox txtProxyPassword;
        private System.Windows.Forms.CheckBox chkDiffMonitor;
        private System.Windows.Forms.CheckBox chkUseLocalWhenOffline;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label lblImageSource;
        private System.Windows.Forms.ComboBox cmbImageSource;
        private System.Windows.Forms.GroupBox grpUnsplash;
        private System.Windows.Forms.Label lblUnsplashAccessKey;
        private System.Windows.Forms.TextBox txtUnsplashAccessKey;
        private System.Windows.Forms.Label lblUnsplashQuery;
        private System.Windows.Forms.TextBox txtUnsplashQuery;
        private System.Windows.Forms.Label lblUnsplashTopics;
        private System.Windows.Forms.TextBox txtUnsplashTopics;
        private System.Windows.Forms.Label lblUnsplashContentFilter;
        private System.Windows.Forms.ComboBox cmbUnsplashContentFilter;
        private System.Windows.Forms.Label lblUnsplashCollections;
        private System.Windows.Forms.TextBox txtUnsplashCollections;
        private System.Windows.Forms.Label lblUnsplashQuality;
        private System.Windows.Forms.CheckBox chkUnsplashQuality;
        private System.Windows.Forms.NumericUpDown numUnsplashQuality;
        private System.Windows.Forms.Label lblUnsplashNR;
        private System.Windows.Forms.CheckBox chkUnsplashNR;
        private System.Windows.Forms.NumericUpDown numUnsplashNR;
        private System.Windows.Forms.Label lblUnsplashNRS;
        private System.Windows.Forms.CheckBox chkUnsplashNRS;
        private System.Windows.Forms.NumericUpDown numUnsplashNRS;
        private System.Windows.Forms.GroupBox grpSpotlight;
        private System.Windows.Forms.Label lblSpotlightLocale;
        private System.Windows.Forms.ComboBox cmbSpotlightLocale;
        private System.Windows.Forms.Label lblSpotlightApi;
        private System.Windows.Forms.ComboBox cmbSpotlightApi;
        private System.Windows.Forms.TableLayoutPanel tblRoot;
    }
}
