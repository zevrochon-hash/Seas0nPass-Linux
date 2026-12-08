using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Seas0nPass.ViewModels
{
    public abstract partial class ViewModelBase : ObservableObject
    {
        [ObservableProperty]
        private string _statusMessage = string.Empty;

        [ObservableProperty]
        private bool _isBusy;

        [ObservableProperty]
        private double _progressValue;

        [ObservableProperty]
        private bool _isProgressVisible;

        protected void UpdateProgress(double value, string message = "")
        {
            ProgressValue = Math.Clamp(value, 0, 100);
            IsProgressVisible = value > 0 && value < 100;
            if (!string.IsNullOrEmpty(message))
                StatusMessage = message;
        }

        protected void ShowMessage(string message)
        {
            StatusMessage = message;
        }

        protected void ShowError(string message)
        {
            StatusMessage = $"Error: {message}";
        }
    }
}