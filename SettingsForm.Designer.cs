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
            this.lblJsonUrl = new System.Windows.Forms.Label();
            this.txtJsonUrl = new System.Windows.Forms.TextBox();
            this.lblBaseUrl = new System.Windows.Forms.Label();
            this.txtBaseUrl = new System.Windows.Forms.TextBox();
            this.lblInterval = new System.Windows.Forms.Label();
            this.numInterval = new System.Windows.Forms.NumericUpDown();
            this.lblImageSize = new System.Windows.Forms.Label();
            this.cmbImageSize = new System.Windows.Forms.ComboBox();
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
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numInterval)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numProxyPort)).BeginInit();
            this.grpProxy.SuspendLayout();
            this.SuspendLayout();

            this.lblJsonUrl.AutoSize = true;
            this.lblJsonUrl.Location = new System.Drawing.Point(12, 15);
            this.lblJsonUrl.Text = "JSON URL:";

            this.txtJsonUrl.Location = new System.Drawing.Point(130, 12);
            this.txtJsonUrl.Size = new System.Drawing.Size(370, 20);

            this.lblBaseUrl.AutoSize = true;
            this.lblBaseUrl.Location = new System.Drawing.Point(12, 45);
            this.lblBaseUrl.Text = "Image Base URL:";

            this.txtBaseUrl.Location = new System.Drawing.Point(130, 42);
            this.txtBaseUrl.Size = new System.Drawing.Size(370, 20);

            this.lblInterval.AutoSize = true;
            this.lblInterval.Location = new System.Drawing.Point(12, 75);
            this.lblInterval.Text = "Interval (minutes):";

            this.numInterval.Location = new System.Drawing.Point(130, 72);
            this.numInterval.Size = new System.Drawing.Size(100, 20);
            this.numInterval.Minimum = 1;
            this.numInterval.Maximum = 1440;

            this.lblImageSize.AutoSize = true;
            this.lblImageSize.Location = new System.Drawing.Point(12, 105);
            this.lblImageSize.Text = "Image Size:";

            this.cmbImageSize.Location = new System.Drawing.Point(130, 102);
            this.cmbImageSize.Size = new System.Drawing.Size(100, 21);
            this.cmbImageSize.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbImageSize.Items.AddRange(new object[] { "UHD", "1920x1080", "1366x768" });

            this.lblInventoryPath.AutoSize = true;
            this.lblInventoryPath.Location = new System.Drawing.Point(12, 135);
            this.lblInventoryPath.Text = "Inventory Path:";

            this.txtInventoryPath.Location = new System.Drawing.Point(130, 132);
            this.txtInventoryPath.Size = new System.Drawing.Size(300, 20);

            this.btnBrowse.Location = new System.Drawing.Point(440, 130);
            this.btnBrowse.Size = new System.Drawing.Size(60, 23);
            this.btnBrowse.Text = "Browse...";
            this.btnBrowse.Click += new System.EventHandler(this.btnBrowse_Click);

            this.grpProxy.Location = new System.Drawing.Point(12, 165);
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

            this.btnSave.Location = new System.Drawing.Point(325, 282);
            this.btnSave.Size = new System.Drawing.Size(75, 23);
            this.btnSave.Text = "Save";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            this.btnCancel.Location = new System.Drawing.Point(410, 282);
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.Text = "Cancel";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(514, 315);
            this.Controls.Add(this.lblJsonUrl);
            this.Controls.Add(this.txtJsonUrl);
            this.Controls.Add(this.lblBaseUrl);
            this.Controls.Add(this.txtBaseUrl);
            this.Controls.Add(this.lblInterval);
            this.Controls.Add(this.numInterval);
            this.Controls.Add(this.lblImageSize);
            this.Controls.Add(this.cmbImageSize);
            this.Controls.Add(this.lblInventoryPath);
            this.Controls.Add(this.txtInventoryPath);
            this.Controls.Add(this.btnBrowse);
            this.Controls.Add(this.grpProxy);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnCancel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Bing Wallpaper Settings";
            ((System.ComponentModel.ISupportInitialize)(this.numInterval)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numProxyPort)).EndInit();
            this.grpProxy.ResumeLayout(false);
            this.grpProxy.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblJsonUrl;
        private System.Windows.Forms.TextBox txtJsonUrl;
        private System.Windows.Forms.Label lblBaseUrl;
        private System.Windows.Forms.TextBox txtBaseUrl;
        private System.Windows.Forms.Label lblInterval;
        private System.Windows.Forms.NumericUpDown numInterval;
        private System.Windows.Forms.Label lblImageSize;
        private System.Windows.Forms.ComboBox cmbImageSize;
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
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
    }
}
