using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;
using Seas0nPass.Models;
using Seas0nPass.Services;

namespace Seas0nPass.ViewModels
{
    public partial class DFUViewModel : ViewModelBase
    {
        private readonly ILogger<DFUViewModel> _logger;
        private readonly DFUService _dfuService;
        private readonly ITunesService _iTunesService;

        public event EventHandler? NavigateToTether;
        public event EventHandler? NavigateToStart;

        [ObservableProperty]
        private bool _isInDFUMode;

        [ObservableProperty]
        private bool _isRestoring;

        [ObservableProperty]
        private bool _restoreComplete;

        [ObservableProperty]
        private bool _showTetherButton;

        [ObservableProperty]
        private string _deviceStatus = "Waiting for device...";

        public DFUViewModel(
            ILogger<DFUViewModel> logger,
            DFUService dfuService,
            ITunesService iTunesService)
        {
            _logger = logger;
            _dfuService = dfuService;
            _iTunesService = iTunesService;
        }

        [RelayCommand]
        private async Task EnterDFUModeAsync()
        {
            try
            {
                IsBusy = true;
                ShowMessage("Waiting for device in DFU mode...");
                DeviceStatus = "Waiting for device in DFU mode...";

                // PR #17 fix: Use continue instead of return in error handling
                // This prevents hangs when waiting for DFU mode
                var success = await _dfuService.WaitForDFUModeAsync(
                    status => 
                    {
                        DeviceStatus = status;
                        ShowMessage(status);
                    });

                if (success)
                {
                    IsInDFUMode = true;
                    ShowMessage("Device found in DFU mode!");
                    DeviceStatus = "Device found in DFU mode. Ready to restore.";
                    
                    // Auto-start restore
                    await StartRestoreAsync();
                }
                else
                {
                    ShowError("Failed to detect device in DFU mode");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to enter DFU mode");
                ShowError($"Failed: {ex.Message}");
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private async Task StartRestoreAsync()
        {
            if (!IsInDFUMode) return;

            try
            {
                IsRestoring = true;
                ShowMessage("Starting restore...");

                var success = await _dfuService.RestoreAsync(
                    PatchViewModel.PatchedFilePath,
                    progress =>
                    {
                        ProgressValue = progress.Percentage;
                        ShowMessage($"Restoring... {progress.Percentage:F1}%");
                    });

                if (success)
                {
                    RestoreComplete = true;
                    IsRestoring = false;
                    ShowMessage("Restore complete!");
                    DeviceStatus = "Restore complete!";

                    // Check if tether is needed
                    // This would be determined by the firmware version
                    ShowTetherButton = true;
                }
                else
                {
                    ShowError("Restore failed");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Restore failed");
                ShowError($"Restore failed: {ex.Message}");
                IsRestoring = false;
            }
        }

        [RelayCommand]
        private void GoToTether()
        {
            NavigateToTether?.Invoke(this, EventArgs.Empty);
        }

        [RelayCommand]
        private void GoToStart()
        {
            NavigateToStart?.Invoke(this, EventArgs.Empty);
        }

        [RelayCommand]
        private async Task CheckITunesAsync()
        {
            try
            {
                IsBusy = true;
                var result = await _iTunesService.CheckAvailabilityAsync();
                if (result.IsAvailable)
                {
                    ShowMessage($"Found: {result.Version}");
                }
                else
                {
                    ShowError($"Not found: {result.Message}");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "iTunes check failed");
                ShowError($"Check failed: {ex.Message}");
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}