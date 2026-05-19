using Microsoft.UI;
using Microsoft.UI.Windowing;
using WinUIEx;

namespace Uindou
{
    public sealed partial class MainWindow : WindowEx
    {
        public MainWindow()
        {
            InitializeComponent();

            this.ExtendsContentIntoTitleBar = true;
            this.SetTitleBar(titlebar);
            this.AppWindow.TitleBar.ButtonBackgroundColor = Colors.Transparent;
            this.AppWindow.TitleBar.PreferredTheme = TitleBarTheme.UseDefaultAppMode;

            this.IsMaximizable = false;
            this.IsMinimizable = true;
            this.IsResizable = false;

            this.SetWindowSize(900, 600);
            this.CenterOnScreen();

            RootFrame.Navigate(typeof(Views.SettingsPage));
        }
    }
}
