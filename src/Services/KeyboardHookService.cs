using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;
using Uindou.Core;

namespace Uindou.Services
{
    /// <summary>
    /// Service that handles global keyboard hooks.
    /// </summary>
    public class KeyboardHookService : IKeyboardHookService, IDisposable
    {
        /// <summary>
        /// Occurs when a key is pressed.
        /// </summary>
        public event EventHandler<KeyboardHookEventArgs>? KeyPressed;
        /// <summary>
        /// Occurs when a key is released.
        /// </summary>
        public event EventHandler<KeyboardHookEventArgs>? KeyReleased;

        private IntPtr _hookId = IntPtr.Zero;
        private Thread? _hookThread;
        private NativeMethods.LowLevelKeyboardProc _proc;

        /// <summary>
        /// Initializes a new instance of the <see cref="KeyboardHookService"/> class.
        /// </summary>
        public KeyboardHookService()
        {
            _proc = HookCallback;
        }

        /// <summary>
        /// Starts the keyboard hook on a background thread.
        /// </summary>
        public void Start()
        {
            if (_hookThread != null && _hookThread.IsAlive)
            {
                return;
            }

            var tcs = new ManualResetEventSlim(false);

            _hookThread = new Thread(() =>
            {
                using (var curProcess = Process.GetCurrentProcess())
                using (var curModule = curProcess.MainModule)
                {
                    if (curModule?.ModuleName != null)
                    {
                        IntPtr moduleHandle = NativeMethods.GetModuleHandle(curModule.ModuleName);
                        _hookId = NativeMethods.SetWindowsHookEx(NativeMethods.WH_KEYBOARD_LL, _proc, moduleHandle, 0);
                    }
                }

                tcs.Set();

                int bRet;
                NativeMethods.MSG msg;
                while ((bRet = NativeMethods.GetMessage(out msg, IntPtr.Zero, 0, 0)) != 0)
                {
                    if (bRet == -1)
                    {
                        break;
                    }

                    NativeMethods.TranslateMessage(ref msg);
                    NativeMethods.DispatchMessage(ref msg);
                }
            })
            {
                IsBackground = true,
                Name = "UindouKeyboardHookThread"
            };

            _hookThread.SetApartmentState(ApartmentState.STA);
            _hookThread.Start();

            // Wait until the hook is set.
            tcs.Wait();
        }

        /// <summary>
        /// Stops the keyboard hook.
        /// </summary>
        public void Stop()
        {
            if (_hookId != IntPtr.Zero)
            {
                NativeMethods.UnhookWindowsHookEx(_hookId);
                _hookId = IntPtr.Zero;
            }
        }

        private IntPtr HookCallback(int nCode, IntPtr wParam, IntPtr lParam)
        {
            if (nCode >= 0)
            {
                int message = wParam.ToInt32();

                if (message == NativeMethods.WM_KEYDOWN || message == NativeMethods.WM_SYSKEYDOWN ||
                    message == NativeMethods.WM_KEYUP || message == NativeMethods.WM_SYSKEYUP)
                {
                    var hookStruct = Marshal.PtrToStructure<NativeMethods.KBDLLHOOKSTRUCT>(lParam);
                    bool alt = (NativeMethods.GetAsyncKeyState(0x12) & 0x8000) != 0; // VK_MENU
                    bool ctrl = (NativeMethods.GetAsyncKeyState(0x11) & 0x8000) != 0; // VK_CONTROL
                    bool shift = (NativeMethods.GetAsyncKeyState(0x10) & 0x8000) != 0; // VK_SHIFT
                    bool win = (NativeMethods.GetAsyncKeyState(0x5B) & 0x8000) != 0 || (NativeMethods.GetAsyncKeyState(0x5C) & 0x8000) != 0; // VK_LWIN/VK_RWIN

                    var args = new KeyboardHookEventArgs(hookStruct.vkCode, alt, ctrl, shift, win);

                    if (message == NativeMethods.WM_KEYDOWN || message == NativeMethods.WM_SYSKEYDOWN)
                    {
                        KeyPressed?.Invoke(this, args);
                    }
                    else if (message == NativeMethods.WM_KEYUP || message == NativeMethods.WM_SYSKEYUP)
                    {
                        KeyReleased?.Invoke(this, args);
                    }
                }
            }
            return NativeMethods.CallNextHookEx(_hookId, nCode, wParam, lParam);
        }

        /// <summary>
        /// Disposes of the hook resources.
        /// </summary>
        public void Dispose()
        {
            Stop();
        }
    }
}
