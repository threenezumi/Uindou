using Microsoft.UI.Xaml;
using Uindou.Models;

namespace Uindou.Services
{
    /// <summary>
    /// Service that manages the application theme (Light, Dark, System).
    /// </summary>
    public class ThemeSelectorService : IThemeSelectorService
    {
        private readonly ISettingsService _settingsService;

        /// <summary>
        /// Initializes a new instance of the <see cref="ThemeSelectorService"/> class.
        /// </summary>
        public ThemeSelectorService(ISettingsService settingsService)
        {
            _settingsService = settingsService;
        }

        /// <summary>
        /// Sets the application theme.
        /// </summary>
        public void SetTheme(AppTheme theme)
        {
            ApplyThemeInternal(theme);
        }

        /// <summary>
        /// Applies the current theme from settings to the application.
        /// </summary>
        public void ApplyTheme()
        {
            ApplyThemeInternal(_settingsService.Settings.Theme);
        }

        private void ApplyThemeInternal(AppTheme appTheme)
        {
            var theme = appTheme switch
            {
                AppTheme.Light => ElementTheme.Light,
                AppTheme.Dark => ElementTheme.Dark,
                _ => ElementTheme.Default
            };

            if (App.MainWindow?.Content is FrameworkElement rootElement)
            {
                rootElement.RequestedTheme = theme;
            }
        }
    }
}
