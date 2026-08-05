using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace BingWallpaperApp
{
    public class SpotlightImage
    {
        public string Uri { get; set; }
        public string Sha256 { get; set; }
        public int? FileSize { get; set; }
        public string FileName { get; set; }
        public string Title { get; set; }
        public string Copyright { get; set; }
    }

    /// <summary>
    /// Wrapper around the Windows Spotlight JSON API.
    /// Based on ORelio/Spotlight-Downloader (CDDL 1.0).
    /// </summary>
    public class SpotlightApi
    {
        /// <summary>
        /// Refers to different versions of the Spotlight API.
        /// </summary>
        public enum Version
        {
            /// <summary>
            /// API version used by Windows 10 for its Lockscreen.
            /// Maximum resolution: 1080p. Includes sha256/fileSize integrity data.
            /// </summary>
            v3,

            /// <summary>
            /// API version used by Windows 11 for its Lockscreen or Wallpaper.
            /// Maximum resolution: 4K. No integrity data available.
            /// </summary>
            v4
        }

        private readonly HttpClient _client;

        public SpotlightApi(HttpClient client)
        {
            _client = client;
        }

        /// <summary>
        /// Request new images from the Spotlight API and return image urls.
        /// </summary>
        /// <param name="portrait">True = portrait, False = landscape.</param>
        /// <param name="locale">Null/empty = auto detect from current system, or specify xx-XX format such as en-US.</param>
        /// <param name="apiver">Version of the Spotlight API.</param>
        /// <returns>List of unique images.</returns>
        /// <exception cref="InvalidDataException">An exception is thrown if the JSON data is invalid.</exception>
        public async Task<List<SpotlightImage>> GetImageUrlsAsync(
            bool? portrait = null,
            string locale = null,
            Version apiver = Version.v4)
        {
            string rawJson = await PerformApiRequestAsync(locale, apiver).ConfigureAwait(false);

            var root = JObject.Parse(rawJson);

            if (root["batchrsp"] == null)
                throw new InvalidDataException("SpotlightAPI: API did not return a 'batchrsp' JSON object.");

            var items = root["batchrsp"]?["items"] as JArray;
            if (items == null)
                throw new InvalidDataException("SpotlightAPI: 'batchrsp/items' field in JSON API response is not an array.");

            var images = new List<SpotlightImage>();

            foreach (var itemWrapper in items)
            {
                string itemString = itemWrapper["item"]?.ToString();
                if (string.IsNullOrWhiteSpace(itemString))
                    continue;

                var item = JObject.Parse(itemString);
                var ad = item["ad"];
                if (ad == null)
                    continue;

                if (apiver == Version.v4)
                {
                    string title = ad["iconHoverText"]?.ToString()?.Split('\r', '\n')[0];
                    if (string.IsNullOrEmpty(title))
                        title = ad["title"]?.ToString();
                    string copyright = ad["copyright"]?.ToString();

                    string urlField = (portrait ?? false) ? "portraitImage" : "landscapeImage";
                    string itemUrl = ad[urlField]?["asset"]?.ToString();

                    if (!string.IsNullOrEmpty(itemUrl) && itemUrl.StartsWith("https://", StringComparison.InvariantCultureIgnoreCase))
                    {
                        string itemName = itemUrl.Split('/').Last().Split('?')[0];
                        images.Add(new SpotlightImage
                        {
                            Uri = itemUrl,
                            Sha256 = null,
                            FileSize = null,
                            FileName = itemName,
                            Title = title,
                            Copyright = copyright
                        });
                    }
                }
                else
                {
                    string title = ad["title_text"]?["tx"]?.ToString();
                    string copyright = ad["copyright_text"]?["tx"]?.ToString();

                    string urlField = (portrait ?? false) ? "image_fullscreen_001_portrait" : "image_fullscreen_001_landscape";
                    var imageObj = ad[urlField];

                    string uri = imageObj?["u"]?.ToString();
                    string sha256 = imageObj?["sha256"]?.ToString();
                    bool fileSizeValid = int.TryParse(imageObj?["fileSize"]?.ToString(), out int fileSize);

                    if (!string.IsNullOrEmpty(uri) && !string.IsNullOrEmpty(sha256) && fileSizeValid)
                    {
                        images.Add(new SpotlightImage
                        {
                            Uri = uri,
                            Sha256 = sha256,
                            FileSize = fileSize,
                            FileName = null,
                            Title = title,
                            Copyright = copyright
                        });
                    }
                }
            }

            return images
                .Where(i => !string.IsNullOrEmpty(i.Uri))
                .GroupBy(i => i.Uri, StringComparer.OrdinalIgnoreCase)
                .Select(g => g.First())
                .ToList();
        }

        private async Task<string> PerformApiRequestAsync(string locale, Version apiver)
        {
            CultureInfo currentCulture = CultureInfo.CurrentCulture;
            RegionInfo currentRegion = new(currentCulture.Name);
            string region = currentRegion.TwoLetterISORegionName.ToUpperInvariant();

            if (string.IsNullOrEmpty(locale))
                locale = currentCulture.Name;
            else if (locale.Length > 2 && locale.Contains('-'))
                region = locale.Split('-')[1].ToUpperInvariant();

            Uri request;
            if (apiver == Version.v4)
            {
                request = new Uri(string.Format(
                    CultureInfo.InvariantCulture,
                    "https://fd.api.iris.microsoft.com/v4/api/selection?&placement=88000820&bcnt=4&country={0}&locale={1}&fmt=json",
                    region,
                    locale));
            }
            else
            {
                request = new Uri(string.Format(
                    CultureInfo.InvariantCulture,
                    "https://arc.msn.com/v3/Delivery/Placement?pid=338387&fmt=json&ua=WindowsShellClient"
                    + "%2F0&cdm=1&lo=80217&pl={0}&lc={1}&ctry={2}&time={3}",
                    locale,
                    locale,
                    region,
                    DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture)));
            }

            var response = await _client.GetAsync(request).ConfigureAwait(false);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync().ConfigureAwait(false);
        }
    }
}
