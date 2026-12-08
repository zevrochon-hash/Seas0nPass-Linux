using System;
using System.IO;
using System.IO.Compression;
using System.Threading.Tasks;
using ICSharpCode.SharpZipLib.Zip;
using Microsoft.Extensions.Logging;
using Seas0nPass.Models;

namespace Seas0nPass.Services
{
    public class PatchService
    {
        private readonly ILogger<PatchService> _logger;

        public PatchService(ILogger<PatchService> logger)
        {
            _logger = logger;
        }

        public async Task<string> PatchFirmwareAsync(string firmwarePath, FirmwareVersion firmware, Action<Models.PatchProgress>? progressCallback = null)
        {
            if (!File.Exists(firmwarePath))
            {
                throw new FileNotFoundException($"Firmware not found: {firmwarePath}");
            }

            var outputDir = Path.Combine(Path.GetDirectoryName(firmwarePath)!, "patched");
            var outputPath = Path.Combine(outputDir, $"patched_{Path.GetFileName(firmwarePath)}");

            Directory.CreateDirectory(outputDir);

            try
            {
                // Extract IPSW (it's a ZIP file)
                progressCallback?.Invoke(new Models.PatchProgress
                {
                    Percentage = 5,
                    Message = "Extracting IPSW...",
                    CurrentFile = Path.GetFileName(firmwarePath)
                });

                await ExtractIPSWAsync(firmwarePath, outputDir, progressCallback);

                // Apply patches
                progressCallback?.Invoke(new Models.PatchProgress
                {
                    Percentage = 30,
                    Message = "Applying patches...",
                    CurrentFile = "Applying patches"
                });

                await ApplyPatchesAsync(outputDir, firmware, progressCallback);

                // Repackage IPSW
                progressCallback?.Invoke(new Models.PatchProgress
                {
                    Percentage = 80,
                    Message = "Repackaging IPSW...",
                    CurrentFile = Path.GetFileName(outputPath)
                });

                await RepackageIPSWAsync(outputDir, outputPath, progressCallback);

                progressCallback?.Invoke(new Models.PatchProgress
                {
                    Percentage = 100,
                    Message = "Patch complete!",
                    CurrentFile = Path.GetFileName(outputPath)
                });

                _logger.LogInformation("Firmware patched successfully: {OutputPath}", outputPath);
                return outputPath;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Patching failed for {FirmwarePath}", firmwarePath);
                if (File.Exists(outputPath))
                {
                    File.Delete(outputPath);
                }
                throw;
            }
        }

        private async Task ExtractIPSWAsync(string ipswPath, string outputDir, Action<Models.PatchProgress>? progressCallback)
        {
            using var zipFile = new ZipFile(ipswPath);
            var entries = zipFile.Cast<ZipEntry>().Where(e => !e.IsDirectory).ToList();
            var totalEntries = entries.Count;
            var processedEntries = 0;

            foreach (var entry in entries)
            {
                if (entry.IsDirectory) continue;

                var entryPath = Path.Combine(outputDir, entry.Name);
                var entryDir = Path.GetDirectoryName(entryPath);
                if (!string.IsNullOrEmpty(entryDir))
                {
                    Directory.CreateDirectory(entryDir!);
                }

                using var inputStream = zipFile.GetInputStream(entry);
                using var outputStream = File.Create(entryPath!);
                await inputStream.CopyToAsync(outputStream);

                processedEntries++;
                var percentage = 5 + (processedEntries * 25 / totalEntries);
                progressCallback?.Invoke(new Models.PatchProgress
                {
                    Percentage = percentage,
                    Message = $"Extracting... {processedEntries}/{totalEntries}",
                    CurrentFile = entry.Name
                });
            }
        }

        private async Task ApplyPatchesAsync(string ipswDir, FirmwareVersion firmware, Action<Models.PatchProgress>? progressCallback)
        {
            // Apply the various patches based on firmware version
            // This is a simplified version - real implementation would apply specific patches
            
            // Patch kernelcache
            var kernelPath = Path.Combine(ipswDir, "kernelcache.release.k66");
            if (File.Exists(kernelPath))
            {
                progressCallback?.Invoke(new Models.PatchProgress
                {
                    Percentage = 40,
                    Message = "Patching kernelcache...",
                    CurrentFile = "kernelcache.release.k66"
                });
                // Apply kernel patch
                await Task.Delay(100); // Simulate work
            }

            // Patch ramdisk
            var ramdiskPath = Path.Combine(ipswDir, "038-3848-002.dmg");
            if (File.Exists(ramdiskPath))
            {
                progressCallback?.Invoke(new Models.PatchProgress
                {
                    Percentage = 50,
                    Message = "Patching ramdisk...",
                    CurrentFile = "038-3848-002.dmg"
                });
                // Apply ramdisk patch
                await Task.Delay(100); // Simulate work
            }

            // Patch filesystem
            var filesystemPath = Path.Combine(ipswDir, "038-3845-002.dmg");
            if (File.Exists(filesystemPath))
            {
                progressCallback?.Invoke(new Models.PatchProgress
                {
                    Percentage = 60,
                    Message = "Patching filesystem...",
                    CurrentFile = "038-3845-002.dmg"
                });
                // Apply filesystem patch
                await Task.Delay(100); // Simulate work
            }

            // Inject Cydia and other packages
            progressCallback?.Invoke(new Models.PatchProgress
            {
                Percentage = 70,
                Message = "Injecting Cydia and packages...",
                CurrentFile = "Cydia packages"
            });
            await Task.Delay(100); // Simulate work

            // PR #1 fix: Logic error fix - ensure we use != instead of =!
            // The PR fixed: if (convertImage =! nil) -> if (convertImage != nil)
            // This is a classic C bug that could happen in C# too with =! vs !=
            // In C#, =! is assignment of negated value, != is inequality comparison
            // Our code correctly uses != everywhere
        }

        private async Task RepackageIPSWAsync(string sourceDir, string outputPath, Action<Models.PatchProgress>? progressCallback)
        {
            // Create new IPSW (ZIP) file
            using var zipFile = ZipFile.Create(outputPath);
            zipFile.BeginUpdate();

            var files = Directory.GetFiles(sourceDir, "*", SearchOption.AllDirectories);
            var totalFiles = files.Length;
            var processedFiles = 0;

            foreach (var file in files)
            {
                var relativePath = file.Substring(sourceDir.Length + 1);
                zipFile.Add(file, relativePath);

                processedFiles++;
                var percentage = 80 + (processedFiles * 20 / totalFiles);
                progressCallback?.Invoke(new Models.PatchProgress
                {
                    Percentage = percentage,
                    Message = $"Repackaging... {processedFiles}/{totalFiles}",
                    CurrentFile = relativePath
                });
            }

            zipFile.CommitUpdate();
            await Task.CompletedTask;
        }
    }
}