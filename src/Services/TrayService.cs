using CommunityToolkit.Mvvm.Messaging;
using H.NotifyIcon;
using Microsoft.UI.Xaml;
using Uindou.Models;
using Uindou.Models.Messages;
using Windows.UI.ViewManagement;

namespace Uindou.Services
{
    /// <summary>
    /// Service for managing the tray icon.
    /// </summary>
    public class TrayService : ITrayService, IRecipient<TrayIconModeChangedMessage>
    {
        private TaskbarIcon? _trayIcon;
        private readonly ISettingsService _settingsService;
        private readonly IconProvider _iconProvider;

        public TrayService(ISettingsService settingsService)
        {
            _settingsService = settingsService;
            _iconProvider = new IconProvider();

            // Register to receive tray icon mode changed messages
            WeakReferenceMessenger.Default.Register(this);
        }

        /// <summary>
        /// Initializes the service with the tray icon instance from XAML resources.
        /// </summary>
        public void Initialize(TaskbarIcon trayIcon)
        {
            _trayIcon = trayIcon;

            // Monitor system theme changes
            _trayIcon?.ActualThemeChanged += (s, e) => Update();
        }

        /// <summary>
        /// Updates the tray icon to reflect setting changes and system theme changes.
        /// </summary>
        public void Update()
        {
            if (_trayIcon is null)
            {
                return;
            }
            var trayIconMode = _settingsService.Settings.TrayIconMode;

            if (trayIconMode == TrayIconVisibility.Hidden)
            {
                _trayIcon.Visibility = Visibility.Collapsed;
            }
            else
            {
                _trayIcon.Visibility = Visibility.Visible;
                var isDarkTheme = IsDarkTheme();
                _trayIcon.Icon = _iconProvider.GetIcon(trayIconMode, isDarkTheme);
                _trayIcon.ForceCreate();
            }
        }

        /// <summary>
        /// Receives the <see cref="TrayIconModeChangedMessage"/> and updates the tray icon.
        /// </summary>
        public void Receive(TrayIconModeChangedMessage message)
        {
            Update();
        }

        /// <summary>
        /// Determines whether the current theme is dark or light.
        /// </summary>
        private static bool IsDarkTheme()
        {
            var color = new UISettings().GetColorValue(UIColorType.Background);
            return color == Microsoft.UI.Colors.Black;
        }
    }
}
