using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;
using Seas0nPass.Models;
using Seas0nPass.Services;

namespace Seas0nPass.ViewModels
{
    public partial class TetherViewModel : ViewModelBase
    {
        private readonly ILogger<TetherViewModel> _logger;
        private readonly TetherService _tetherService;

        public event EventHandler? NavigateToStart;

        [ObservableProperty]
        private bool _isTethering;

        [ObservableProperty]
        private bool _tetherComplete;

        [ObservableProperty]
        private string _tetherStatus = "Ready to perform tethered boot";

        public TetherViewModel(
            ILogger<TetherViewModel> logger,
            TetherService tetherService)
        {
            _logger = logger;
            _tetherService = tetherService;
        }

        [RelayCommand]
        private async Task StartTetherAsync()
        {
            try
            {
                IsTethering = true;
                ShowMessage("Starting tethered boot...");
                TetherStatus = "Starting tethered boot...";

                var success = await _tetherService.TetherBootAsync(
                    progress =>
                    {
                        ProgressValue = progress.Percentage;
                        TetherStatus = progress.Message;
                        ShowMessage($"Tethering... {progress.Percentage:F1}% - {progress.Message}");
                    });

                if (success)
                {
                    TetherComplete = true;
                    IsTethering = false;
                    TetherStatus = "Tethered boot complete!";
                    ShowMessage("Tethered boot complete! Safe to disconnect.");
                }
                else
                {
                    ShowError("Tethered boot failed");
                    IsTethering = false;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Tether failed");
                ShowError($"Tether failed: {ex.Message}");
                IsTethering = false;
            }
        }

        [RelayCommand]
        private void GoToStart()
        {
            NavigateToStart?.Invoke(this, EventArgs.Empty);
        }
    }
}