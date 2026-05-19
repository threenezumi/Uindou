using System;
using Uindou.Core;
using Uindou.Models;

namespace Uindou.Services
{
    /// <summary>
    /// Service that handles window manipulation such as centering and resizing.
    /// </summary>
    public class WindowService : IWindowService
    {
        /// <summary>
        /// Core Function.
        /// Centers and resizes the active window based on the provided parameters.
        /// </summary>
        public void CenterAndResizeActiveWindow(
            int widthPercentage,
            int heightPercentage,
            Models.TargetMonitorMode targetMonitor,
            bool resize,
            bool applyToMaximized)
        {
            IntPtr hwnd = NativeMethods.GetForegroundWindow();
            if (hwnd == IntPtr.Zero)
            {
                return;
            }

            // Handle maximised windows
            if (NativeMethods.IsZoomed(hwnd))
            {
                if (!applyToMaximized)
                {
                    return;
                }

                NativeMethods.ShowWindow(hwnd, NativeMethods.SW_RESTORE);
            }

            // Ensure minimum window size (30%)
            widthPercentage = Math.Max(30, widthPercentage);
            heightPercentage = Math.Max(30, heightPercentage);

            int width = 0;
            int height = 0;
            uint flags = NativeMethods.SWP_NOZORDER | NativeMethods.SWP_SHOWWINDOW;

            IntPtr monitor;

            if (targetMonitor == TargetMonitorMode.CursorMonitor)
            {
                if (NativeMethods.GetCursorPos(out var point))
                {
                    monitor = NativeMethods.MonitorFromPoint(point, NativeMethods.MONITOR_DEFAULTTONEAREST);
                }
                else
                {
                    monitor = NativeMethods.MonitorFromWindow(hwnd, NativeMethods.MONITOR_DEFAULTTONEAREST);
                }
            }
            else
            {
                // WindowMonitor
                monitor = NativeMethods.MonitorFromWindow(hwnd, NativeMethods.MONITOR_DEFAULTTONEAREST);
            }

            var monitorInfo = new NativeMethods.MONITORINFO();
            monitorInfo.cbSize = System.Runtime.InteropServices.Marshal.SizeOf(monitorInfo);

            if (NativeMethods.GetMonitorInfo(monitor, ref monitorInfo))
            {
                int workAreaWidth = monitorInfo.rcWork.right - monitorInfo.rcWork.left;
                int workAreaHeight = monitorInfo.rcWork.bottom - monitorInfo.rcWork.top;

                if (resize)
                {
                    width = (int)(workAreaWidth * (widthPercentage / 100.0));
                    height = (int)(workAreaHeight * (heightPercentage / 100.0));
                }
                else
                {
                    if (NativeMethods.GetWindowRect(hwnd, out var rect))
                    {
                        width = rect.right - rect.left;
                        height = rect.bottom - rect.top;
                        flags |= NativeMethods.SWP_NOSIZE;
                    }
                }

                int x = monitorInfo.rcWork.left + (workAreaWidth - width) / 2;
                int y = monitorInfo.rcWork.top + (workAreaHeight - height) / 2;

                NativeMethods.SetWindowPos(
                    hwnd,
                    IntPtr.Zero,
                    x,
                    y,
                    width,
                    height,
                    flags);
            }
        }
    }
}
