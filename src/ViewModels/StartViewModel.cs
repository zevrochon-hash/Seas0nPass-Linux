using System;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Seas0nPass.Models;

namespace Seas0nPass.ViewModels
{
    public partial class StartViewModel : ViewModelBase
    {
        public event EventHandler<FirmwareVersion>? NavigateToDownload;

        [ObservableProperty]
        private ObservableCollection<FirmwareVersion> _firmwareVersions = new();

        [ObservableProperty]
        private FirmwareVersion? _selectedFirmware;

        [ObservableProperty]
        private bool _isCustomIPSW;

        [ObservableProperty]
        private string _customIPSWPath = string.Empty;

        [ObservableProperty]
        private bool _showTetherButton;

        [ObservableProperty]
        private bool _isTetherRequired;

        public StartViewModel()
        {
            // Default to latest firmware
        }

        partial void OnSelectedFirmwareChanged(FirmwareVersion? value)
        {
            if (value != null)
            {
                IsTetherRequired = value.RequiresTether;
                ShowTetherButton = value.RequiresTether;
            }
        }

        [RelayCommand]
        private void CreateIPSW()
        {
            if (IsCustomIPSW)
            {
                if (string.IsNullOrWhiteSpace(CustomIPSWPath))
                {
                    ShowError("Please select a custom IPSW file");
                    return;
                }
                // Handle custom IPSW
                NavigateToDownload?.Invoke(this, new FirmwareVersion
                {
                    Version = "Custom",
                    Build = "Custom",
                    FileName = CustomIPSWPath,
                    IsCustom = true
                });
            }
            else if (SelectedFirmware != null)
            {
                NavigateToDownload?.Invoke(this, SelectedFirmware);
            }
            else
            {
                ShowError("Please select a firmware version");
            }
        }

        [RelayCommand]
        private void TetherBoot()
        {
            if (ShowTetherButton)
            {
                // Navigate to tether view
                // This will be handled by MainViewModel
            }
        }

        [RelayCommand]
        private void BrowseCustomIPSW()
        {
            // This will be implemented with a file dialog in the view
            // For now, just show a message
            ShowMessage("File dialog would open here to select custom IPSW");
        }
    }
}