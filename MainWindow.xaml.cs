using System.ComponentModel;
using System.Windows;
using GameWPF.Game;

namespace GameWPF
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            Application.Current.MainWindow = this;
            this.Closing += MainWindow_Closing;
            App.ApplyScreenModeToAllWindows();
        }

        private void MainWindow_Closing(object sender, CancelEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void PlayVsBot_Click(object sender, RoutedEventArgs e)
        {
            // Передаем null, так как это локальная игра (без сети)
            HeroSelectionWindow heroWindow = new HeroSelectionWindow(null);
            heroWindow.Show();
            this.Hide();
        }

        private void PlayOnline_Click(object sender, RoutedEventArgs e)
        {
            // Открываем окно подключения по сети
            MultiplayerWindow mpWindow = new MultiplayerWindow();
            mpWindow.Show();
            this.Hide();
        }

        private void Settings_Click(object sender, RoutedEventArgs e)
        {
            SettingsWindow settings = new SettingsWindow();
            settings.Owner = this;
            settings.Show();
            this.Hide();
        }

        private void Help_Click(object sender, RoutedEventArgs e)
        {
            HelpWindow help = new HelpWindow();
            help.Owner = this;
            help.ShowDialog();
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show("Вы точно хотите выйти из Last Move?", "Подтверждение выхода", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                Application.Current.Shutdown();
            }
        }
    }
}