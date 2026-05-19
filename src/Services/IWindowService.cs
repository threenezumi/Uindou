namespace Uindou.Services
{
    public interface IWindowService
    {
        /// <summary>
        /// Centers the active window on the target monitor and optionally resizes it.
        /// </summary>
        void CenterAndResizeActiveWindow(
            int widthPercentage,
            int heightPercentage,
            Models.TargetMonitorMode targetMonitor,
            bool resize,
            bool applyToMaximized
        );
    }
}
