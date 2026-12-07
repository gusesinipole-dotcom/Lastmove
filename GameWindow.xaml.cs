using System.Collections.Generic;
using System.ComponentModel;
using System.Windows;
using GameWPF.Game;
using GameWPF.ViewModels;

namespace GameWPF
{
    public partial class GameWindow : Window
    {
        private List<GameModifier> _currentModifiers;
        private HeroDefinition _playerHero;
        private HeroDefinition _botHero;

        public GameWindow(List<GameModifier> modifiers, HeroDefinition p1Hero, HeroDefinition p2Hero)
        {
            InitializeComponent();
            _currentModifiers = modifiers;
            _playerHero = p1Hero;
            _botHero = p2Hero;

            App.ApplyScreenModeToAllWindows();
            this.Closing += GameWindow_Closing;

            // Теперь ViewModel сама знает про модификаторы и героев
            DataContext = new GameViewModel(_currentModifiers, _playerHero, _botHero);
        }

        private void Help_Click(object sender, RoutedEventArgs e)
        {
            HelpWindow help = new HelpWindow();
            help.Owner = this;
            help.ShowDialog();
        }

        private void Settings_Click(object sender, RoutedEventArgs e)
        {
            SettingsWindow settings = new SettingsWindow();
            settings.Owner = this;
            settings.Show();
            this.Hide();
        }

        private void GameWindow_Closing(object sender, CancelEventArgs e)
        {
            if (Application.Current.MainWindow != null)
                Application.Current.MainWindow.Show();
        }

        private void Restart_Click(object sender, RoutedEventArgs e)
        {
            // Пересоздаем ViewModel с ТЕМИ ЖЕ модификаторами и героями
            DataContext = new GameViewModel(_currentModifiers, _playerHero, _botHero);
        }

        private void BackToMenu_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}