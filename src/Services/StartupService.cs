using System;
using System.Threading.Tasks;
using Windows.ApplicationModel;

namespace Uindou.Services
{
    /// <summary>
    /// Service that manages application startup behavior.
    /// </summary>
    public class StartupService : IStartupService
    {
        private const string TaskId = "UindouStartupId";

        /// <summary>
        /// Checks if the application is set to run at startup.
        /// </summary>
        public async Task<bool> IsStartupEnabled()
        {
            try
            {
                var startupTask = await StartupTask.GetAsync(TaskId);
                return startupTask.State == StartupTaskState.Enabled;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// Sets the application startup behavior.
        /// </summary>
        public async Task SetStartup(bool enable)
        {
            try
            {
                var startupTask = await StartupTask.GetAsync(TaskId);

                if (enable)
                {
                    if (startupTask.State == StartupTaskState.Disabled)
                    {
                        var state = await startupTask.RequestEnableAsync();
                    }
                    else if (startupTask.State == StartupTaskState.DisabledByUser)
                    {
                        return;
                    }
                }
                else
                {
                    startupTask.Disable();
                }
            }
            catch (Exception)
            {
            }
        }
    }
}
