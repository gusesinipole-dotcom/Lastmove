using System.ComponentModel;
using System.Windows;
using GameWPF.Game;

namespace GameWPF
{
    public partial class SettingsWindow : Window
    {
        private bool _isDirty = false;
        private bool _isInitializing = true;
        private int _originalScreenMode;

        public SettingsWindow()
        {
            InitializeComponent();

            _originalScreenMode = AppSettings.Current.ScreenMode;

            VolumeSlider.Value = AppSettings.Current.Volume;
            DifficultyCombo.SelectedIndex = AppSettings.Current.BotDifficulty;
            ScreenCombo.SelectedIndex = _originalScreenMode;

            App.ApplyScreenModeToAllWindows();
            _isInitializing = false;
        }

        private void Setting_Changed(object sender, RoutedEventArgs e)
        {
            if (!_isInitializing)
            {
                _isDirty = true;
                if (sender == ScreenCombo)
                {
                    AppSettings.Current.ScreenMode = ScreenCombo.SelectedIndex;
                    App.ApplyScreenModeToAllWindows();
                }
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            AppSettings.Current.Volume = (int)VolumeSlider.Value;
            AppSettings.Current.BotDifficulty = DifficultyCombo.SelectedIndex;
            AppSettings.Current.ScreenMode = ScreenCombo.SelectedIndex;

            AppSettings.Save();
            App.ApplyScreenModeToAllWindows();

            _isDirty = false;
            MessageBox.Show("Настройки успешно сохранены!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void Window_Closing(object sender, CancelEventArgs e)
        {
            if (_isDirty)
            {
                var result = MessageBox.Show("Вы точно хотите вернуться, не сохранив изменения?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                if (result == MessageBoxResult.No)
                {
                    e.Cancel = true;
                    return;
                }

                if (AppSettings.Current.ScreenMode != _originalScreenMode)
                {
                    AppSettings.Current.ScreenMode = _originalScreenMode;
                    App.ApplyScreenModeToAllWindows();
                }
            }

            if (this.Owner != null)
                this.Owner.Show();
            else if (Application.Current.MainWindow != null)
                Application.Current.MainWindow.Show();
        }
    }
}