using System.Windows;
using GameWPF.Game;

namespace GameWPF
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            AppSettings.Load(); // Загружаем настройки (звук, экран) при старте
        }

        public static void ApplyScreenModeToAllWindows()
        {
            if (Application.Current == null) return;

            // Копируем окна в массив, чтобы избежать ошибок при изменении
            Window[] windows = new Window[Application.Current.Windows.Count];
            Application.Current.Windows.CopyTo(windows, 0);

            foreach (Window window in windows)
            {
                // Применяем настройки ТОЛЬКО к окнам нашей игры (чтобы не сломать MessageBox)
                if (window is MainWindow || window is SettingsWindow || window is GameWindow ||
                    window is ModifierSelectionWindow || window is HeroSelectionWindow)
                {
                    if (AppSettings.Current.ScreenMode == 1) // 1 = ПОЛНОЭКРАННЫЙ
                    {
                        window.WindowStyle = WindowStyle.None;
                        window.WindowState = WindowState.Maximized;
                    }
                    else // 0 = ОКОННЫЙ
                    {
                        // Сбрасываем полноэкранный режим
                        window.WindowState = WindowState.Normal;
                        window.WindowStyle = WindowStyle.SingleBorderWindow;

                        // Задаем индивидуальные размеры для каждого окна
                        if (window is MainWindow) { window.Width = 800; window.Height = 700; }
                        else if (window is GameWindow) { window.Width = 1200; window.Height = 800; }
                        else if (window is SettingsWindow) { window.Width = 500; window.Height = 400; }
                        else if (window is ModifierSelectionWindow) { window.Width = 600; window.Height = 400; }
                        else if (window is HeroSelectionWindow) { window.Width = 800; window.Height = 550; }

                        // Принудительно центрируем окно на экране (учитывая панель задач Windows)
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