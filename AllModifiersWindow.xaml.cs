using System.Windows;
using GameWPF.Game;

namespace GameWPF
{
    public partial class AllModifiersWindow : Window
    {
        public AllModifiersWindow()
        {
            InitializeComponent();
            App.ApplyScreenModeToAllWindows();
            ModsList.ItemsSource = ModifierDatabase.GetAll();
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            this.Close(); // Закроет окно и вернет в справку
        }
    }
}