using System;

namespace Uindou.Services
{
    /// <summary>
    /// Arguments for the keyboard hook event.
    /// </summary>
    public class KeyboardHookEventArgs : EventArgs
    {
        /// <summary>
        /// Gets the virtual key code.
        /// </summary>
        public uint VkCode { get; }
        /// <summary>
        /// Gets a value indicating whether the Alt key is pressed.
        /// </summary>
        public bool AltPressed { get; }
        /// <summary>
        /// Gets a value indicating whether the Ctrl key is pressed.
        /// </summary>
        public bool CtrlPressed { get; }
        /// <summary>
        /// Gets a value indicating whether the Shift key is pressed.
        /// </summary>
        public bool ShiftPressed { get; }
        /// <summary>
        /// Gets a value indicating whether the Win key is pressed.
        /// </summary>
        public bool WinPressed { get; }

        /// <summary>
        /// Initializes a new instance of the <see cref="KeyboardHookEventArgs"/> class.
        /// </summary>
        public KeyboardHookEventArgs(uint vkCode, bool alt, bool ctrl, bool shift, bool win)
        {
            VkCode = vkCode;
            AltPressed = alt;
            CtrlPressed = ctrl;
            ShiftPressed = shift;
            WinPressed = win;
        }
    }

    /// <summary>
    /// Interface for a global keyboard hook service.
    /// </summary>
    public interface IKeyboardHookService
    {
        /// <summary>
        /// Occurs when a key is pressed.
        /// </summary>
        event EventHandler<KeyboardHookEventArgs> KeyPressed;
        /// <summary>
        /// Occurs when a key is released.
        /// </summary>
        event EventHandler<KeyboardHookEventArgs> KeyReleased;
        /// <summary>
        /// Starts the keyboard hook.
        /// </summary>
        void Start();
        /// <summary>
        /// Stops the keyboard hook.
        /// </summary>
        void Stop();
    }
}
