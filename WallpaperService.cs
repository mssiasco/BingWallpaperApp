using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

namespace BingWallpaperApp
{
    public class WallpaperService
    {
        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool SystemParametersInfo(int uAction, int uParam, string lpvParam, int fuWinIni);

        private const int SPI_SETDESKWALLPAPER = 0x0014;
        private const int SPIF_UPDATEINIFILE = 0x01;
        private const int SPIF_SENDCHANGE = 0x02;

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

            return new HttpClient(handler) { Timeout = TimeSpan.FromSeconds(30) };
        }

        public async Task<string> DownloadAndSetWallpaperAsync(AppSettings settings)
        {
            using (var client = CreateClient(settings))
            {
                bool online = await CheckInternetAsync(client, settings);
                if (!online)
                    return null;

                try
                {
                    if (!Directory.Exists(settings.InventoryPath))
                        Directory.CreateDirectory(settings.InventoryPath);

                    string json = await client.GetStringAsync(settings.JsonUrl);
                    var obj = JObject.Parse(json);
                    string imagePath = obj["images"][0]["url"].ToString();
                    imagePath = imagePath.Replace("1920x1080", settings.ImageSize);
                    string imageUrl = settings.BaseUrl.TrimEnd('/') + imagePath;

                    string fileName = DateTime.Now.ToString("yyyy-MM-dd") + ".jpg";
                    string filePath = Path.Combine(settings.InventoryPath, fileName);

                    if (!File.Exists(filePath))
                    {
                        byte[] imageBytes = await client.GetByteArrayAsync(imageUrl);
                        await Task.Run(() => File.WriteAllBytes(filePath, imageBytes));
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

        private async Task<bool> CheckInternetAsync(HttpClient client, AppSettings settings)
        {
            try
            {
                using (var request = new HttpRequestMessage(HttpMethod.Head, settings.JsonUrl))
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
