using System.Threading.Tasks;
using Uindou.Models;

namespace Uindou.Services
{
    /// <summary>
    /// Interface for the settings service.
    /// </summary>
    public interface ISettingsService
    {
        /// <summary>
        /// Gets the current settings.
        /// </summary>
        AppSettings Settings { get; }
        /// <summary>
        /// Gets the default settings.
        /// </summary>
        AppSettings Defaults { get; }
        /// <summary>
        /// Loads settings.
        /// </summary>
        Task LoadAsync();
        /// <summary>
        /// Saves settings.
        /// </summary>
        Task SaveAsync();
    }
}
