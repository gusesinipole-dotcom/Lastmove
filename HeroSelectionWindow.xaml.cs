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

        public HeroSelectionWindow()
        {
            InitializeComponent();

            this.Closing += HeroWindow_Closing;
            App.ApplyScreenModeToAllWindows();

            _heroes = HeroDatabase.GetAll();
            HeroList.ItemsSource = _heroes;
            HeroList.SelectedIndex = 0; // По умолчанию выбран первый
        }

        private void HeroWindow_Closing(object sender, CancelEventArgs e)
        {
            // Если мы просто закрыли окно, возвращаем меню
            if (!_isNavigating && Application.Current.MainWindow != null)
            {
                Application.Current.MainWindow.Show();
            }
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            this.Close(); // Вернет в меню через Closing
        }

        // ОБНОВЛЕННЫЙ МЕТОД: теперь просто выбирает случайного героя, но не переходит дальше
        private void Random_Click(object sender, RoutedEventArgs e)
        {
            System.Random rnd = new System.Random();
            HeroList.SelectedIndex = rnd.Next(_heroes.Count);

            // Прокручиваем к выбранному элементу, чтобы точно его увидеть
            HeroList.ScrollIntoView(HeroList.SelectedItem);
        }

        private void Next_Click(object sender, RoutedEventArgs e)
        {
            HeroDefinition selectedHero = HeroList.SelectedItem as HeroDefinition;
            if (selectedHero == null) return;

            // Случайный герой для бота
            System.Random rnd = new System.Random();
            HeroDefinition botHero = _heroes[rnd.Next(_heroes.Count)];

            _isNavigating = true;

            // Открываем окно выбора модификаторов
            ModifierSelectionWindow modWindow = new ModifierSelectionWindow(selectedHero, botHero);
            modWindow.Show();
            this.Close();
        }
    }
}