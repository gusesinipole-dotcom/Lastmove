using System.Windows;

namespace GameWPF
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void PlayVsBot_Click(object sender, RoutedEventArgs e)
        {
            ModifierSelectionWindow modWindow = new ModifierSelectionWindow();
            modWindow.Show();
            this.Hide();
        }

        private void PlayOnline_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Сетевой режим находится в разработке!", "В разработке", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void Settings_Click(object sender, RoutedEventArgs e)
        {
            SettingsWindow settings = new SettingsWindow();
            settings.Owner = this;
            settings.ShowDialog();
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}