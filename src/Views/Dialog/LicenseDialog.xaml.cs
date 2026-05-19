using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace Uindou.Views.Dialog
{
    public sealed partial class LicenseDialog : ContentDialog
    {
        public LicenseDialog()
        {
            this.InitializeComponent();

            // Allow the dialog to be larger than the default MaxWidth
            this.Style = Application.Current.Resources["DefaultContentDialogStyle"] as Style;

            if (App.MainWindow?.Content?.XamlRoot is Microsoft.UI.Xaml.XamlRoot xamlRoot)
            {
                this.XamlRoot = xamlRoot;
            }
        }
    }
}
