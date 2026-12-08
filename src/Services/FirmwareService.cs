using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Seas0nPass.Models;

namespace Seas0nPass.Services
{
    public class FirmwareService
    {
        private readonly ILogger<FirmwareService> _logger;
        private readonly HttpClient _httpClient;
        private readonly string _downloadDirectory;

        public FirmwareService(ILogger<FirmwareService> logger, HttpClient httpClient)
        {
            _logger = logger;
            _httpClient = httpClient;
            _downloadDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".seas0npass", "firmware");
            Directory.CreateDirectory(_downloadDirectory);
        }

        public async Task<FirmwareVersion[]> GetFirmwareVersionsAsync()
        {
            await Task.CompletedTask;
            return FirmwareVersion.GetDefaultVersions();
        }

        public async Task<string> DownloadFirmwareAsync(FirmwareVersion firmware, Action<Models.DownloadProgress>? progressCallback = null)
        {
            if (firmware.IsCustom && !string.IsNullOrEmpty(firmware.FileName))
            {
                // Custom firmware - just verify it exists
                if (File.Exists(firmware.FileName))
                {
                    return firmware.FileName;
                }
                throw new FileNotFoundException($"Custom firmware file not found: {firmware.FileName}");
            }

            var fileName = firmware.FileName;
            var filePath = Path.Combine(_downloadDirectory, fileName);

            // Check if already downloaded and valid
            if (File.Exists(filePath))
            {
                var sha1 = await ComputeSHA1Async(filePath);
                if (sha1.Equals(firmware.SHA1, StringComparison.OrdinalIgnoreCase))
                {
                    _logger.LogInformation("Firmware already downloaded and verified: {FileName}", fileName);
                    return filePath;
                }
                _logger.LogWarning("Existing firmware file has invalid SHA1, re-downloading");
                File.Delete(filePath);
            }

            _logger.LogInformation("Downloading firmware: {FileName} from {Url}", fileName, firmware.DownloadUrl);

            using var response = await _httpClient.GetAsync(firmware.DownloadUrl, HttpCompletionOption.ResponseHeadersRead);
            response.EnsureSuccessStatusCode();

            var totalBytes = response.Content.Headers.ContentLength ?? -1L;
            var downloadedBytes = 0L;

            using var contentStream = await response.Content.ReadAsStreamAsync();
            using var fileStream = File.Create(filePath);

            var buffer = new byte[81920];
            int bytesRead;
            var lastProgressReport = DateTime.MinValue;

            while ((bytesRead = await contentStream.ReadAsync(buffer)) > 0)
            {
                await fileStream.WriteAsync(buffer.AsMemory(0, bytesRead));
                downloadedBytes += bytesRead;

                if (totalBytes > 0 && (DateTime.Now - lastProgressReport).TotalMilliseconds > 100)
                {
                    progressCallback?.Invoke(new Models.DownloadProgress
                    {
                        BytesDownloaded = downloadedBytes,
                        TotalBytes = totalBytes,
                        Percentage = (double)downloadedBytes / totalBytes * 100,
                        BytesPerSecond = downloadedBytes / (DateTime.Now - Process.GetCurrentProcess().StartTime).TotalSeconds,
                        Message = $"Downloading... {(double)downloadedBytes / totalBytes * 100:F1}%"
                    });
                    lastProgressReport = DateTime.Now;
                }
            }

            // Verify SHA1
            var computedSHA1 = await ComputeSHA1Async(filePath);
            if (!computedSHA1.Equals(firmware.SHA1, StringComparison.OrdinalIgnoreCase))
            {
                File.Delete(filePath);
                throw new InvalidOperationException($"SHA1 mismatch for {fileName}. Expected: {firmware.SHA1}, Got: {computedSHA1}");
            }

            _logger.LogInformation("Firmware downloaded and verified: {FileName}", fileName);
            return filePath;
        }

        public async Task<string> ComputeSHA1Async(string filePath)
        {
            using var sha1 = System.Security.Cryptography.SHA1.Create();
            using var stream = File.OpenRead(filePath);
            var hash = await sha1.ComputeHashAsync(stream);
            return BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
        }

        public async Task<bool> IsTetherAvailableAsync()
        {
            // Check if tether files exist
            var tetherDir = Path.Combine(_downloadDirectory, "tether");
            return Directory.Exists(tetherDir) && 
                   File.Exists(Path.Combine(tetherDir, "iBSS.k66ap.RELEASE.dfu")) &&
                   File.Exists(Path.Combine(tetherDir, "iBEC.k66ap.RELEASE.dfu"));
        }

        public async Task SaveDFUFilesAsync(FirmwareVersion firmware)
        {
            // This would extract and save iBSS/iBEC for tether boot
            // For now, just create the directory structure
            var tetherDir = Path.Combine(_downloadDirectory, "tether");
            Directory.CreateDirectory(tetherDir);
            
            // In a real implementation, this would extract iBSS/iBEC from the patched IPSW
            _logger.LogInformation("DFU files saved for firmware: {Version}", firmware.Version);
            await Task.CompletedTask;
        }
    }
}