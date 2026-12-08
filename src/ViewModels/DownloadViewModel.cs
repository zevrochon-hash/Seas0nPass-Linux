using System;
using System.Net.Http;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;
using Seas0nPass.Models;
using Seas0nPass.Services;

namespace Seas0nPass.ViewModels
{
    public partial class DownloadViewModel : ViewModelBase
    {
        private readonly ILogger<DownloadViewModel> _logger;
        private readonly FirmwareService _firmwareService;
        private readonly HttpClient _httpClient;

        public event EventHandler? NavigateToPatch;

        [ObservableProperty]
        private FirmwareVersion? _selectedFirmware;

        [ObservableProperty]
        private bool _isDownloading;

        [ObservableProperty]
        private bool _downloadComplete;

        [ObservableProperty]
        private string _downloadedFilePath = string.Empty;

        [ObservableProperty]
        private long _bytesDownloaded;

        [ObservableProperty]
        private long _totalBytes;

        public DownloadViewModel(
            ILogger<DownloadViewModel> logger,
            FirmwareService firmwareService,
            HttpClient httpClient)
        {
            _logger = logger;
            _firmwareService = firmwareService;
            _httpClient = httpClient;
        }

        partial void OnSelectedFirmwareChanged(FirmwareVersion? value)
        {
            if (value != null)
            {
                _ = StartDownloadAsync();
            }
        }

        [RelayCommand]
        private void CancelDownload()
        {
            IsDownloading = false;
            ShowMessage("Download cancelled");
        }

        [RelayCommand]
        private void RetryDownload()
        {
            DownloadComplete = false;
            _ = StartDownloadAsync();
        }

        private async Task StartDownloadAsync()
        {
            if (SelectedFirmware == null) return;

            try
            {
                IsDownloading = true;
                DownloadComplete = false;
                BytesDownloaded = 0;
                TotalBytes = 0;
                ShowMessage($"Downloading {SelectedFirmware.Version}...");

                var filePath = await _firmwareService.DownloadFirmwareAsync(
                    SelectedFirmware,
                    progress => 
                    {
                        BytesDownloaded = progress.BytesDownloaded;
                        TotalBytes = progress.TotalBytes;
                        ProgressValue = progress.Percentage;
                        ShowMessage($"Downloading... {progress.Percentage:F1}%");
                    });

                DownloadedFilePath = filePath;
                DownloadComplete = true;
                IsDownloading = false;
                ShowMessage("Download complete!");

                // Auto-navigate to patch after a short delay
                await Task.Delay(1000);
                NavigateToPatch?.Invoke(this, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Download failed");
                ShowError($"Download failed: {ex.Message}");
                IsDownloading = false;
            }
        }
    }
}