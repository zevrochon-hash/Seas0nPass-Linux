using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Seas0nPass.Models;

namespace Seas0nPass.Services
{
    public class ITunesService
    {
        private readonly ILogger<ITunesService> _logger;

        public ITunesService(ILogger<ITunesService> logger)
        {
            _logger = logger;
        }

        public async Task<ITunesCheckResult> CheckAvailabilityAsync()
        {
            // On Linux, we check for libimobiledevice tools (ideviceinfo, irecovery, etc.)
            // instead of iTunes

            try
            {
                // Check for ideviceinfo (part of libimobiledevice)
                var ideviceInfo = await RunCommandAsync("ideviceinfo", "--version");
                if (!string.IsNullOrWhiteSpace(ideviceInfo))
                {
                    // Check for irecovery
                    var irecoveryInfo = await RunCommandAsync("irecovery", "-V");
                    
                    return new ITunesCheckResult
                    {
                        IsAvailable = true,
                        Version = $"libimobiledevice {ideviceInfo.Trim()} / irecovery {irecoveryInfo.Trim()}",
                        Message = "libimobiledevice tools found"
                    };
                }

                // Check for irecovery directly
                var irecoveryDirect = await RunCommandAsync("irecovery", "-V");
                if (!string.IsNullOrWhiteSpace(irecoveryDirect))
                {
                    return new ITunesCheckResult
                    {
                        IsAvailable = true,
                        Version = $"irecovery {irecoveryDirect.Trim()}",
                        Message = "irecovery found"
                    };
                }

                return new ITunesCheckResult
                {
                    IsAvailable = false,
                    Message = "libimobiledevice/irecovery not found. Install with: sudo apt install libimobiledevice-utils libirecovery-utils"
                };
            }
            catch (Exception ex)
            {
                return new ITunesCheckResult
                {
                    IsAvailable = false,
                    Message = $"Error checking tools: {ex.Message}"
                };
            }
        }

        public async Task<bool> IsDeviceConnectedAsync()
        {
            try
            {
                // Check if device is connected using idevice_id
                var result = await RunCommandAsync("idevice_id", "-l");
                return !string.IsNullOrWhiteSpace(result) && result.Contains("05ac");
            }
            catch
            {
                return false;
            }
        }

        public async Task<string?> GetDeviceInfoAsync()
        {
            try
            {
                return await RunCommandAsync("ideviceinfo", "");
            }
            catch
            {
                return null;
            }
        }

        private async Task<string> RunCommandAsync(string command, string arguments)
        {
            try
            {
                var process = System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = command,
                    Arguments = arguments,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                });

                if (process != null)
                {
                    await process.WaitForExitAsync();
                    if (process.ExitCode == 0)
                    {
                        return await process.StandardOutput.ReadToEndAsync();
                    }
                    var error = await process.StandardError.ReadToEndAsync();
                    throw new Exception($"Command failed: {error}");
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to run {command}: {ex.Message}", ex);
            }
            return string.Empty;
        }
    }
}