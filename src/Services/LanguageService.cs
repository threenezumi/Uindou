using System.Collections.Generic;
using Microsoft.Windows.ApplicationModel.Resources;
using Windows.Globalization;

namespace Uindou.Services
{
    /// <summary>
    /// Service that manages application languages and localized strings.
    /// </summary>
    public class LanguageService : ILanguageService
    {
        private readonly ResourceLoader _resourceLoader;
        private string _currentLanguage = "System";

        /// <summary>
        /// Gets the current language tag.
        /// </summary>
        public string CurrentLanguage => _currentLanguage;

        /// <summary>
        /// Gets the list of supported languages.
        /// </summary>
        public IEnumerable<string> SupportedLanguages => new[] { "System", "ja-JP", "en-US" };

        /// <summary>
        /// Initializes a new instance of the <see cref="LanguageService"/> class.
        /// </summary>
        public LanguageService()
        {
            _resourceLoader = new ResourceLoader();
        }

        /// <summary>
        /// Sets the application language.
        /// </summary>
        public void SetLanguage(string languageTag)
        {
            _currentLanguage = languageTag;

            if (languageTag == "System")
            {
                ApplicationLanguages.PrimaryLanguageOverride = string.Empty;
            }
            else
            {
                ApplicationLanguages.PrimaryLanguageOverride = languageTag;
            }
        }

        /// <summary>
        /// Gets a localized string by key.
        /// </summary>
        public string GetString(string key)
        {
            try
            {
                var value = _resourceLoader.GetString(key);
                return string.IsNullOrEmpty(value) ? $"!{key}!" : value;
            }
            catch
            {
                return $"!{key}!";
            }
        }
    }
}
