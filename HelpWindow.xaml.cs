using System.Windows;

namespace GameWPF
{
    public partial class HelpWindow : Window
    {
        public HelpWindow()
        {
            InitializeComponent();
        }

        private void Cards_Click(object sender, RoutedEventArgs e)
        {
            AllCardsWindow win = new AllCardsWindow { Owner = this };
            win.ShowDialog();
        }

        private void Mods_Click(object sender, RoutedEventArgs e)
        {
            AllModifiersWindow win = new AllModifiersWindow { Owner = this };
            win.ShowDialog();
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}