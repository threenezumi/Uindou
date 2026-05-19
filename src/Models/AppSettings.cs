using System.Text.Json.Serialization;

namespace Uindou.Models
{
    /// <summary>
    /// Specifies the theme of the application.
    /// </summary>
    public enum AppTheme
    {
        System,
        Light,
        Dark
    }

    /// <summary>
    /// Specifies which monitor to target when moving windows.
    /// </summary>
    public enum TargetMonitorMode
    {
        WindowMonitor,
        CursorMonitor
    }

    /// <summary>
    /// Specifies the display mode of the tray icon.
    /// </summary>
    public enum TrayIconVisibility
    {
        Colorful,
        Monochrome,
        Hidden
    }

    /// <summary>
    /// Application settings.
    /// Default values are defined in this class.
    /// </summary>
    public class AppSettings
    {
        // Window Resizing
        public bool Resizing { get; set; } = false;
        public int WindowWidthPercentage { get; set; } = 65;
        public int WindowHeightPercentage { get; set; } = 75;

        // Key combination
        public string ShortcutKey { get; set; } = "Win + Ctrl + Alt + J";

        // Behavior
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public TargetMonitorMode TargetMonitor { get; set; } = TargetMonitorMode.WindowMonitor;

        public bool ApplyToMaximized { get; set; } = false;

        // Application Settings
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public AppTheme Theme { get; set; } = AppTheme.System;

        public string Language { get; set; } = "System"; // Keep as string for BCP-47 tags (e.g. "ja-JP")

        public bool RunAtStartup { get; set; } = false;

        [JsonConverter(typeof(JsonStringEnumConverter))]
        public TrayIconVisibility TrayIconMode { get; set; } = TrayIconVisibility.Colorful;
    }
}
