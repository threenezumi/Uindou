using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Messaging;
using Uindou.Models;
using Uindou.Models.Messages;
using Uindou.Services;
using Windows.ApplicationModel;

namespace Uindou.ViewModels
{
    public partial class SettingsViewModel : ObservableObject
    {
        private readonly ISettingsService _settingsService;
        private readonly IStartupService _startupService;
        private readonly IThemeSelectorService _themeSelectorService;
        private readonly ILanguageService _languageService;

        public SettingsViewModel(
            ISettingsService settingsService,
            IStartupService startupService,
            IThemeSelectorService themeSelectorService,
            ILanguageService languageService)
        {
            _settingsService = settingsService;
            _startupService = startupService;
            _themeSelectorService = themeSelectorService;
            _languageService = languageService;
        }

        public string Version
        {
            get
            {
                if (IsPackaged())
                {
                    var version = Package.Current.Id.Version;
                    return $"{version.Major}.{version.Minor}.{version.Build}.{version.Revision}";
                }
                return string.Empty;
            }
        }

        private static bool IsPackaged()
        {
            try
            {
                return Package.Current is not null;
            }
            catch
            {
                return false;
            }
        }

        public async Task InitializeAsync()
        {
            await _settingsService.LoadAsync();

            // Notify UI of all changes
            OnPropertyChanged(string.Empty);

            // Apply theme
            _themeSelectorService.ApplyTheme();

            // Sync startup state
            // This is needed because the startup state is not saved when the app is launched
            // Room for improvement.
            _settingsService.Settings.RunAtStartup = await _startupService.IsStartupEnabled();
            OnPropertyChanged(nameof(RunAtStartup));
        }

        public bool Resizing
        {
            get => _settingsService.Settings.Resizing;
            set
            {
                if (_settingsService.Settings.Resizing != value)
                {
                    _settingsService.Settings.Resizing = value;
                    OnPropertyChanged();
                    _ = SaveSettingsAsync();
                }
            }
        }

        public int WindowWidthPercentage
        {
            get => _settingsService.Settings.WindowWidthPercentage;
            set
            {
                var val = Math.Clamp(value, 30, 100);
                if (_settingsService.Settings.WindowWidthPercentage != val)
                {
                    _settingsService.Settings.WindowWidthPercentage = val;
                    OnPropertyChanged();
                    _ = SaveSettingsAsync();
                }
            }
        }

        public int WindowHeightPercentage
        {
            get => _settingsService.Settings.WindowHeightPercentage;
            set
            {
                var val = Math.Clamp(value, 30, 100);
                if (_settingsService.Settings.WindowHeightPercentage != val)
                {
                    _settingsService.Settings.WindowHeightPercentage = val;
                    OnPropertyChanged();
                    _ = SaveSettingsAsync();
                }
            }
        }

        public string ShortcutKey
        {
            get => _settingsService.Settings.ShortcutKey;
            set
            {
                if (_settingsService.Settings.ShortcutKey != value)
                {
                    _settingsService.Settings.ShortcutKey = value;
                    OnPropertyChanged();
                    _ = SaveSettingsAsync();
                }
            }
        }

        // ---------------------------------------
        // Enum properties
        // ---------------------------------------
        public TargetMonitorMode TargetMonitor
        {
            get => _settingsService.Settings.TargetMonitor;
            set
            {
                if (_settingsService.Settings.TargetMonitor != value)
                {
                    _settingsService.Settings.TargetMonitor = value;
                    OnPropertyChanged();
                    _ = SaveSettingsAsync();
                }
            }
        }

        public AppTheme Theme
        {
            get => _settingsService.Settings.Theme;
            set
            {
                if (_settingsService.Settings.Theme != value)
                {
                    _settingsService.Settings.Theme = value;
                    _themeSelectorService.SetTheme(value);
                    OnPropertyChanged();
                    _ = SaveSettingsAsync();
                }
            }
        }

        public TrayIconVisibility TrayIconMode
        {
            get => _settingsService.Settings.TrayIconMode;
            set
            {
                if (_settingsService.Settings.TrayIconMode != value)
                {
                    _settingsService.Settings.TrayIconMode = value;
                    OnPropertyChanged();
                    _ = SaveSettingsAsync();
                    // Notify tray icon to change mode
                    WeakReferenceMessenger.Default.Send(new TrayIconModeChangedMessage(value));
                }
            }
        }

        // ---------------------------------------
        // Other properties
        // ---------------------------------------
        public bool ApplyToMaximized
        {
            get => _settingsService.Settings.ApplyToMaximized;
            set
            {
                if (_settingsService.Settings.ApplyToMaximized != value)
                {
                    _settingsService.Settings.ApplyToMaximized = value;
                    OnPropertyChanged();
                    _ = SaveSettingsAsync();
                }
            }
        }

        public bool RunAtStartup
        {
            get => _settingsService.Settings.RunAtStartup;
            set
            {
                if (_settingsService.Settings.RunAtStartup != value)
                {
                    _settingsService.Settings.RunAtStartup = value;
                    _ = _startupService.SetStartup(value);
                    OnPropertyChanged();
                    _ = SaveSettingsAsync();
                }
            }
        }

        public string Language
        {
            get => _settingsService.Settings.Language;
            set
            {
                if (_settingsService.Settings.Language != value)
                {
                    _ = ApplyLanguageAsync(value);
                }
            }
        }

        public async Task ApplyLanguageAsync(string newLanguage)
        {
            if (_settingsService.Settings.Language == newLanguage)
            {
                return;
            }

            _settingsService.Settings.Language = newLanguage;
            _languageService.SetLanguage(newLanguage);
            OnPropertyChanged(nameof(Language));
            await SaveSettingsAsync();
        }

        private async Task SaveSettingsAsync() => await _settingsService.SaveAsync();
    }
}
