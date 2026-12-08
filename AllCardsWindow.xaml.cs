using System.Windows;
using GameWPF.Game;

namespace GameWPF
{
    public partial class AllCardsWindow : Window
    {
        public AllCardsWindow()
        {
            InitializeComponent();
            App.ApplyScreenModeToAllWindows();
            CardsList.ItemsSource = StarterCards.CreateStarterDeck();
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            this.Close(); // Закроет окно и вернет в справку
        }
    }
}