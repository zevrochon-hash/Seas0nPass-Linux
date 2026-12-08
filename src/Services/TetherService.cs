using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Seas0nPass.Models;

namespace Seas0nPass.Services
{
    public class TetherService
    {
        private readonly ILogger<TetherService> _logger;

        public TetherService(ILogger<TetherService> logger)
        {
            _logger = logger;
        }

        public async Task<bool> TetherBootAsync(Action<Models.TetherProgress>? progressCallback = null)
        {
            _logger.LogInformation("Starting tethered boot...");

            try
            {
                progressCallback?.Invoke(new Models.TetherProgress
                {
                    Percentage = 10,
                    Message = "Waiting for device in DFU mode...",
                    CurrentStep = "Wait for DFU"
                });

                // Wait for device in DFU mode
                await WaitForDFUModeAsync(progressCallback);

                progressCallback?.Invoke(new Models.TetherProgress
                {
                    Percentage = 30,
                    Message = "Uploading iBSS...",
                    CurrentStep = "Upload iBSS"
                });

                // Upload iBSS
                await UploadIBSSAsync(progressCallback);

                progressCallback?.Invoke(new Models.TetherProgress
                {
                    Percentage = 50,
                    Message = "Uploading iBEC...",
                    CurrentStep = "Upload iBEC"
                });

                // Upload iBEC
                await UploadIBECAsync(progressCallback);

                progressCallback?.Invoke(new Models.TetherProgress
                {
                    Percentage = 70,
                    Message = "Sending boot command...",
                    CurrentStep = "Boot"
                });

                // Send boot command
                await SendBootCommandAsync(progressCallback);

                progressCallback?.Invoke(new Models.TetherProgress
                {
                    Percentage = 100,
                    Message = "Tethered boot complete!",
                    CurrentStep = "Complete"
                });

                _logger.LogInformation("Tethered boot completed successfully");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Tethered boot failed");
                return false;
            }
        }

        private async Task WaitForDFUModeAsync(Action<Models.TetherProgress>? progressCallback)
        {
            // Same as DFU service - wait for device in DFU mode
            var maxAttempts = 60;
            var attempt = 0;

            while (attempt < maxAttempts)
            {
                var isInDFU = await CheckDFUModeAsync();
                if (isInDFU)
                {
                    return;
                }

                progressCallback?.Invoke(new Models.TetherProgress
                {
                    Percentage = 10,
                    Message = $"Waiting for device in DFU mode... ({maxAttempts - attempt}s)",
                    CurrentStep = "Wait for DFU"
                });

                await Task.Delay(1000);
                attempt++;
            }

            throw new TimeoutException("Timed out waiting for device in DFU mode");
        }

        private async Task<bool> CheckDFUModeAsync()
        {
            try
            {
                var process = System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = "lsusb",
                    Arguments = "-d 05ac:1227",
                    RedirectStandardOutput = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                });

                if (process != null)
                {
                    await process.WaitForExitAsync();
                    var output = await process.StandardOutput.ReadToEndAsync();
                    return !string.IsNullOrWhiteSpace(output) && output.Contains("05ac:1227");
                }
            }
            catch { }
            return false;
        }

        private async Task UploadIBSSAsync(Action<Models.TetherProgress>? progressCallback)
        {
            // irecovery -f iBSS.k66ap.RELEASE.dfu
            await RunIRecoveryCommand("-f", "iBSS.k66ap.RELEASE.dfu");
            await Task.Delay(1000);
        }

        private async Task UploadIBECAsync(Action<Models.TetherProgress>? progressCallback)
        {
            // irecovery -f iBEC.k66ap.RELEASE.dfu
            await RunIRecoveryCommand("-f", "iBEC.k66ap.RELEASE.dfu");
            await Task.Delay(1000);
        }

        private async Task SendBootCommandAsync(Action<Models.TetherProgress>? progressCallback)
        {
            // irecovery -c bootx
            await RunIRecoveryCommand("-c", "bootx");
            await Task.Delay(2000);
        }

        private async Task<bool> RunIRecoveryCommand(params string[] args)
        {
            try
            {
                var process = System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = "irecovery",
                    Arguments = string.Join(" ", args),
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                });

                if (process != null)
                {
                    await process.WaitForExitAsync();
                    return process.ExitCode == 0;
                }
            }
            catch (Exception ex)
            {
                // Log error
            }
            return false;
        }
    }
}