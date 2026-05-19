# Instructions for Uindou

## 📌 Overview

This project is a desktop application built with WinUI 3 and the Windows App SDK.
It is a utility tool that provides a simple function to **"move the active window to the center of the screen using a global shortcut key"** and runs as a background process in the system tray.

## 🗺️ Implementation Directory

A guide to the directory structure and roles for both humans and AI to understand where features are implemented.

```text
src/
├── App.xaml             # Application resource definitions and lifecycle management.
├── MainWindow.xaml      # Main window. Hosts navigation and settings pages.
├── Program.cs           # Entry point. WinUI 3 application startup processing.
├── Core/                # OS-level core logic
│   └── NativeMethods.cs # Win32 API wrapper. Handles low-level processing such as getting and moving windows.
├── Models/              # Data structures
│   └── AppSettings.cs   # Data class for application settings. Default values are defined here.
├── ViewModels/          # Logic - MVVM
│   └── SettingsViewModel.cs # Data binding and business logic for the settings page.
├── Views/               # UI definitions - XAML
│   ├── SettingsPage.xaml # User settings page.
│   ├── TrayIcon/        # Task tray icon related implementation (H.NotifyIcon, etc.).
│   └── Dialog/          # Various dialog UIs (ShortcutDialog, LicenseDialog, LanguageRestartDialog, etc.).
├── Services/            # External features, OS integration, and state management
│   ├── ActivationService.cs   # Coordinates keyboard hooks and window actions.
│   ├── KeyboardHookService.cs # Global hotkey (shortcut) registration and key input detection.
│   ├── WindowService.cs       # Logic for moving windows to the center and UI window management.
│   ├── SettingsService.cs     # Saving and loading application settings.
│   ├── StartupService.cs      # Management of automatic startup when Windows boots.
│   ├── ThemeSelectorService.cs # Theme (Dark/Light) switching.
│   ├── LanguageService.cs     # Display language switching.
│   ├── TrayService.cs         # Tray icon management and updates.
│   └── IconProvider.cs        # Provides tray icons based on mode and system theme.
├── Controls/            # Custom UI controls
│   └── ShortcutKeyView.xaml # Dedicated control for users to input and set shortcut keys.
└── Styles/              # XAML themes and styles
    └── ...
```

## 📝 Conventions & Rules

1.  **Language**
    - Implement code, comments, and documentation entirely in English.
    - Respond to prompts in the same language they were written in.
2.  **Architecture Pattern**
    - Adhere to the MVVM pattern using `CommunityToolkit.Mvvm`.
3.  **WinUI 3 Development Rules**
    - Avoid old UWP patterns and use the correct WinUI 3 (Windows App SDK) APIs.
    - When using Win32 APIs directly, implement them in `Core/NativeMethods.cs`.
    - Follow the existing UI style for the settings screen.

## 🙋‍♂️ For Human Developers

1. Format the XAML and C# files roughly.
2. If original code is messy, it's OK to refactor it into a better form if you think it improves the code.
3. At present, the application is packaged (MSIX) and expected to be downloaded from the Microsoft Store.
