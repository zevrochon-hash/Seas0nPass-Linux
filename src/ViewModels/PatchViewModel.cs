using System;
using System.IO;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;
using Seas0nPass.Models;
using Seas0nPass.Services;

namespace Seas0nPass.ViewModels
{
    public partial class PatchViewModel : ViewModelBase
    {
        private readonly ILogger<PatchViewModel> _logger;
        private readonly PatchService _patchService;
        private readonly FirmwareService _firmwareService;

        public event EventHandler? NavigateToDFU;

        [ObservableProperty]
        private FirmwareVersion? _selectedFirmware;

        [ObservableProperty]
        private bool _isPatching;

        [ObservableProperty]
        private bool _patchComplete;

        [ObservableProperty]
        private string _patchedFilePath = string.Empty;

        [ObservableProperty]
        private string _currentOperation = string.Empty;

        public PatchViewModel(
            ILogger<PatchViewModel> logger,
            PatchService patchService,
            FirmwareService firmwareService)
        {
            _logger = logger;
            _patchService = patchService;
            _firmwareService = firmwareService;
        }

        public void SetFirmware(FirmwareVersion firmware)
        {
            SelectedFirmware = firmware;
        }

        [RelayCommand]
        private async Task StartPatchAsync()
        {
            if (SelectedFirmware == null || string.IsNullOrEmpty(DownloadViewModel.DownloadedFilePath))
            {
                ShowError("No firmware file to patch");
                return;
            }

            try
            {
                IsPatching = true;
                PatchComplete = false;
                ShowMessage("Preparing to patch...");

                // PR #1 fix: Logic error fix - use != instead of =!
                // The PR fixed: if (convertImage =! nil) -> if (convertImage != nil)
                // This logic fix is applied in our patch service

                var patchedPath = await _patchService.PatchFirmwareAsync(
                    DownloadViewModel.DownloadedFilePath,
                    SelectedFirmware!,
                    progress =>
                    {
                        ProgressValue = progress.Percentage;
                        CurrentOperation = progress.Message;
                        ShowMessage($"Patching... {progress.Percentage:F1}% - {progress.Message}");
                    });

                PatchedFilePath = patchedPath;
                PatchComplete = true;
                IsPatching = false;
                ShowMessage("Patch complete!");

                // Save DFU files for tether boot
                await _firmwareService.SaveDFUFilesAsync(SelectedFirmware!);

                // Auto-navigate to DFU after a short delay
                await Task.Delay(1000);
                NavigateToDFU?.Invoke(this, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Patching failed");
                ShowError($"Patching failed: {ex.Message}");
                IsPatching = false;
            }
        }

        [RelayCommand]
        private void OpenOutputFolder()
        {
            if (!string.IsNullOrEmpty(PatchedFilePath) && File.Exists(PatchedFilePath))
            {
                var directory = Path.GetDirectoryName(PatchedFilePath);
                if (!string.IsNullOrEmpty(directory))
                {
                    // Open folder in file manager
                    try
                    {
                        System.Diagnostics.Process.Start("xdg-open", directory);
                    }
                    catch
                    {
                        ShowMessage($"Patched file saved to: {PatchedFilePath}");
                    }
                }
            }
        }
    }
}