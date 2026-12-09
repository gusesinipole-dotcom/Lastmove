using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using GameWPF.Game;

namespace GameWPF.ViewModels
{
    public class GameViewModel : INotifyPropertyChanged
    {
        private GameEngine _engine;
        private NetworkManager _network;
        private GameState _state;
        private Guid? _selectedAttackerId;

        public bool IsHost { get { return _network != null && _network.Role == NetworkRole.Host; } }
        public bool IsClient { get { return _network != null && _network.Role == NetworkRole.Client; } }
        public bool IsLocalGame { get { return _network == null; } }

        private PlayerState _me;
        private PlayerState _opponent;

        public bool IsMyTurn { get; private set; }

        public string MyHeroName { get; private set; }
        public string EnemyHeroName { get; private set; }
        public string ModifierText { get; private set; }

        public ObservableCollection<CardViewModel> MyHand { get; private set; }
        public ObservableCollection<MinionViewModel> MyBoard { get; private set; }
        public ObservableCollection<MinionViewModel> EnemyBoard { get; private set; }

        public ICommand PlayCardCommand { get; private set; }
        public ICommand EndTurnCommand { get; private set; }
        public ICommand ClickMyMinionCommand { get; private set; }
        public ICommand ClickEnemyMinionCommand { get; private set; }
        public ICommand ClickEnemyHeroCommand { get; private set; }

        public GameViewModel(NetworkManager network, List<GameModifier> modifiers, HeroDefinition p1Hero, HeroDefinition p2Hero)
        {
            _network = network;
            _engine = new GameEngine(modifiers, p1Hero, p2Hero);
            _state = _engine.State;

            if (modifiers != null && modifiers.Count > 0)
                ModifierText = "Режим: " + modifiers[0].Name;
            else
                ModifierText = "Режим: Стандартная игра";

            _me = _state.Player1;
            _opponent = _state.Player2;
            MyHeroName = _me.Hero.Name;
            EnemyHeroName = _opponent.Hero.Name;

            _engine.StateChanged += OnEngineStateChanged;

            if (IsHost)
            {
                _network.OnActionReceived += OnClientAction;
                _network.OnClientConnected += () => { SendStateToClient(); };
            }

            InitCollections();
            _engine.StartGame();
            SendStateToClient();
        }

        public GameViewModel(NetworkManager network, NetworkGameInfo info)
        {
            _network = network;
            InitCollections();
            _network.OnStateReceived += OnStateReceived;
            UpdateFromRemote(info);
        }

        private void InitCollections()
        {
            MyHand = new ObservableCollection<CardViewModel>();
            MyBoard = new ObservableCollection<MinionViewModel>();
            EnemyBoard = new ObservableCollection<MinionViewModel>();

            PlayCardCommand = new RelayCommand<CardViewModel>(PlayCard, _ => IsMyTurn && !IsGameOver);
            EndTurnCommand = new RelayCommand(EndTurn, () => IsMyTurn && !IsGameOver);
            ClickMyMinionCommand = new RelayCommand<MinionViewModel>(ClickMyMinion);
            ClickEnemyMinionCommand = new RelayCommand<MinionViewModel>(ClickEnemyMinion);
            ClickEnemyHeroCommand = new RelayCommand(ClickEnemyHero);
        }

        private void OnClientAction(string actionName, object payload)
        {
            if (!IsHost) return;

            if (actionName == "PlayCard") _engine.PlayCard((int)payload);
            else if (actionName == "Attack")
            {
                var guids = (Guid[])payload;
                _engine.Attack(guids[0], guids[1]);
            }
            else if (actionName == "EndTurn") _engine.EndTurn();

            SendStateToClient();
        }

        private void SendStateToClient()
        {
            if (IsHost && _network != null)
                _network.SendState(new NetworkGameInfo { State = _engine.State, ModifierText = ModifierText });
        }

        private void OnStateReceived(NetworkGameInfo info)
        {
            if (Application.Current != null && Application.Current.Dispatcher != null && !Application.Current.Dispatcher.CheckAccess())
                Application.Current.Dispatcher.Invoke(() => UpdateFromRemote(info));
            else
                UpdateFromRemote(info);
        }

        private void UpdateFromRemote(NetworkGameInfo info)
        {
            if (!IsClient) return;

            _state = info.State;
            _me = _state.Player2;
            _opponent = _state.Player1;

            IsMyTurn = _state.CurrentPlayer == _me;
            ModifierText = info.ModifierText;
            MyHeroName = _me.Hero.Name;
            EnemyHeroName = _opponent.Hero.Name;

            RefreshUI();
        }

        private void OnEngineStateChanged()
        {
            IsMyTurn = _engine.State.CurrentPlayer == _me;
            if (Application.Current != null && Application.Current.Dispatcher != null && !Application.Current.Dispatcher.CheckAccess())
                Application.Current.Dispatcher.Invoke(RefreshUI);
            else
                RefreshUI();
        }

        private void RefreshUI()
        {
            if (_me == null || MyHand == null) return;

            MyHand.Clear();
            foreach (var c in _me.Hand.Cards)
            {
                var cvm = new CardViewModel(c);
                cvm.IsPlayable = IsMyTurn && _me.CanPlay(c.Definition);
                MyHand.Add(cvm);
            }

            MyBoard.Clear();
            foreach (var m in _me.Board)
            {
                var mvm = new MinionViewModel(m);
                mvm.IsSelected = _selectedAttackerId.HasValue && m.Id == _selectedAttackerId.Value;
                MyBoard.Add(mvm);
            }

            EnemyBoard.Clear();
            foreach (var m in _opponent.Board)
            {
                EnemyBoard.Add(new MinionViewModel(m));
            }

            MyHealth = _me.Health;
            MyMana = _me.Mana + "/" + _me.MaxMana;
            MyDeck = _me.Deck.Count;
            EnemyHealth = _opponent.Health;
            EnemyMana = _opponent.Mana + "/" + _opponent.MaxMana;
            EnemyDeck = _opponent.Deck.Count;

            if (_state.IsGameOver)
            {
                StatusText = "Игра окончена.";
                IsGameOver = true;
                WinnerMessage = (_state.Winner != null && _state.Winner.Id == _me.Id) ? "ПОБЕДА!" : "ПОРАЖЕНИЕ...";
            }
            else
            {
                StatusText = "Ход " + _state.TurnNumber + " — " + (_state.CurrentPlayer.Id == _me.Id ? "Твой" : "Врага");
                IsGameOver = false;
            }

            OnPropertyChanged("MyHeroName"); OnPropertyChanged("EnemyHeroName"); OnPropertyChanged("ModifierText");
            OnPropertyChanged("MyHealth"); OnPropertyChanged("MyMana"); OnPropertyChanged("MyDeck");
            OnPropertyChanged("EnemyHealth"); OnPropertyChanged("EnemyMana"); OnPropertyChanged("EnemyDeck"); OnPropertyChanged("StatusText");

            // ЭТО ЗАСТАВИТ КНОПКУ ОБНОВИТЬСЯ
            CommandManager.InvalidateRequerySuggested();
        }

        private void PlayCard(CardViewModel card)
        {
            if (card == null || !IsMyTurn) return;
            int index = MyHand.IndexOf(card);
            if (index < 0) return;

            if (IsClient) _network.SendAction("PlayCard", index);
            else { _engine.PlayCard(index); SendStateToClient(); }
        }

        private void EndTurn()
        {
            if (!IsMyTurn) return;
            _selectedAttackerId = null;

            if (IsClient)
            {
                _network.SendAction("EndTurn", null);
            }
            else
            {
                _engine.EndTurn();
                SendStateToClient();

                if (IsLocalGame && !_engine.State.IsGameOver)
                {
                    RunBotTurnAsync();
                }
            }
        }

        private void ClickMyMinion(MinionViewModel m)
        {
            if (m == null || !IsMyTurn) return;
            if (_selectedAttackerId == m.Minion.Id) _selectedAttackerId = null;
            else if (m.CanAttack) _selectedAttackerId = m.Minion.Id;
            RefreshUI();
        }

        private void ClickEnemyMinion(MinionViewModel m)
        {
            if (m == null || _selectedAttackerId == null || !IsMyTurn) return;

            var guids = new Guid[] { _selectedAttackerId.Value, m.Minion.Id };
            if (IsClient) _network.SendAction("Attack", guids);
            else { _engine.Attack(guids[0], guids[1]); SendStateToClient(); }
            _selectedAttackerId = null;
        }

        private void ClickEnemyHero()
        {
            if (_selectedAttackerId == null || !IsMyTurn) return;

            var guids = new Guid[] { _selectedAttackerId.Value, _opponent.Id };
            if (IsClient) _network.SendAction("Attack", guids);
            else { _engine.Attack(guids[0], guids[1]); SendStateToClient(); }
            _selectedAttackerId = null;
        }

        private async void RunBotTurnAsync()
        {
            await Task.Delay(800);
            var bot = _engine.State.CurrentPlayer;
            var enemy = _engine.State.Player1;
            if (bot != _opponent) return;

            bool acted = true;
            while (acted && !_engine.State.IsGameOver)
            {
                acted = false;
                var playableCards = bot.Hand.Cards
                    .Select((card, index) => new { card, index })
                    .Where(x => bot.CanPlay(x.card.Definition))
                    .OrderByDescending(x => x.card.Definition.Cost)
                    .ToList();

                if (playableCards.Count > 0)
                {
                    _engine.PlayCard(playableCards.First().index);
                    acted = true;
                    await Task.Delay(500);
                }
            }

            var botBoard = bot.Board.ToList();
            foreach (var minion in botBoard)
            {
                if (_engine.State.IsGameOver) break;
                if (!minion.CanAttack) continue;

                var enemyBoard = enemy.Board.ToList();
                var taunts = enemyBoard.Where(m => m.HasTaunt).ToList();

                int totalAttack = bot.Board.Where(m => m.CanAttack).Sum(m => m.Attack);
                if (taunts.Count == 0 && totalAttack >= enemy.Health)
                {
                    _engine.Attack(minion.Id, enemy.Id);
                    await Task.Delay(600);
                    continue;
                }

                if (taunts.Count > 0)
                {
                    var safeTrade = taunts.FirstOrDefault(t => minion.Attack >= t.Health && minion.Health > t.Attack);
                    if (safeTrade != null) _engine.Attack(minion.Id, safeTrade.Id);
                    else
                    {
                        var weakestTaunt = taunts.OrderBy(t => t.Health).First();
                        _engine.Attack(minion.Id, weakestTaunt.Id);
                    }
                }
                else
                {
                    var bestTrade = enemyBoard
                        .Where(m => minion.Attack >= m.Health && minion.Health > m.Attack)
                        .OrderByDescending(m => m.Attack)
                        .FirstOrDefault();

                    if (bestTrade != null) _engine.Attack(minion.Id, bestTrade.Id);
                    else _engine.Attack(minion.Id, enemy.Id);
                }
                await Task.Delay(600);
            }

            if (!_engine.State.IsGameOver)
            {
                _engine.EndTurn();
                _selectedAttackerId = null;
                SendStateToClient();
            }
        }

        private int _myHealth; public int MyHealth { get { return _myHealth; } set { _myHealth = value; OnPropertyChanged(); } }
        private int _enemyHealth; public int EnemyHealth { get { return _enemyHealth; } set { _enemyHealth = value; OnPropertyChanged(); } }
        private string _myMana; public string MyMana { get { return _myMana; } set { _myMana = value; OnPropertyChanged(); } }
        private string _enemyMana; public string EnemyMana { get { return _enemyMana; } set { _enemyMana = value; OnPropertyChanged(); } }
        private int _myDeck; public int MyDeck { get { return _myDeck; } set { _myDeck = value; OnPropertyChanged(); } }
        private int _enemyDeck; public int EnemyDeck { get { return _enemyDeck; } set { _enemyDeck = value; OnPropertyChanged(); } }
        private string _statusText; public string StatusText { get { return _statusText; } set { _statusText = value; OnPropertyChanged(); } }
        private bool _isGameOver; public bool IsGameOver { get { return _isGameOver; } set { _isGameOver = value; OnPropertyChanged(); } }
        private string _winnerMessage; public string WinnerMessage { get { return _winnerMessage; } set { _winnerMessage = value; OnPropertyChanged(); } }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string name = null) { if (PropertyChanged != null) PropertyChanged(this, new PropertyChangedEventArgs(name)); }
    }
}