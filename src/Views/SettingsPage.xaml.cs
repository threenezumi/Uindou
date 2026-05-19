using System;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using Microsoft.Windows.AppLifecycle;
using Uindou.ViewModels;
using Uindou.Views.Dialog;
using Windows.System;

namespace Uindou.Views
{
    public sealed partial class SettingsPage : Page
    {
        public SettingsViewModel ViewModel { get; }

        public SettingsPage()
        {
            ViewModel = App.GetService<SettingsViewModel>();
            InitializeComponent();
        }

        protected override async void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);
            try
            {
                await ViewModel.InitializeAsync();
            }
            catch (Exception)
            {
                // TODO: Add logging
            }
        }

        private async void ShortcutCard_Click(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
        {
            try
            {
                var dialog = new ShortcutDialog(ViewModel.ShortcutKey)
                {
                    XamlRoot = this.XamlRoot,
                    RequestedTheme = this.ActualTheme
                };

                var result = await dialog.ShowAsync();

                if (result == ContentDialogResult.Primary)
                {
                    if (!string.IsNullOrEmpty(dialog.ShortcutResult))
                    {
                        ViewModel.ShortcutKey = dialog.ShortcutResult;
                    }
                }
            }
            catch (Exception)
            {
                // TODO: Add logging
            }
        }

        private async void LanguageComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (e.RemovedItems.Count == 0)
            {
                return;
            }

            if (sender is not ComboBox comboBox || comboBox.SelectedValue is not string newLanguage)
            {
                return;
            }

            try
            {
                var dialog = new LanguageRestartDialog()
                {
                    XamlRoot = this.XamlRoot,
                    RequestedTheme = this.ActualTheme
                };

                var result = await dialog.ShowAsync();

                // Update language without restarting.
                // User can restart manually if they want to.
                await ViewModel.ApplyLanguageAsync(newLanguage);
                if (result == ContentDialogResult.Primary)
                {
                    AppInstance.Restart(string.Empty);
                }
            }
            catch (Exception)
            {
                // TODO: Add logging
            }
        }

        private async void OpenStartupSettings_Click(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
        {
            try
            {
                // Open Windows startup apps settings
                await Launcher.LaunchUriAsync(new Uri("ms-settings:startupapps"));
            }
            catch (Exception)
            {
                // TODO: Add logging
            }
        }

        private async void WebButton_Click(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
        {
            try
            {
                await Launcher.LaunchUriAsync(new Uri("https://uindou.app/home"));
            }
            catch (Exception)
            {
                // TODO: Add logging
            }
        }

        private async void LicenseButton_Click(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
        {
            try
            {
                var dialog = new LicenseDialog()
                {
                    XamlRoot = this.XamlRoot,
                    RequestedTheme = this.ActualTheme
                };
                await dialog.ShowAsync();
            }
            catch (Exception)
            {
                // TODO: Add logging
            }
        }

        private async void LibraryButton_Click(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
        {
            try
            {
                var uri = new Uri("ms-appx:///Assets/Acknowledgement.pdf");
                var file = await Windows.Storage.StorageFile.GetFileFromApplicationUriAsync(uri);
                await Launcher.LaunchFileAsync(file);
            }
            catch (Exception)
            {
                // TODO: Add logging
            }
        }

        // private void FeedbackButton_Click(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
        // {
        //    TODO: Determine how to send feedback
        // }
    }
}
