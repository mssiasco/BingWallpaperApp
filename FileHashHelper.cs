using System;
using System.Buffers;
using System.IO;
using System.Net.Http;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using System.Buffers;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Linq;


namespace BingWallpaperApp
{


    public class FileHashService : IDisposable
    {
        private readonly HttpClient _httpClient;
        private readonly bool _disposeHttpClient;

        /// <summary>
        /// Creates a FileHashService with an external HttpClient (recommended for DI).
        /// </summary>
        public FileHashService(HttpClient httpClient)
        {
            _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
            _disposeHttpClient = false;
        }

        /// <summary>
        /// Creates a FileHashService with an internally managed HttpClient.
        /// </summary>
        public FileHashService()
        {
            _httpClient = new HttpClient();
            _disposeHttpClient = true;
        }

        /// <summary>
        /// Calculates hash from a byte array.
        /// </summary>
        /// <param name="data">Input byte array</param>
        /// <param name="hashAlgorithm">Hash algorithm to use (default SHA-256)</param>
        /// <returns>Lowercase hex string hash</returns>
        public string GetHashFromBytes(
            byte[] data,
            HashAlgorithm? hashAlgorithm = null)
        {
            ArgumentNullException.ThrowIfNull(data);

            if (data.Length == 0)
                throw new ArgumentException("Data array cannot be empty", nameof(data));

            byte[] hash;
            if (hashAlgorithm != null)
            {
                hash = hashAlgorithm.ComputeHash(data);
            }
            else
            {
                hash = SHA256.HashData(data);
            }

            return Convert.ToHexString(hash).ToLowerInvariant();
        }

        /// <summary>
        /// Calculates hash from a portion of a byte array.
        /// </summary>
        /// <param name="data">Input byte array</param>
        /// <param name="offset">Starting offset</param>
        /// <param name="count">Number of bytes to hash</param>
        /// <param name="hashAlgorithm">Hash algorithm to use (default SHA-256)</param>
        /// <returns>Lowercase hex string hash</returns>
        public string GetHashFromBytes(
            byte[] data,
            int offset,
            int count,
            HashAlgorithm? hashAlgorithm = null)
        {
            ArgumentNullException.ThrowIfNull(data);

            if (offset < 0 || offset >= data.Length)
                throw new ArgumentOutOfRangeException(nameof(offset));

            if (count <= 0 || offset + count > data.Length)
                throw new ArgumentOutOfRangeException(nameof(count));

            byte[] hash;
            if (hashAlgorithm != null)
            {
                hash = hashAlgorithm.ComputeHash(data, offset, count);
            }
            else
            {
                // Create a span slice and hash it
                var slice = data.AsSpan(offset, count);
                hash = SHA256.HashData(slice);
            }

            return Convert.ToHexString(hash).ToLowerInvariant();
        }

        /// <summary>
        /// Calculates hash from a ReadOnlySpan<byte>.
        /// </summary>
        /// <param name="data">Input data span</param>
        /// <returns>Lowercase hex string hash</returns>
        public string GetHashFromBytes(ReadOnlySpan<byte> data)
        {
            if (data.IsEmpty)
                throw new ArgumentException("Data cannot be empty", nameof(data));

            byte[] hash = SHA256.HashData(data);
            return Convert.ToHexString(hash).ToLowerInvariant();
        }

        /// <summary>
        /// Calculates hash from a Stream.
        /// </summary>
        /// <param name="stream">Input stream</param>
        /// <param name="hashAlgorithm">Hash algorithm to use (default SHA-256)</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Lowercase hex string hash</returns>
        public async Task<string> GetHashFromStreamAsync(
            Stream stream,
            HashAlgorithm? hashAlgorithm = null,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(stream);

            byte[] hash;
            if (hashAlgorithm != null)
            {
                hash = await hashAlgorithm.ComputeHashAsync(stream, cancellationToken)
                    .ConfigureAwait(false);
            }
            else
            {
                using var sha256 = SHA256.Create();
                hash = await sha256.ComputeHashAsync(stream, cancellationToken)
                    .ConfigureAwait(false);
            }

            return Convert.ToHexString(hash).ToLowerInvariant();
        }

        /// <summary>
        /// Gets a hash from the last N bytes of a file (local path or URL).
        /// </summary>
        /// <param name="path">File path or URL</param>
        /// <param name="bytesToRead">Number of bytes to read from the end (default 10KB)</param>
        /// <param name="hashAlgorithm">Hash algorithm to use (default SHA-256)</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Lowercase hex string hash, or null if file is smaller than bytesToRead</returns>
        public async Task<string?> GetEndHashAsync(
            string path,
            int bytesToRead = 10 * 1024,
            HashAlgorithm? hashAlgorithm = null,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(path);

            if (bytesToRead <= 0)
                throw new ArgumentException("Bytes to read must be positive", nameof(bytesToRead));

            try
            {
                byte[]? data = await ReadEndBytesAsync(path, bytesToRead, cancellationToken)
                    .ConfigureAwait(false);

                if (data == null || data.Length == 0)
                    return null;

                return GetHashFromBytes(data, hashAlgorithm);
            }
            catch (Exception ex) when (ex is not ArgumentException)
            {
                throw new InvalidOperationException(
                    $"Failed to hash end of file: {path}", ex);
            }
        }

        /// <summary>
        /// Gets a hash from the beginning N bytes of a file (local path or URL).
        /// </summary>
        /// <param name="path">File path or URL</param>
        /// <param name="bytesToRead">Number of bytes to read from the start (default 10KB)</param>
        /// <param name="hashAlgorithm">Hash algorithm to use (default SHA-256)</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Lowercase hex string hash, or null if file is smaller than bytesToRead</returns>
        public async Task<string?> GetStartHashAsync(
            string path,
            int bytesToRead = 10 * 1024,
            HashAlgorithm? hashAlgorithm = null,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(path);

            if (bytesToRead <= 0)
                throw new ArgumentException("Bytes to read must be positive", nameof(bytesToRead));

            try
            {
                byte[]? data = await ReadStartBytesAsync(path, bytesToRead, cancellationToken)
                    .ConfigureAwait(false);

                if (data == null || data.Length == 0)
                    return null;

                return GetHashFromBytes(data, hashAlgorithm);
            }
            catch (Exception ex) when (ex is not ArgumentException)
            {
                throw new InvalidOperationException(
                    $"Failed to hash start of file: {path}", ex);
            }
        }

        /// <summary>
        /// Gets hash from the last bytes of multiple files/URLs in parallel.
        /// </summary>
        public async Task<Dictionary<string, string?>> GetEndHashesAsync(
            IEnumerable<string> paths,
            int bytesToRead = 10 * 1024,
            HashAlgorithm? hashAlgorithm = null,
            CancellationToken cancellationToken = default)
        {
            var tasks = paths.Select(path =>
                GetEndHashAsync(path, bytesToRead, hashAlgorithm, cancellationToken));

            var results = await Task.WhenAll(tasks).ConfigureAwait(false);

            return paths.Zip(results, (path, hash) => new { path, hash })
                       .ToDictionary(x => x.path, x => x.hash);
        }

        /// <summary>
        /// Reads the first N bytes from a file (local or remote).
        /// </summary>
        private async Task<byte[]?> ReadStartBytesAsync(
            string path,
            int length,
            CancellationToken cancellationToken)
        {
            if (Uri.TryCreate(path, UriKind.Absolute, out var uri) &&
                (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps))
            {
                return await ReadStartBytesFromUrlAsync(uri, length, cancellationToken)
                    .ConfigureAwait(false);
            }
            else
            {
                return await ReadStartBytesFromFileAsync(path, length, cancellationToken)
                    .ConfigureAwait(false);
            }
        }

        /// <summary>
        /// Reads the first N bytes from a local file.
        /// </summary>
        private static async Task<byte[]?> ReadStartBytesFromFileAsync(
            string filePath,
            int length,
            CancellationToken cancellationToken)
        {
            var fileInfo = new FileInfo(filePath);

            if (!fileInfo.Exists)
                throw new FileNotFoundException($"File not found: {filePath}");

            long fileSize = fileInfo.Length;

            if (fileSize < length)
                return null;

            byte[] buffer = new byte[length];

            await using var stream = new FileStream(
                filePath,
                FileMode.Open,
                FileAccess.Read,
                FileShare.Read,
                bufferSize: 4096,
                useAsync: true);

            int bytesRead = 0;
            while (bytesRead < length)
            {
                int read = await stream.ReadAsync(
                        buffer,
                        bytesRead,
                        length - bytesRead,
                        cancellationToken)
                    .ConfigureAwait(false);

                if (read == 0)
                    break;

                bytesRead += read;
            }

            return bytesRead == length ? buffer : buffer[..bytesRead];
        }

        /// <summary>
        /// Reads the first N bytes from a URL.
        /// </summary>
        private async Task<byte[]?> ReadStartBytesFromUrlAsync(
            Uri uri,
            int length,
            CancellationToken cancellationToken)
        {
            // Check if server supports range requests and get file size
            using var headRequest = new HttpRequestMessage(HttpMethod.Head, uri);
            using var headResponse = await _httpClient.SendAsync(
                    headRequest,
                    HttpCompletionOption.ResponseHeadersRead,
                    cancellationToken)
                .ConfigureAwait(false);

            headResponse.EnsureSuccessStatusCode();

            long? contentLength = headResponse.Content.Headers.ContentLength;
            bool acceptsRanges = headResponse.Headers.AcceptRanges?.Contains("bytes") == true;

            if (contentLength.HasValue && contentLength.Value < length)
                return null;

            // If server supports range requests, get only the first bytes
            if (contentLength.HasValue && acceptsRanges)
            {
                using var rangeRequest = new HttpRequestMessage(HttpMethod.Get, uri);
                rangeRequest.Headers.Range = new System.Net.Http.Headers.RangeHeaderValue(0, length - 1);

                using var rangeResponse = await _httpClient.SendAsync(
                        rangeRequest,
                        HttpCompletionOption.ResponseHeadersRead,
                        cancellationToken)
                    .ConfigureAwait(false);

                rangeResponse.EnsureSuccessStatusCode();

                return await rangeResponse.Content.ReadAsByteArrayAsync(cancellationToken)
                    .ConfigureAwait(false);
            }

            // Fallback: download but stop after reading enough bytes
            using var response = await _httpClient.GetAsync(
                    uri,
                    HttpCompletionOption.ResponseHeadersRead,
                    cancellationToken)
                .ConfigureAwait(false);

            response.EnsureSuccessStatusCode();

            await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken)
                .ConfigureAwait(false);

            byte[] buffer = new byte[length];
            int totalRead = 0;

            while (totalRead < length)
            {
                int read = await stream.ReadAsync(
                        buffer,
                        totalRead,
                        length - totalRead,
                        cancellationToken)
                    .ConfigureAwait(false);

                if (read == 0) break;
                totalRead += read;
            }

            return totalRead == length ? buffer : null;
        }

        /// <summary>
        /// Reads the last N bytes from a file (local or remote).
        /// </summary>
        private async Task<byte[]?> ReadEndBytesAsync(
            string path,
            int length,
            CancellationToken cancellationToken)
        {
            if (Uri.TryCreate(path, UriKind.Absolute, out var uri) &&
                (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps))
            {
                return await ReadEndBytesFromUrlAsync(uri, length, cancellationToken)
                    .ConfigureAwait(false);
            }
            else
            {
                return await ReadEndBytesFromFileAsync(path, length, cancellationToken)
                    .ConfigureAwait(false);
            }
        }

        /// <summary>
        /// Reads the last N bytes from a local file.
        /// </summary>
        private static async Task<byte[]?> ReadEndBytesFromFileAsync(
            string filePath,
            int length,
            CancellationToken cancellationToken)
        {
            var fileInfo = new FileInfo(filePath);

            if (!fileInfo.Exists)
                throw new FileNotFoundException($"File not found: {filePath}");

            long fileSize = fileInfo.Length;

            if (fileSize < length)
                return null;

            byte[] buffer = new byte[length];

            await using var stream = new FileStream(
                filePath,
                FileMode.Open,
                FileAccess.Read,
                FileShare.Read,
                bufferSize: 4096,
                useAsync: true);

            stream.Seek(fileSize - length, SeekOrigin.Begin);

            int bytesRead = 0;
            while (bytesRead < length)
            {
                int read = await stream.ReadAsync(
                        buffer,
                        bytesRead,
                        length - bytesRead,
                        cancellationToken)
                    .ConfigureAwait(false);

                if (read == 0)
                    break;

                bytesRead += read;
            }

            return bytesRead == length ? buffer : buffer[..bytesRead];
        }

        /// <summary>
        /// Reads the last N bytes from a URL using HTTP Range requests.
        /// </summary>
        private async Task<byte[]?> ReadEndBytesFromUrlAsync(
            Uri uri,
            int length,
            CancellationToken cancellationToken)
        {
            using var headRequest = new HttpRequestMessage(HttpMethod.Head, uri);
            using var headResponse = await _httpClient.SendAsync(
                    headRequest,
                    HttpCompletionOption.ResponseHeadersRead,
                    cancellationToken)
                .ConfigureAwait(false);

            headResponse.EnsureSuccessStatusCode();

            long? contentLength = headResponse.Content.Headers.ContentLength;
            bool acceptsRanges = headResponse.Headers.AcceptRanges?.Contains("bytes") == true;

            if (contentLength.HasValue && contentLength.Value < length)
                return null;

            if (contentLength.HasValue && acceptsRanges)
            {
                using var rangeRequest = new HttpRequestMessage(HttpMethod.Get, uri);
                rangeRequest.Headers.Range = new System.Net.Http.Headers.RangeHeaderValue(
                    contentLength.Value - length,
                    contentLength.Value - 1);

                using var rangeResponse = await _httpClient.SendAsync(
                        rangeRequest,
                        HttpCompletionOption.ResponseHeadersRead,
                        cancellationToken)
                    .ConfigureAwait(false);

                rangeResponse.EnsureSuccessStatusCode();

                return await rangeResponse.Content.ReadAsByteArrayAsync(cancellationToken)
                    .ConfigureAwait(false);
            }

            using var response = await _httpClient.GetAsync(
                    uri,
                    HttpCompletionOption.ResponseHeadersRead,
                    cancellationToken)
                .ConfigureAwait(false);

            response.EnsureSuccessStatusCode();

            await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken)
                .ConfigureAwait(false);

            if (contentLength.HasValue && contentLength.Value > length)
            {
                return await ReadLastBytesFromStreamAsync(
                        stream,
                        contentLength.Value,
                        length,
                        cancellationToken)
                    .ConfigureAwait(false);
            }

            return await ReadLastBytesFromStreamUnknownLengthAsync(
                    stream,
                    length,
                    cancellationToken)
                .ConfigureAwait(false);
        }

        /// <summary>
        /// Reads the last N bytes from a stream with known length by seeking.
        /// </summary>
        private static async Task<byte[]> ReadLastBytesFromStreamAsync(
            Stream stream,
            long totalLength,
            int length,
            CancellationToken cancellationToken)
        {
            byte[] buffer = new byte[length];
            long bytesToSkip = totalLength - length;

            byte[] skipBuffer = ArrayPool<byte>.Shared.Rent(8192);
            try
            {
                long skipped = 0;
                while (skipped < bytesToSkip)
                {
                    int toRead = (int)Math.Min(skipBuffer.Length, bytesToSkip - skipped);
                    int read = await stream.ReadAsync(skipBuffer, 0, toRead, cancellationToken)
                        .ConfigureAwait(false);
                    if (read == 0) break;
                    skipped += read;
                }
            }
            finally
            {
                ArrayPool<byte>.Shared.Return(skipBuffer);
            }

            int totalRead = 0;
            while (totalRead < length)
            {
                int read = await stream.ReadAsync(
                        buffer,
                        totalRead,
                        length - totalRead,
                        cancellationToken)
                    .ConfigureAwait(false);

                if (read == 0) break;
                totalRead += read;
            }

            return totalRead == length ? buffer : buffer[..totalRead];
        }

        /// <summary>
        /// Reads the last N bytes from a stream of unknown length using a circular buffer.
        /// </summary>
        private static async Task<byte[]> ReadLastBytesFromStreamUnknownLengthAsync(
            Stream stream,
            int length,
            CancellationToken cancellationToken)
        {
            var buffer = new byte[length];
            int position = 0;
            int totalBytesRead = 0;

            byte[] readBuffer = ArrayPool<byte>.Shared.Rent(8192);
            try
            {
                int bytesRead;
                while ((bytesRead = await stream.ReadAsync(
                        readBuffer,
                        0,
                        readBuffer.Length,
                        cancellationToken)
                    .ConfigureAwait(false)) > 0)
                {
                    totalBytesRead += bytesRead;

                    for (int i = 0; i < bytesRead; i++)
                    {
                        buffer[position] = readBuffer[i];
                        position = (position + 1) % length;
                    }
                }
            }
            finally
            {
                ArrayPool<byte>.Shared.Return(readBuffer);
            }

            if (totalBytesRead < length)
                return null;

            var result = new byte[length];
            Array.Copy(buffer, position, result, 0, length - position);
            Array.Copy(buffer, 0, result, length - position, position);

            return result;
        }

        public void Dispose()
        {
            if (_disposeHttpClient)
            {
                _httpClient?.Dispose();
            }
        }
    }
}
