using System;
using H.NotifyIcon;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Input;
using Microsoft.Windows.AppLifecycle;
using Microsoft.Windows.AppNotifications;
using Microsoft.Windows.AppNotifications.Builder;
using WinUIEx;

namespace Uindou
{
    /// <summary>
    /// Provides application-specific behavior to supplement the default Application class.
    /// </summary>
    public partial class App : Application
    {
        /// <summary>
        /// Gets the current <see cref="App"/> instance in use.
        /// </summary>
        public new static App Current => (App)Application.Current;

        /// <summary>
        /// Gets the <see cref="IServiceProvider"/> instance to resolve application services.
        /// </summary>
        public IServiceProvider Services { get; }

        /// <summary>
        /// Gets a service of type <typeparamref name="T"/> from the dependency injection container.
        /// </summary>
        public static T GetService<T>() where T : class
        {
            if (Current.Services.GetService(typeof(T)) is not T service)
            {
                throw new ArgumentException($"{typeof(T)} needs to be registered in ConfigureServices within App.xaml.cs.");
            }

            return service;
        }

        public TaskbarIcon? TrayIcon { get; private set; }
        public static MainWindow? MainWindow { get; private set; }
        public bool HandleClosedEvents { get; set; } = true;
        private readonly DispatcherQueue? _dispatcher;

        public App()
        {
            Services = ConfigureServices();
            InitializeComponent();
            _dispatcher = DispatcherQueue.GetForCurrentThread();
            this.UnhandledException += App_UnhandledException;
        }

        private void App_UnhandledException(object sender, Microsoft.UI.Xaml.UnhandledExceptionEventArgs e)
        {
            var appNotification = new AppNotificationBuilder()
                .AddArgument("action", "ErrorNotification")
                .AddText("An unhandled exception occurred")
                .AddText("Uindou has encountered an error. Please restart the application.")
                .BuildNotification();
            AppNotificationManager.Default.Show(appNotification);

            // Stop application
            e.Handled = true;
            Exit();
        }

        private static ServiceProvider ConfigureServices()
        {
            var services = new ServiceCollection();

            // Services
            services.AddSingleton<Uindou.Services.ISettingsService, Uindou.Services.SettingsService>();
            services.AddSingleton<Uindou.Services.IWindowService, Uindou.Services.WindowService>();
            services.AddSingleton<Uindou.Services.IKeyboardHookService, Uindou.Services.KeyboardHookService>();
            services.AddSingleton<Uindou.Services.IStartupService, Uindou.Services.StartupService>();
            services.AddSingleton<Uindou.Services.IThemeSelectorService, Uindou.Services.ThemeSelectorService>();
            services.AddSingleton<Uindou.Services.IActivationService, Uindou.Services.ActivationService>();
            services.AddSingleton<Uindou.Services.ILanguageService, Uindou.Services.LanguageService>();
            services.AddSingleton<Uindou.Services.ITrayService, Uindou.Services.TrayService>();

            // ViewModels
            services.AddTransient<Uindou.ViewModels.SettingsViewModel>();

            return services.BuildServiceProvider();
        }

        protected override async void OnLaunched(Microsoft.UI.Xaml.LaunchActivatedEventArgs args)
        {
            try
            {
                // Load Settings
                var settingsService = GetService<Uindou.Services.ISettingsService>();
                await settingsService.LoadAsync();

                // Set language
                var languageService = GetService<Uindou.Services.ILanguageService>();
                languageService.SetLanguage(settingsService.Settings.Language);

                // Start Services
                var activationService = GetService<Uindou.Services.IActivationService>();
                activationService.Start();

                InitializeTrayIcon();

                // Register event for multiple instances
                AppInstance.GetCurrent().Activated += App_Activated;
            }
            catch (Exception)
            {
                // TODO: Add logging
            }
        }

        private void App_Activated(object? sender, AppActivationArguments e)
        {
            // Show main window
            _dispatcher?.TryEnqueue(() =>
            {
                ShowMainWindow();
            });
        }

        private void ShowMainWindow()
        {
            if (MainWindow is null)
            {
                MainWindow = new MainWindow();

                MainWindow.Closed += (s, e) =>
                {
                    if (HandleClosedEvents)
                    {
                        e.Handled = true;
                        MainWindow.Hide();
                    }
                };
            }

            MainWindow.Restore();
            MainWindow.Activate();
        }

        private void InitializeTrayIcon()
        {
            var showWindowCommand = (XamlUICommand)Resources["ShowWindowCommand"];
            showWindowCommand.ExecuteRequested += ShowWindowCommand_ExecuteRequested;

            var exitApplicationCommand = (XamlUICommand)Resources["ExitApplicationCommand"];
            exitApplicationCommand.ExecuteRequested += ExitApplicationCommand_ExecuteRequested;

            var trayIcon = (TaskbarIcon)Resources["TrayIcon"];
            TrayIcon = trayIcon;

            var trayService = GetService<Uindou.Services.ITrayService>();
            trayService.Initialize(trayIcon);
            trayService.Update();
        }


        private void ShowWindowCommand_ExecuteRequested(XamlUICommand sender, ExecuteRequestedEventArgs args)
        {
            if (MainWindow?.Visible == true)
            {
                MainWindow.BringToFront();
            }
            else
            {
                ShowMainWindow();
            }
        }

        private void ExitApplicationCommand_ExecuteRequested(XamlUICommand sender, ExecuteRequestedEventArgs args)
        {
            HandleClosedEvents = false;
            TrayIcon?.Dispose();
            MainWindow?.Close();
            Environment.Exit(0);
        }
    }
}
