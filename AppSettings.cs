using System;
using System.IO;
using Newtonsoft.Json;

namespace BingWallpaperApp
{
    public class AppSettings
    {
        public int IntervalMinutes { get; set; } = 60;
        public string ImageSize { get; set; } = "UHD";
        public string InventoryPath { get; set; } = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyPictures), "BingWallpapers");
        public bool AutoStart { get; set; } = false;
        public bool UseProxy { get; set; } = false;
        public string ProxyAddress { get; set; } = "";
        public int ProxyPort { get; set; } = 8080;
        public string ProxyUsername { get; set; } = "";
        public string ProxyPassword { get; set; } = "";
        public bool DiffMonitorWallpapers { get; set; } = false;
        public bool AutoChange { get; set; } = true;
        public string ImageSource { get; set; } = "Bing";
        public string UnsplashAccessKey { get; set; } = "";
        public string UnsplashQuery { get; set; } = "wallpaper";
        public string UnsplashTopics { get; set; } = "";
        public string UnsplashContentFilter { get; set; } = "high";
        public string UnsplashCollections { get; set; } = "";
        public int UnsplashQuality { get; set; } = 100;
        public int UnsplashNR { get; set; } = 20;
        public int UnsplashNRS { get; set; } = 20;
        public bool UnsplashQualityEnabled { get; set; } = true;
        public bool UnsplashNREnabled { get; set; } = true;
        public bool UnsplashNRSEnabled { get; set; } = true;
        public string SpotlightLocale { get; set; } = "Auto";
        public string SpotlightApiVersion { get; set; } = "v4";
        public bool UseLocalWhenOffline { get; set; } = true;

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
