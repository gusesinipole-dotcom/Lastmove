using System.Collections.Generic;
using System.ComponentModel;
using System.Windows;
using GameWPF.Game;

namespace GameWPF
{
    public partial class HeroSelectionWindow : Window
    {
        private List<HeroDefinition> _heroes;
        private bool _isNavigating = false;
        private NetworkManager _network;

        public HeroSelectionWindow(NetworkManager network = null)
        {
            InitializeComponent();
            _network = network;

            this.Closing += HeroWindow_Closing;
            App.ApplyScreenModeToAllWindows();

            _heroes = HeroDatabase.GetAll();
            HeroList.ItemsSource = _heroes;
            HeroList.SelectedIndex = 0;
        }

        private void HeroWindow_Closing(object sender, CancelEventArgs e)
        {
            if (!_isNavigating && Application.Current.MainWindow != null)
            {
                Application.Current.MainWindow.Show();
            }
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void Random_Click(object sender, RoutedEventArgs e)
        {
            System.Random rnd = new System.Random();
            HeroList.SelectedIndex = rnd.Next(_heroes.Count);
            HeroList.ScrollIntoView(HeroList.SelectedItem);
        }

        private void Next_Click(object sender, RoutedEventArgs e)
        {
            HeroDefinition selectedHero = HeroList.SelectedItem as HeroDefinition;
            if (selectedHero == null) return;

            System.Random rnd = new System.Random();
            HeroDefinition botHero = _heroes[rnd.Next(_heroes.Count)];

            _isNavigating = true;

            ModifierSelectionWindow modWindow = new ModifierSelectionWindow(selectedHero, botHero, _network);
            modWindow.Show();
            this.Close();
        }
    }
}