using H.NotifyIcon;

namespace Uindou.Services
{
    /// <summary>
    /// Interface for managing the tray icon.
    /// </summary>
    public interface ITrayService
    {
        /// <summary>
        /// Initializes the service with the tray icon instance from XAML resources.
        /// </summary>
        void Initialize(TaskbarIcon trayIcon);

        /// <summary>
        /// Updates the tray icon to reflect setting changes and system theme changes.
        /// </summary>
        void Update();
    }
}
