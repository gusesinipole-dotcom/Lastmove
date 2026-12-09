using System.Windows;
using GameWPF.Game;

namespace GameWPF
{
    public partial class MultiplayerWindow : Window
    {
        private NetworkManager _network = new NetworkManager();
        private bool _isConnecting = false;

        public MultiplayerWindow()
        {
            InitializeComponent();
            App.ApplyScreenModeToAllWindows();
            Closing += (s, e) => { if (Application.Current.MainWindow != null) Application.Current.MainWindow.Show(); };
        }

        private void Host_Click(object sender, RoutedEventArgs e)
        {
            StatusText.Text = "Ожидание клиента...";

            _network.OnClientConnected -= HandleClientConnected;
            _network.OnClientConnected += HandleClientConnected;

            _network.StartHost(8888);
        }

        private void HandleClientConnected()
        {
            _network.OnClientConnected -= HandleClientConnected;
            Dispatcher.Invoke(() => {
                HeroSelectionWindow heroWin = new HeroSelectionWindow(_network);
                heroWin.Show();
                this.Hide();
            });
        }

        private void Join_Click(object sender, RoutedEventArgs e)
        {
            if (_isConnecting) return;
            _isConnecting = true;
            StatusText.Text = "Поиск игры...";

            _network.OnConnectionFailed -= HandleConnectionFailed;
            _network.OnConnectionFailed += HandleConnectionFailed;

            _network.OnStateReceived -= HandleStateReceived;
            _network.OnStateReceived += HandleStateReceived;

            _network.ConnectClient(IpBox.Text.Trim(), 8888);
        }

        private void HandleConnectionFailed(string errorMsg)
        {
            _network.OnConnectionFailed -= HandleConnectionFailed;
            Dispatcher.Invoke(() =>
            {
                StatusText.Text = "Ошибка!";
                _isConnecting = false;
                MessageBox.Show(errorMsg, "Ошибка подключения", MessageBoxButton.OK, MessageBoxImage.Error);
            });
        }

        private void HandleStateReceived(NetworkGameInfo info)
        {
            _network.OnStateReceived -= HandleStateReceived;
            Dispatcher.Invoke(() => {
                GameWindow gameWin = new GameWindow(info, _network);
                gameWin.Show();
                this.Hide();
            });
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}