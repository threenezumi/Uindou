using System.IO;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Threading.Tasks;
using Uindou.Models;

namespace Uindou.Services
{
    /// <summary>
    /// Service that handles application settings persistence.
    /// Loads from and saves to a JSON file in the user's local application data folder.
    /// Falls back to default values defined in <see cref="AppSettings"/> when the settings file is missing or corrupted.
    /// </summary>
    public class SettingsService : ISettingsService
    {
        private static readonly string FolderPath = Windows.Storage.ApplicationData.Current.LocalFolder.Path;
        private static readonly string SettingsFilePath = Path.Combine(FolderPath, "settings.json");

        private static readonly JsonSerializerOptions WriteOptions = new()
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        };

        private AppSettings _settings = new();

        /// <summary>
        /// Gets the current application settings.
        /// </summary>
        public AppSettings Settings => _settings;

        /// <summary>
        /// Gets the default application settings.
        /// </summary>
        public AppSettings Defaults { get; } = new();

        /// <summary>
        /// Loads settings from the local storage.
        /// </summary>
        public async Task LoadAsync()
        {
            _settings = await ReadUserSettingsAsync();
        }

        /// <summary>
        /// Saves the current settings to the local storage.
        /// </summary>
        public async Task SaveAsync()
        {
            try
            {
                var json = JsonSerializer.Serialize(_settings, WriteOptions);
                await File.WriteAllTextAsync(SettingsFilePath, json, Encoding.UTF8);
            }
            catch
            {
                // Save failure is non-fatal.
            }
        }

        private async Task<AppSettings> ReadUserSettingsAsync()
        {
            if (!File.Exists(SettingsFilePath))
            {
                // First launch: create file with defaults.
                _settings = new AppSettings();
                await SaveAsync();
                return _settings;
            }

            try
            {
                var json = await File.ReadAllTextAsync(SettingsFilePath, Encoding.UTF8);
                return JsonSerializer.Deserialize<AppSettings>(json) ?? new AppSettings();
            }
            catch (JsonException)
            {
                // Repair corrupted file with defaults.
                _settings = new AppSettings();
                await SaveAsync();
                return _settings;
            }
        }
    }
}
