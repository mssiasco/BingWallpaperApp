using System;
using System.IO;
using Newtonsoft.Json;

namespace BingWallpaperApp
{
    public class AppSettings
    {
        public string JsonUrl { get; set; } = "https://www.bing.com/HPImageArchive.aspx?format=js&idx=0&n=1&mkt=en-US";
        public string BaseUrl { get; set; } = "https://www.bing.com";
        public int IntervalMinutes { get; set; } = 60;
        public string ImageSize { get; set; } = "UHD";
        public string InventoryPath { get; set; } = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyPictures), "BingWallpapers");
        public bool AutoStart { get; set; } = false;
        public bool UseProxy { get; set; } = false;
        public string ProxyAddress { get; set; } = "";
        public int ProxyPort { get; set; } = 8080;
        public string ProxyUsername { get; set; } = "";
        public string ProxyPassword { get; set; } = "";

        private static readonly string SettingsDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "BingWallpaperApp");
        private static readonly string SettingsFile = Path.Combine(SettingsDir, "settings.json");

        public static AppSettings Load()
        {
            try
            {
                if (File.Exists(SettingsFile))
                {
                    string json = File.ReadAllText(SettingsFile);
                    return JsonConvert.DeserializeObject<AppSettings>(json) ?? new AppSettings();
                }
            }
            catch { }
            return new AppSettings();
        }

        public void Save()
        {
            try
            {
                if (!Directory.Exists(SettingsDir))
                    Directory.CreateDirectory(SettingsDir);

                string json = JsonConvert.SerializeObject(this, Formatting.Indented);
                File.WriteAllText(SettingsFile, json);
            }
            catch { }
        }
    }
}
