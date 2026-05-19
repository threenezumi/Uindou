using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace Uindou.Views.Dialog
{
    public sealed partial class LanguageRestartDialog : ContentDialog
    {
        public LanguageRestartDialog()
        {
            this.InitializeComponent();

            this.Style = Application.Current.Resources["DefaultContentDialogStyle"] as Style;
            this.DefaultButton = ContentDialogButton.Primary;

            if (App.MainWindow?.Content?.XamlRoot is XamlRoot xamlRoot)
            {
                this.XamlRoot = xamlRoot;
            }
        }
    }
}
