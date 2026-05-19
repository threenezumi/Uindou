using System;
using System.Drawing;
using System.IO;
using Uindou.Models;

namespace Uindou.Services
{
    /// <summary>
    /// Provides icons for the tray based on mode and system theme.
    /// </summary>
    public class IconProvider
    {
        /// <summary>
        /// Gets the appropriate icon based on the given mode and theme.
        /// </summary>
        public Icon? GetIcon(TrayIconVisibility mode, bool isDarkTheme)
        {
            var basePath = AppContext.BaseDirectory;
            var assetsPath = Path.Combine(basePath, "Assets");

            return mode switch
            {
                TrayIconVisibility.Colorful => new Icon(Path.Combine(assetsPath, "logo.ico")),
                TrayIconVisibility.Monochrome => new Icon(Path.Combine(assetsPath, isDarkTheme ? "logo-dark.ico" : "logo-light.ico")),
                _ => null,
            };
        }
    }
}
