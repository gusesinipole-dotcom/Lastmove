using System.Windows;
using GameWPF.Game;

namespace GameWPF
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            AppSettings.Load();
        }

        public static void ApplyScreenModeToAllWindows()
        {
            if (Application.Current == null) return;

            Window[] windows = new Window[Application.Current.Windows.Count];
            Application.Current.Windows.CopyTo(windows, 0);

            foreach (Window window in windows)
            {
                // Добавлен MultiplayerWindow
                if (window is MainWindow || window is SettingsWindow || window is GameWindow ||
                    window is ModifierSelectionWindow || window is HeroSelectionWindow ||
                    window is AllCardsWindow || window is AllModifiersWindow || window is MultiplayerWindow)
                {
                    if (AppSettings.Current.ScreenMode == 1) // 1 = ПОЛНОЭКРАННЫЙ
                    {
                        window.WindowStyle = WindowStyle.None;
                        window.WindowState = WindowState.Maximized;
                    }
                    else // 0 = ОКОННЫЙ
                    {
                        window.WindowState = WindowState.Normal;
                        window.WindowStyle = WindowStyle.SingleBorderWindow;

                        if (window is MainWindow) { window.Width = 800; window.Height = 700; }
                        else if (window is GameWindow) { window.Width = 1200; window.Height = 800; }
                        else if (window is SettingsWindow) { window.Width = 500; window.Height = 400; }
                        else if (window is ModifierSelectionWindow) { window.Width = 600; window.Height = 400; }
                        else if (window is HeroSelectionWindow) { window.Width = 800; window.Height = 550; }
                        else if (window is AllCardsWindow) { window.Width = 1000; window.Height = 700; }
                        else if (window is AllModifiersWindow) { window.Width = 700; window.Height = 500; }
                        else if (window is MultiplayerWindow) { window.Width = 500; window.Height = 400; } // Размер окна сети

                        // Центрирование
                        double screenWidth = SystemParameters.WorkArea.Width;
                        double screenHeight = SystemParameters.WorkArea.Height;

                        window.WindowStartupLocation = WindowStartupLocation.Manual;
                        window.Left = (screenWidth - window.Width) / 2 + SystemParameters.WorkArea.Left;
                        window.Top = (screenHeight - window.Height) / 2 + SystemParameters.WorkArea.Top;
                    }
                }
            }
        }
    }
}