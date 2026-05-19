using System;
using System.Linq;
using Windows.System;

namespace Uindou.Services
{
    /// <summary>
    /// Service that coordinates keyboard hooks and window actions.
    /// </summary>
    public class ActivationService : IActivationService
    {
        private readonly IKeyboardHookService _keyboardHookService;
        private readonly IWindowService _windowService;
        private readonly ISettingsService _settingsService;

        /// <summary>
        /// Initializes a new instance of the <see cref="ActivationService"/> class.
        /// </summary>
        public ActivationService(
            IKeyboardHookService keyboardHookService,
            IWindowService windowService,
            ISettingsService settingsService)
        {
            _keyboardHookService = keyboardHookService;
            _windowService = windowService;
            _settingsService = settingsService;
        }

        /// <summary>
        /// Starts the activation service by subscribing to keyboard events.
        /// </summary>
        public void Start()
        {
            _keyboardHookService.KeyPressed += OnKeyPressed;
            _keyboardHookService.Start();
        }

        /// <summary>
        /// Stops the activation service and unsubscribes from keyboard events.
        /// </summary>
        public void Stop()
        {
            _keyboardHookService.KeyPressed -= OnKeyPressed;
            _keyboardHookService.Stop();
        }

        private void OnKeyPressed(object? sender, KeyboardHookEventArgs e)
        {
            if (MatchesShortcut(e))
            {
                ExecuteAction();
            }
        }

        /// <summary>
        /// Check if the key combination matches the settings.
        /// </summary>
        private bool MatchesShortcut(KeyboardHookEventArgs e)
        {
            // Format: "Ctrl + Shift + Win + C"
            var parts = _settingsService.Settings.ShortcutKey.Split('+')
                .Select(p => p.Trim()).ToList();

            if (parts.Count == 0)
            {
                return false;
            }

            bool needsCtrl = parts.Any(p => p.Equals("Ctrl", StringComparison.OrdinalIgnoreCase));
            bool needsShift = parts.Any(p => p.Equals("Shift", StringComparison.OrdinalIgnoreCase));
            bool needsAlt = parts.Any(p => p.Equals("Alt", StringComparison.OrdinalIgnoreCase));
            bool needsWin = parts.Any(p => p.Equals("Win", StringComparison.OrdinalIgnoreCase));

            // Check if the modifier key states match.
            if (e.CtrlPressed != needsCtrl)
            {
                return false;
            }

            if (e.ShiftPressed != needsShift)
            {
                return false;
            }

            if (e.AltPressed != needsAlt)
            {
                return false;
            }

            if (e.WinPressed != needsWin)
            {
                return false;
            }

            // Check if the main key (last element) matches.
            string mainKeyStr = parts.Last();
            if (Enum.TryParse<VirtualKey>(mainKeyStr, true, out var vk))
            {
                if ((uint)vk == e.VkCode)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Load settings and execute the action.
        /// </summary>
        private void ExecuteAction()
        {
            _windowService.CenterAndResizeActiveWindow(
                _settingsService.Settings.WindowWidthPercentage,
                _settingsService.Settings.WindowHeightPercentage,
                _settingsService.Settings.TargetMonitor,
                _settingsService.Settings.Resizing,
                _settingsService.Settings.ApplyToMaximized
                );
        }
    }
}
