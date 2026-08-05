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
using static System.Net.Mime.MediaTypeNames;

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
                {
                    if (settings.UseLocalWhenOffline)
                        return await SetLocalInventoryWallpaperAsync(settings);
                    return null;
                }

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
            if (settings.ImageSource == "Unsplash")
                return await DownloadUnsplashImages(client, settings, count);

            if (settings.ImageSource == "Spotlight")
                return await DownloadSpotlightImages(client, settings, count);

            return await DownloadBingImages(client, settings, count);
        }

        private async Task<List<string>> DownloadBingImages(HttpClient client, AppSettings settings, int count)
        {
            Random random = new();
            var hashService = new FileHashService(client);

            List<string> filePaths = new();

            for (int i = 0; i < count; i++)
            {
                int idx = random.Next(0, 7);
                int n = 8;
                if (idx == 7)
                {
                    n = 8;
                }

                var mktList = new List<string> { "en-US" };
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
                string imageHash = hashService.GetHashFromBytes(System.Text.Encoding.UTF8.GetBytes(image["copyright"].ToString()));

                string fileName = MakeValidFileName($"{image["copyright"]}") + "_" + imageHash + ".jpg";
                string filePath = Path.Combine(settings.InventoryPath, fileName);

                string existingFile = Directory.GetFiles(settings.InventoryPath, $"*_{imageHash}.jpg").FirstOrDefault();

                if (existingFile != null)
                {
                    filePaths.Add(existingFile);
                }
                else if (!File.Exists(filePath))
                {
                    byte[] imageBytes = await client.GetByteArrayAsync(imageUrl);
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

        private async Task<List<string>> DownloadUnsplashImages(HttpClient client, AppSettings settings, int count)
        {
            if (string.IsNullOrWhiteSpace(settings.UnsplashAccessKey))
            {
                return new List<string>();
            }

            var hashService = new FileHashService(client);
            List<string> filePaths = new();
            string requestUrl = "https://api.unsplash.com/photos/random?orientation=landscape&count={count}&query={query}&content_filter={content_filter}";

            requestUrl = requestUrl.Replace("{query}", Uri.EscapeDataString(settings.UnsplashQuery ?? "wallpaper"));
            requestUrl = requestUrl.Replace("{count}", count.ToString());
            requestUrl = requestUrl.Replace("{content_filter}", Uri.EscapeDataString(settings.UnsplashContentFilter ?? "high"));

            if (!string.IsNullOrWhiteSpace(settings.UnsplashTopics))
                requestUrl += $"&topics={Uri.EscapeDataString(settings.UnsplashTopics)}";
            if (!string.IsNullOrWhiteSpace(settings.UnsplashCollections))
                requestUrl += $"&collections={Uri.EscapeDataString(settings.UnsplashCollections)}";

            var request = new HttpRequestMessage(HttpMethod.Get, requestUrl);
            request.Headers.Add("Authorization", $"Client-ID {settings.UnsplashAccessKey}");

            string json = await client.SendAsync(request)
                .ContinueWith(t => t.Result.Content.ReadAsStringAsync())
                .Unwrap();

            var images = JArray.Parse(json);
            foreach (var image in images)
            {

                string photoId = image["id"]?.ToString() ?? Guid.NewGuid().ToString();
                string imageUrl = image["urls"]?["raw"]?.ToString();
                var imageParams = new List<string>();
                if (settings.UnsplashQualityEnabled)
                    imageParams.Add($"q={settings.UnsplashQuality}");
                if (settings.UnsplashNREnabled)
                    imageParams.Add($"nr={settings.UnsplashNR}");
                if (settings.UnsplashNRSEnabled)
                    imageParams.Add($"nrs={settings.UnsplashNRS}");
                if (imageParams.Count > 0)
                    imageUrl += "&" + string.Join("&", imageParams);
                string author = image["user"]?["name"]?.ToString() ?? "Unknown";
                string description = image["alt_description"]?.ToString() ?? image["alt_description"]?.ToString() ?? "Unsplash";

                if (string.IsNullOrEmpty(imageUrl))
                    continue;

                string imageHash = photoId;

                string fileName = MakeValidFileName($"{description}") + "_" + imageHash + ".jpg";
                string filePath = Path.Combine(settings.InventoryPath, fileName);

                string existingFile = Directory.GetFiles(settings.InventoryPath, $"*_{imageHash}.jpg").FirstOrDefault();

                if (existingFile != null)
                {
                    filePaths.Add(existingFile);
                }
                else if (!File.Exists(filePath))
                {
                    byte[] imageBytes = await client.GetByteArrayAsync(imageUrl);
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


        private async Task<List<string>> DownloadSpotlightImages(HttpClient client, AppSettings settings, int count)
        {
            var spotlightApi = new SpotlightApi(client);
            var hashService = new FileHashService(client);
            List<string> filePaths = new();

            string locale = string.IsNullOrWhiteSpace(settings.SpotlightLocale) || settings.SpotlightLocale == "Auto"
                ? null
                : settings.SpotlightLocale;

            var apiver = string.Equals(settings.SpotlightApiVersion, "v3", StringComparison.OrdinalIgnoreCase)
                ? SpotlightApi.Version.v3
                : SpotlightApi.Version.v4;

            var images = await spotlightApi.GetImageUrlsAsync(portrait: false, locale: locale, apiver: apiver);

            var candidates = images.OrderBy(_ => Guid.NewGuid()).ToList();

            foreach (var img in candidates)
            {
                if (filePaths.Count >= count)
                    break;

                string imageHash = !string.IsNullOrWhiteSpace(img.Sha256)
                    ? img.Sha256
                    : hashService.GetHashFromBytes(System.Text.Encoding.UTF8.GetBytes(img.Uri));

                string title = !string.IsNullOrWhiteSpace(img.Title) ? img.Title
                    : !string.IsNullOrWhiteSpace(img.FileName) ? img.FileName
                    : "Spotlight";

                string fileName = MakeValidFileName(title) + "_" + imageHash + ".jpg";
                string filePath = Path.Combine(settings.InventoryPath, fileName);

                string existingFile = Directory.GetFiles(settings.InventoryPath, $"*_{imageHash}.jpg").FirstOrDefault();

                if (existingFile != null)
                {
                    filePaths.Add(existingFile);
                }
                else if (!File.Exists(filePath))
                {
                    byte[] imageBytes = await client.GetByteArrayAsync(img.Uri);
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



        private async Task<string> SetLocalInventoryWallpaperAsync(AppSettings settings)
        {
            try
            {
                string inventoryPath = Environment.ExpandEnvironmentVariables(settings.InventoryPath);
                if (!Directory.Exists(inventoryPath))
                    return "No internet and inventory folder not found.";

                var files = Directory.GetFiles(inventoryPath)
                    .Where(f => f.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase)
                             || f.EndsWith(".jpeg", StringComparison.OrdinalIgnoreCase)
                             || f.EndsWith(".png", StringComparison.OrdinalIgnoreCase)
                             || f.EndsWith(".bmp", StringComparison.OrdinalIgnoreCase)
                             || f.EndsWith(".webp", StringComparison.OrdinalIgnoreCase))
                    .ToList();

                if (files.Count == 0)
                    return "No internet and no local wallpapers found in inventory.";

                Random random = new();

                if (settings.DiffMonitorWallpapers && MonitorService.GetMonitorCount() > 1)
                {
                    List<string> monitorPaths = await Task.Run(() => MonitorService.GetMonitorDevicePaths());
                    if (monitorPaths.Count > 1)
                    {
                        List<string> chosen = files.OrderBy(_ => random.Next()).Take(monitorPaths.Count).ToList();
                        bool result = await Task.Run(() => MonitorService.SetWallpaperPerMonitor(monitorPaths, chosen));
                        return result
                            ? $"Local wallpapers set: {string.Join(", ", chosen.Select(Path.GetFileName))}"
                            : "Failed to set local wallpapers.";
                    }
                }

                string filePath = files[random.Next(files.Count)];
                bool singleResult = await Task.Run(() => SetWallpaperAllMonitors(filePath));
                return singleResult ? $"Local wallpaper set: {Path.GetFileName(filePath)}" : "Failed to set local wallpaper.";
            }
            catch (Exception ex)
            {
                return $"Error: {ex.Message}";
            }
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
                    using (var timeoutCts = new System.Threading.CancellationTokenSource(TimeSpan.FromSeconds(5)))
                    {
                        var response = await client.SendAsync(request, timeoutCts.Token);
                        return response.IsSuccessStatusCode;
                    }
                }
            }
            catch
            {
                return false;
            }
        }


    }
}
