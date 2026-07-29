using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Runtime.InteropServices;
using System.Security.Policy;
using System.Threading.Tasks;

namespace BingWallpaperApp
{
    public class WallpaperService
    {
        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool SystemParametersInfo(int uAction, int uParam, string lpvParam, int fuWinIni);

        private const int SPI_SETDESKWALLPAPER = 0x0014;
        private const int SPIF_UPDATEINIFILE = 0x01;
        private const int SPIF_SENDCHANGE = 0x02;

        private const string JsonUrlTemplate = "https://www.bing.com/HPImageArchive.aspx?format=js&idx={random_int}&n={n}&mkt={mkt}";
        private const string BaseUrl = "https://www.bing.com";

        private HttpClient CreateClient(AppSettings settings)
        {
            var handler = new HttpClientHandler();

            if (settings.UseProxy && !string.IsNullOrWhiteSpace(settings.ProxyAddress))
            {
                handler.Proxy = new WebProxy(settings.ProxyAddress, settings.ProxyPort);
                handler.UseProxy = true;

                if (!string.IsNullOrWhiteSpace(settings.ProxyUsername))
                {
                    handler.Proxy.Credentials = new NetworkCredential(
                        settings.ProxyUsername,
                        settings.ProxyPassword ?? "");
                }
                else
                {
                    handler.Proxy.Credentials = CredentialCache.DefaultCredentials;
                }
            }

            var client = new HttpClient(handler) { Timeout = TimeSpan.FromSeconds(30) };
            client.DefaultRequestHeaders.Add("user-agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/150.0.0.0 Safari/537.36");

            return client;
        }

        public static string MakeValidFileName(string fileName, string replacement = "_")
        {
            if (string.IsNullOrWhiteSpace(fileName))
                return "unnamed";

            foreach (char c in Path.GetInvalidFileNameChars())
                fileName = fileName.Replace(c.ToString(), replacement);

            fileName = fileName.Trim().TrimEnd('.', ' ');

            string[] reservedNames =
            {
                "CON","PRN","AUX","NUL",
                "COM1","COM2","COM3","COM4","COM5","COM6","COM7","COM8","COM9",
                "LPT1","LPT2","LPT3","LPT4","LPT5","LPT6","LPT7","LPT8","LPT9"
            };

            string name = Path.GetFileNameWithoutExtension(fileName);
            string extension = Path.GetExtension(fileName);

            if (reservedNames.Contains(name, StringComparer.OrdinalIgnoreCase))
                name = "_" + name;

            fileName = name + extension;

            return string.IsNullOrWhiteSpace(fileName) ? "unnamed" : fileName;
        }

        public async Task<string> DownloadAndSetWallpaperAsync(AppSettings settings)
        {
            using (var client = CreateClient(settings))
            {
                bool online = await CheckInternetAsync(client, "http://www.google.com/gen_204");
                if (!online)
                    return null;

                try
                {
                    if (!Directory.Exists(settings.InventoryPath))
                        Directory.CreateDirectory(settings.InventoryPath);

                    int imageCount = settings.DiffMonitorWallpapers ? MonitorService.GetMonitorCount() : 1;
                    List<string> filePaths = await DownloadImages(client, settings, imageCount);

                    if (filePaths.Count == 0)
                        return "No wallpapers found.";

                    if (imageCount > 1)
                    {
                        List<string> monitorPaths = await Task.Run(() => MonitorService.GetMonitorDevicePaths());
                        if (monitorPaths.Count > 1)
                        {
                            bool result = await Task.Run(() => MonitorService.SetWallpaperPerMonitor(monitorPaths, filePaths));
                            return result
                                ? $"Wallpapers set: {string.Join(", ", filePaths.Select(Path.GetFileName))}"
                                : "Failed to set wallpapers.";
                        }
                    }

                    bool singleResult = await Task.Run(() => SetWallpaperAllMonitors(filePaths[0]));
                    return singleResult ? $"Wallpaper set: {Path.GetFileName(filePaths[0])}" : "Failed to set wallpaper.";
                }
                catch (Exception ex)
                {
                    return $"Error: {ex.Message}";
                }
            }
        }

        private async Task<List<string>> DownloadImages(HttpClient client, AppSettings settings, int count)
        {
            Random random = new();
            var hashService = new FileHashService(client);

            List<string> filePaths = new();

            for (int i = 0; i < count; i++)
            {
                //  int idx = random.Next(0, 4) * 8;
                int idx = random.Next(0, 7);
                int n = 1;
                if (idx == 7)
                {
                    n = 8;
                }

                var mktList = new List<string> { "en-US", "ja-JP", "en-AU", "en-GB", "de-DE", "en-NZ", "en-CA", "en-IN", "fr-FR", "fr-CA", "it-IT", "es-ES", "pt-BR", "en-ROW" };
                var mkt = mktList[random.Next(mktList.Count)];

                string resolvedUrl = JsonUrlTemplate
                    .Replace("{random_int}", idx.ToString())
                    .Replace("{mkt}", mkt)
                    .Replace("{n}", n.ToString());

                string json = await client.GetStringAsync(resolvedUrl);
                var obj = JObject.Parse(json);
                JArray images = (JArray)obj["images"];

                if (images == null || images.Count == 0)
                    return filePaths;

                JObject image = (JObject)images[random.Next(images.Count)];


                string imagePath = image["url"].ToString().Replace("1920x1080", settings.ImageSize);
                string imageUrl = BaseUrl.TrimEnd('/') + imagePath;
                byte[] imageBytes = await client.GetByteArrayAsync(imageUrl);
                string imageHash = hashService.GetHashFromBytes(imageBytes); ;// image["hsh"].ToString();


                string fileName = MakeValidFileName($"{image["copyright"]}") + "_" + imageHash + ".jpg";
                string filePath = Path.Combine(settings.InventoryPath, fileName);

                // Check if any file with this hash already exists in inventory directory
                string existingFile = Directory.GetFiles(settings.InventoryPath, $"*_{imageHash}.jpg").FirstOrDefault();

                if (existingFile != null)
                {
                    // Use existing file instead of downloading again
                    filePaths.Add(existingFile);
                }
                else if (!File.Exists(filePath))
                {

                    await File.WriteAllBytesAsync(filePath, imageBytes);
                    filePaths.Add(filePath);
                }
                else
                {
                    filePaths.Add(filePath);
                }
            }

            return filePaths;
        }



        private bool SetWallpaperAllMonitors(string path)
        {
            try
            {
                return SystemParametersInfo(SPI_SETDESKWALLPAPER, 0, path, SPIF_UPDATEINIFILE | SPIF_SENDCHANGE);
            }
            catch
            {
                return false;
            }
        }

        private async Task<bool> CheckInternetAsync(HttpClient client, string url)
        {
            try
            {
                using (var request = new HttpRequestMessage(HttpMethod.Head, url))
                {
                    var response = await client.SendAsync(request);
                    return response.IsSuccessStatusCode;
                }
            }
            catch
            {
                return false;
            }
        }


    }
}
