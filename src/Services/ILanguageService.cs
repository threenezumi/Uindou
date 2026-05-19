using System.Collections.Generic;

namespace Uindou.Services
{
    /// <summary>
    /// Interface for the language service.
    /// </summary>
    public interface ILanguageService
    {
        /// <summary>
        /// Gets the current language.
        /// </summary>
        string CurrentLanguage { get; }
        /// <summary>
        /// Gets the supported languages.
        /// </summary>
        IEnumerable<string> SupportedLanguages { get; }
        /// <summary>
        /// Sets the application language.
        /// </summary>
        void SetLanguage(string languageTag);
        /// <summary>
        /// Gets a localized string by key.
        /// </summary>
        string GetString(string key);
    }
}
