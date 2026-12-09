using System.Collections.Generic;
using System.Linq;
using System.Windows;
using GameWPF.Game;

namespace GameWPF
{
    public partial class HeroSelectionWindow : Window
    {
        private List<HeroDefinition> _heroes;
        private NetworkManager _network;
        private string _clientHeroName = null;
        private HeroDefinition _hostHero = null;

        public HeroSelectionWindow(NetworkManager network = null)
        {
            InitializeComponent();
            _network = network;
            App.ApplyScreenModeToAllWindows();

            _heroes = HeroDatabase.GetAll();
            HeroList.ItemsSource = _heroes;
            HeroList.SelectedIndex = 0;

            if (_network != null)
            {
                if (_network.Role == NetworkRole.Client)
                {
                    // Клиент ждет, когда Хост начнет игру
                    _network.OnStateReceived += HandleStateReceived;
                }
                else if (_network.Role == NetworkRole.Host)
                {
                    // Хост СРАЗУ начинает слушать выбор клиента (не дожидаясь клика!)
                    _network.OnActionReceived += HandleClientAction;
                }
            }
        }

        private void HandleStateReceived(NetworkGameInfo info)
        {
            _network.OnStateReceived -= HandleStateReceived;
            Dispatcher.Invoke(() => {
                GameWindow gameWin = new GameWindow(info, _network);
                gameWin.Show();
                this.Close();
            });
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            if (Application.Current.MainWindow != null) Application.Current.MainWindow.Show();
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

            if (_network != null)
            {
                if (_network.Role == NetworkRole.Client)
                {
                    _network.SendAction("SelectHero", selectedHero.Name);
                    HeroList.IsEnabled = false;
                    NextButton.IsEnabled = false;
                    StatusText.Text = "Ожидание Хоста...";
                }
                else if (_network.Role == NetworkRole.Host)
                {
                    _hostHero = selectedHero;
                    HeroList.IsEnabled = false;
                    NextButton.IsEnabled = false;
                    StatusText.Text = "Ожидание выбора героя Клиентом...";

                    // Если клиент уже выбрал (пока хост думал) - сразу переходим
                    if (_clientHeroName != null) ProceedHost();
                }
            }
            else
            {
                // Локальная игра
                System.Random rnd = new System.Random();
                HeroDefinition botHero = _heroes[rnd.Next(_heroes.Count)];
                ModifierSelectionWindow modWindow = new ModifierSelectionWindow(selectedHero, botHero, _network);
                modWindow.Show();
                this.Close();
            }
        }

        private void HandleClientAction(string actionName, object data)
        {
            if (actionName == "SelectHero")
            {
                _clientHeroName = (string)data;
                // Если Хост уже выбрал - переходим в игру
                if (_hostHero != null)
                {
                    Dispatcher.Invoke(() => ProceedHost());
                }
            }
        }

        private void ProceedHost()
        {
            _network.OnActionReceived -= HandleClientAction;
            HeroDefinition clientHero = _heroes.FirstOrDefault(h => h.Name == _clientHeroName);

            if (clientHero == null) clientHero = _heroes[0]; // Защита от ошибки

            ModifierSelectionWindow modWindow = new ModifierSelectionWindow(_hostHero, clientHero, _network);
            modWindow.Show();
            this.Close();
        }
    }
}