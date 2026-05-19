using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.Windows.ApplicationModel.Resources;
using Uindou.Core;

namespace Uindou.Controls
{
    public sealed partial class ShortcutKeyView : UserControl
    {
        public static readonly DependencyProperty ShortcutProperty =
            DependencyProperty.Register(nameof(Shortcut), typeof(string), typeof(ShortcutKeyView), new PropertyMetadata(string.Empty, OnShortcutChanged));

        public string Shortcut
        {
            get => (string)GetValue(ShortcutProperty);
            set => SetValue(ShortcutProperty, value);
        }

        private readonly ResourceLoader _resourceLoader = new();

        public ShortcutKeyView()
        {
            this.InitializeComponent();
            this.Loaded += (s, e) => UpdateKeysUI();
        }

        private static void OnShortcutChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var view = (ShortcutKeyView)d;
            view.UpdateKeysUI();
        }

        /// <summary>
        /// Generate the key UI from the shortcut string.
        /// </summary>
        private void UpdateKeysUI()
        {
            if (KeysPanel is null)
            {
                return;
            }

            KeysPanel.Children.Clear();

            var shortcutStr = Shortcut;

            if (string.IsNullOrEmpty(shortcutStr))
            {
                KeysPanel.Children.Add(new TextBlock
                {
                    Text = "None",
                    Style = (Style)Resources["NoneTextStyle"]
                });
                return;
            }

            var parts = ParseShortcut(shortcutStr);

            for (int i = 0; i < parts.Length; i++)
            {
                var part = parts[i];
                var friendlyName = GetFriendlyKeyName(part);

                var keyBorder = new Border
                {
                    Style = (Style)Resources["KeyBorderStyle"]
                };

                keyBorder.Child = new TextBlock
                {
                    Text = friendlyName,
                    Style = (Style)Resources["KeyTextStyle"]
                };

                KeysPanel.Children.Add(keyBorder);

                if (i < parts.Length - 1)
                {
                    KeysPanel.Children.Add(new TextBlock
                    {
                        Text = "+",
                        VerticalAlignment = VerticalAlignment.Center,
                        Margin = new Thickness(4, 0, 4, 0),
                        Opacity = 0.6
                    });
                }
            }
        }

        /// <summary>
        /// Convert the shortcut key name to a friendly name.
        /// </summary>
        private string GetFriendlyKeyName(string part)
        {
            var namedKey = part switch
            {
                "Win" => "Win",
                "Ctrl" => "Ctrl",
                "Shift" => "Shift",
                "Alt" => "Alt",
                "Copilot" => "Copilot",
                "Office" => "Office",
                "CapitalLock" => "Caps",
                "Back" => "Backspace",
                "Delete" => "Del",
                "Space" => "Space",
                "Tab" => "Tab",
                "Enter" => "Enter",
                "Escape" => "Esc",
                "Add" => "+",
                "Subtract" => "-",
                "Multiply" => "*",
                "Divide" => "/",
                "Decimal" => ".",
                _ => null
            };

            if (namedKey != null)
            {
                return namedKey;
            }

            // Convert "Number0" to "0", "Number1" to "1", and so on.
            if (part.StartsWith("Number") && part.Length == 7 && char.IsDigit(part[6]))
            {
                return part.Substring(6);
            }

            // If the shortcut key name is a number string (OEM key, etc., VK code without enum name), 
            // convert it to a character using MapVirtualKey.
            if (uint.TryParse(part, out var vkCode))
            {
                // MAPVK_VK_TO_CHAR = 2: Convert VK code to character
                var charCode = NativeMethods.MapVirtualKey(vkCode, 2);
                if (charCode != 0)
                {
                    var ch = (char)charCode;
                    return ch.ToString().ToUpper();
                }

                // If it cannot be converted, display it in the "VK_XXX" format.
                return $"VK_{vkCode}";
            }

            return part;
        }

        /// <summary>
        /// Parse the shortcut string.
        /// </summary>
        private string[] ParseShortcut(string shortcutStr)
        {
            var rawParts = shortcutStr.Split(new[] { " + " }, StringSplitOptions.RemoveEmptyEntries);
            var sortedParts = new List<string>();
            string[] modifiers = { "Win", "Ctrl", "Shift", "Alt" };

            foreach (var mod in modifiers)
            {
                if (rawParts.Any(p => p.Equals(mod, StringComparison.OrdinalIgnoreCase)))
                {
                    sortedParts.Add(mod);
                }
            }

            var mainKey = rawParts.FirstOrDefault(p => !modifiers.Any(mod => mod.Equals(p, StringComparison.OrdinalIgnoreCase)));

            if (mainKey != null)
            {
                sortedParts.Add(mainKey);
            }

            return sortedParts.ToArray();
        }
    }
}
