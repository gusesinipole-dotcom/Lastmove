using System.Collections.Generic;
using System.Windows;
using GameWPF.Game;
using GameWPF.ViewModels;

namespace GameWPF
{
    public partial class GameWindow : Window
    {
        private List<GameModifier> _currentModifiers;

        public GameWindow(List<GameModifier> modifiers = null)
        {
            InitializeComponent();
            _currentModifiers = modifiers;
            DataContext = new GameViewModel(_currentModifiers);

            if (modifiers != null && modifiers.Count > 0)
            {
                ModsText.Text = "Режим: " + modifiers[0].Name + " (" + modifiers[0].Description + ")";
            }
            else
            {
                ModsText.Text = "Режим: Стандартная игра";
            }
        }

        private void Restart_Click(object sender, RoutedEventArgs e)
        {
            DataContext = new GameViewModel(_currentModifiers);
        }

        private void BackToMenu_Click(object sender, RoutedEventArgs e)
        {
            MainWindow menu = new MainWindow();
            menu.Show();
            this.Close();
        }
    }
}