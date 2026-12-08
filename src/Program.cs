using System;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Seas0nPass.ViewModels;
using Seas0nPass.Views;

namespace Seas0nPass
{
    public class Program
    {
        public static IServiceProvider ServiceProvider { get; private set; }

        [STAThread]
        public static void Main(string[] args)
        {
            var services = new ServiceCollection();
            ConfigureServices(services);
            ServiceProvider = services.BuildServiceProvider();

            BuildAvaloniaApp()
                .StartWithClassicDesktopLifetime(args);
        }

        private static void ConfigureServices(IServiceCollection services)
        {
            services.AddLogging(builder =>
            {
                builder.AddConsole();
                builder.SetMinimumLevel(Microsoft.Extensions.Logging.LogLevel.Debug);
            });

            services.AddSingleton<MainViewModel>();
            services.AddSingleton<StartViewModel>();
            services.AddSingleton<DownloadViewModel>();
            services.AddSingleton<PatchViewModel>();
            services.AddSingleton<DFUViewModel>();
            services.AddSingleton<TetherViewModel>();
            services.AddSingleton<FirmwareService>();
            services.AddSingleton<PatchService>();
            services.AddSingleton<DFUService>();
            services.AddSingleton<TetherService>();
            services.AddSingleton<ITunesService>();
        }

        public static AppBuilder BuildAvaloniaApp()
            => AppBuilder.Configure<App>()
                .UsePlatformDetect()
                .WithInterFont()
                .LogToTrace()
                .UseReactiveUI();
    }
}