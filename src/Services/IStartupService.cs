using System.Threading.Tasks;

namespace Uindou.Services
{
    /// <summary>
    /// Interface for the startup service.
    /// </summary>
    public interface IStartupService
    {
        /// <summary>
        /// Checks if the application is set to run at startup.
        /// </summary>
        Task<bool> IsStartupEnabled();
        /// <summary>
        /// Sets the application startup behavior.
        /// </summary>
        Task SetStartup(bool enable);
    }
}
