using System;
using System.Threading;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using Microsoft.Windows.AppLifecycle;

namespace Uindou
{
    /// <summary>
    /// This file is explicitly defined as the entry point.
    /// It ensures that if the application is already running, the window is brought to the foreground.
    /// This also handles cases where the tray icon is hidden by user settings.
    /// </summary>
    public class Program
    {
        // Use as unique key for single instance
        public static string UniqueKey => "Uindou.SingleInstance.Key";

        [STAThread]
        static int Main()
        {
            WinRT.ComWrappersSupport.InitializeComWrappers();
            bool isRedirect = DecideRedirection();

            if (!isRedirect)
            {
                Application.Start((p) =>
                {
                    var context = new DispatcherQueueSynchronizationContext(
                        DispatcherQueue.GetForCurrentThread());
                    SynchronizationContext.SetSynchronizationContext(context);
                    _ = new App();
                });
            }

            return 0;
        }

        private static bool DecideRedirection()
        {
            AppActivationArguments args = AppInstance.GetCurrent().GetActivatedEventArgs();
            AppInstance keyInstance = AppInstance.FindOrRegisterForKey(UniqueKey);

            if (!keyInstance.IsCurrent)
            {
                keyInstance.RedirectActivationToAsync(args).AsTask().Wait();
                return true;
            }

            return false;
        }
    }
}
