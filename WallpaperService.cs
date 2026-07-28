using Newtonsoft.Json.Linq;
using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Runtime.InteropServices;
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

        private const string JsonUrlTemplate = "https://www.bing.com/HPImageArchive.aspx?format=js&idx={random_int}&n=1";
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

            var client=new HttpClient(handler) { Timeout = TimeSpan.FromSeconds(30) };
            client.DefaultRequestHeaders.Add("user-agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/150.0.0.0 Safari/537.36");

            return client;
        }

        public static string MakeValidFileName(string fileName, string replacement = "_")
        {
            if (string.IsNullOrWhiteSpace(fileName))
                return "unnamed";

            foreach (char c in Path.GetInvalidFileNameChars())
                fileName = fileName.Replace(c.ToString(), replacement);

            // Remove trailing spaces and periods (invalid on Windows)
            fileName = fileName.Trim().TrimEnd('.', ' ');

            // Avoid reserved Windows device names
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

                    // Pick a random 8-day block (0, 8, 16, or 24)
                    Random random = new Random();
                    int idx = (random.Next(0, 4) * 8);

                    string resolvedUrl = ResolveUrl(JsonUrlTemplate)
                        .Replace("idx=0", $"idx={idx}")
                        .Replace("n=1", "n=8");

                    string json = await client.GetStringAsync(resolvedUrl);
                    var obj = JObject.Parse(json);
                    JArray images = (JArray)obj["images"];

                    if (images == null || images.Count == 0)
                        return "No wallpapers found.";

                    // Pick one random image from the returned 8
                    JObject image = (JObject)images[random.Next(images.Count)];

                    string imagePath = image["url"].ToString();
                    string title = $"{image["copyright"]}";

                    imagePath = imagePath.Replace("1920x1080", settings.ImageSize);
                    string imageUrl = BaseUrl.TrimEnd('/') + imagePath;

                    string fileName = MakeValidFileName(title) + ".jpg";
                    string filePath = Path.Combine(settings.InventoryPath, fileName);

                    if (!File.Exists(filePath))
                    {
                        byte[] imageBytes = await client.GetByteArrayAsync(imageUrl);
                        await File.WriteAllBytesAsync(filePath, imageBytes);
                    }

                    bool result = await Task.Run(() => SetWallpaper(filePath));
                    return result ? $"Wallpaper set: {fileName}" : "Failed to set wallpaper.";
                }
                catch (Exception ex)
                {
                    return $"Error: {ex.Message}";
                }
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

        private string ResolveUrl(string url)
        {
            var rng = new Random();
            return url.Replace("{random_int}", rng.Next(0, 100).ToString());
        }

        private bool SetWallpaper(string path)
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
    }
}
