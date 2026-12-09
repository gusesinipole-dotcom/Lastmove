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
        private NetworkManager _network;

        // Конструктор для Хоста / Локальной игры
        public GameWindow(List<GameModifier> modifiers, HeroDefinition p1Hero, HeroDefinition p2Hero, NetworkManager network = null)
        {
            InitializeComponent();
            _currentModifiers = modifiers;
            _playerHero = p1Hero;
            _botHero = p2Hero;
            _network = network;

            App.ApplyScreenModeToAllWindows();
            this.Closing += GameWindow_Closing;

            DataContext = new GameViewModel(_network, _currentModifiers, _playerHero, _botHero);
        }

        // Конструктор для Клиента
        public GameWindow(NetworkGameInfo info, NetworkManager network)
        {
            InitializeComponent();
            _network = network;

            App.ApplyScreenModeToAllWindows();
            this.Closing += GameWindow_Closing;

            DataContext = new GameViewModel(_network, info);
        }

        private void Help_Click(object sender, RoutedEventArgs e) { HelpWindow h = new HelpWindow { Owner = this }; h.ShowDialog(); }
        private void Settings_Click(object sender, RoutedEventArgs e) { SettingsWindow s = new SettingsWindow { Owner = this }; s.Show(); this.Hide(); }
        private void GameWindow_Closing(object sender, CancelEventArgs e) { if (Application.Current.MainWindow != null) Application.Current.MainWindow.Show(); }
        private void Restart_Click(object sender, RoutedEventArgs e) { if (_network == null) DataContext = new GameViewModel(null, _currentModifiers, _playerHero, _botHero); }
        private void BackToMenu_Click(object sender, RoutedEventArgs e) { this.Close(); }
    }
}