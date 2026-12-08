using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;
using Seas0nPass.Services;
using Seas0nPass.Models;

namespace Seas0nPass.ViewModels
{
    public partial class MainViewModel : ViewModelBase
    {
        private readonly ILogger<MainViewModel> _logger;
        private readonly FirmwareService _firmwareService;
        private readonly ITunesService _iTunesService;

        [ObservableProperty]
        private object _currentView;

        [ObservableProperty]
        private FirmwareVersion? _selectedFirmware;

        [ObservableProperty]
        private bool _isTetherAvailable;

        public MainViewModel(
            ILogger<MainViewModel> logger,
            FirmwareService firmwareService,
            ITunesService iTunesService,
            StartViewModel startViewModel,
            DownloadViewModel downloadViewModel,
            PatchViewModel patchViewModel,
            DFUViewModel dfuViewModel,
            TetherViewModel tetherViewModel)
        {
            _logger = logger;
            _firmwareService = firmwareService;
            _iTunesService = iTunesService;

            // Initialize sub-view models
            StartViewModel = startViewModel;
            DownloadViewModel = downloadViewModel;
            PatchViewModel = patchViewModel;
            DFUViewModel = dfuViewModel;
            TetherViewModel = tetherViewModel;

            // Set up navigation
            StartViewModel.NavigateToDownload += OnNavigateToDownload;
            DownloadViewModel.NavigateToPatch += OnNavigateToPatch;
            PatchViewModel.NavigateToDFU += OnNavigateToDFU;
            DFUViewModel.NavigateToTether += OnNavigateToTether;
            DFUViewModel.NavigateToStart += OnNavigateToStart;
            TetherViewModel.NavigateToStart += OnNavigateToStart;

            // Start with the start view
            CurrentView = StartViewModel;
            
            _ = InitializeAsync();
        }

        public StartViewModel StartViewModel { get; }
        public DownloadViewModel DownloadViewModel { get; }
        public PatchViewModel PatchViewModel { get; }
        public DFUViewModel DFUViewModel { get; }
        public TetherViewModel TetherViewModel { get; }

        private async Task InitializeAsync()
        {
            try
            {
                IsBusy = true;
                ShowMessage("Loading firmware versions...");
                
                var versions = await _firmwareService.GetFirmwareVersionsAsync();
                StartViewModel.FirmwareVersions = versions;
                
                // Check if tether is available
                IsTetherAvailable = await _firmwareService.IsTetherAvailableAsync();
                
                ShowMessage("Ready");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to initialize");
                ShowError($"Initialization failed: {ex.Message}");
            }
            finally
            {
                IsBusy = false;
            }
        }

        private void OnNavigateToDownload(object? sender, FirmwareVersion firmware)
        {
            SelectedFirmware = firmware;
            DownloadViewModel.SelectedFirmware = firmware;
            CurrentView = DownloadViewModel;
        }

        private void OnNavigateToPatch(object? sender, EventArgs e)
        {
            CurrentView = PatchViewModel;
        }

        private void OnNavigateToDFU(object? sender, EventArgs e)
        {
            CurrentView = DFUViewModel;
        }

        private void OnNavigateToTether(object? sender, EventArgs e)
        {
            CurrentView = TetherViewModel;
        }

        private void OnNavigateToStart(object? sender, EventArgs e)
        {
            CurrentView = StartViewModel;
        }

        [RelayCommand]
        private async Task CheckITunesAsync()
        {
            try
            {
                IsBusy = true;
                ShowMessage("Checking iTunes/libimobiledevice...");
                
                var result = await _iTunesService.CheckAvailabilityAsync();
                if (result.IsAvailable)
                {
                    ShowMessage($"Found: {result.Version}");
                }
                else
                {
                    ShowError($"iTunes/libimobiledevice not found: {result.Message}");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to check iTunes");
                ShowError($"Check failed: {ex.Message}");
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}