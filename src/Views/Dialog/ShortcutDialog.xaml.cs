using System.Text;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Uindou.Core;
using Windows.System;

namespace Uindou.Views.Dialog
{
    public sealed partial class ShortcutDialog : ContentDialog
    {
        public string ShortcutResult { get; private set; }

        public ShortcutDialog(string initialShortcut = "")
        {
            this.InitializeComponent();
            ShortcutResult = string.IsNullOrEmpty(initialShortcut) ? "" : initialShortcut;
            this.Style = Application.Current.Resources["DefaultContentDialogStyle"] as Style;

            this.Loaded += (s, e) => UpdateKeysUI();
            this.PreviewKeyDown += ShortcutDialog_PreviewKeyDown;
        }

        private void UpdateKeysUI()
        {
            if (KeyView != null)
            {
                KeyView.Shortcut = ShortcutResult;
            }
        }

        private void ResetButton_Click(object sender, RoutedEventArgs e)
        {
            // Get default shortcut key from the settings service
            var settingsService = App.Current.Services.GetRequiredService<Uindou.Services.ISettingsService>();
            ShortcutResult = settingsService.Defaults.ShortcutKey;
            UpdateKeysUI();
        }

        private void ShortcutDialog_PreviewKeyDown(object sender, Microsoft.UI.Xaml.Input.KeyRoutedEventArgs e)
        {
            var key = e.Key;

            // Let bare Esc (no modifiers) pass through to close the dialog naturally
            if (key == VirtualKey.Escape && !IsAnyModifierDown())
            {
                return;
            }

            e.Handled = true;

            // Ignore modifier-only keys — do not register them as a shortcut
            if (IsModifierKey(key))
            {
                return;
            }

            bool ctrl = (NativeMethods.GetAsyncKeyState((int)VirtualKey.Control) & 0x8000) != 0;
            bool alt = (NativeMethods.GetAsyncKeyState((int)VirtualKey.Menu) & 0x8000) != 0;
            bool shift = (NativeMethods.GetAsyncKeyState((int)VirtualKey.Shift) & 0x8000) != 0;
            bool win = (NativeMethods.GetAsyncKeyState((int)VirtualKey.LeftWindows) & 0x8000) != 0 || (NativeMethods.GetAsyncKeyState((int)VirtualKey.RightWindows) & 0x8000) != 0;

            var sb = new StringBuilder();
            if (win)
            {
                sb.Append("Win + ");
            }

            if (ctrl)
            {
                sb.Append("Ctrl + ");
            }

            if (shift)
            {
                sb.Append("Shift + ");
            }

            if (alt)
            {
                sb.Append("Alt + ");
            }

            sb.Append(key.ToString());

            ShortcutResult = sb.ToString();
            UpdateKeysUI();
        }

        private bool IsAnyModifierDown()
        {
            return (NativeMethods.GetAsyncKeyState((int)VirtualKey.Control) & 0x8000) != 0 ||
                   (NativeMethods.GetAsyncKeyState((int)VirtualKey.Menu) & 0x8000) != 0 ||
                   (NativeMethods.GetAsyncKeyState((int)VirtualKey.Shift) & 0x8000) != 0 ||
                   (NativeMethods.GetAsyncKeyState((int)VirtualKey.LeftWindows) & 0x8000) != 0 ||
                   (NativeMethods.GetAsyncKeyState((int)VirtualKey.RightWindows) & 0x8000) != 0;
        }

        private bool IsModifierKey(VirtualKey key)
        {
            return key == VirtualKey.Control || key == VirtualKey.Menu || key == VirtualKey.Shift ||
                   key == VirtualKey.LeftWindows || key == VirtualKey.RightWindows;
        }
    }
}
