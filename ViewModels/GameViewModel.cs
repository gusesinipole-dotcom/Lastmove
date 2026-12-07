using GameWPF.Game;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace GameWPF.ViewModels
{
    public class GameViewModel : INotifyPropertyChanged
    {
        private GameEngine _engine;
        private Guid? _selectedAttackerId;

        public ObservableCollection<CardViewModel> MyHand { get; private set; }
        public ObservableCollection<MinionViewModel> MyBoard { get; private set; }
        public ObservableCollection<MinionViewModel> EnemyBoard { get; private set; }

        public ICommand PlayCardCommand { get; private set; }
        public ICommand EndTurnCommand { get; private set; }
        public ICommand ClickMyMinionCommand { get; private set; }
        public ICommand ClickEnemyMinionCommand { get; private set; }
        public ICommand ClickEnemyHeroCommand { get; private set; }

        private PlayerState Me { get { return _engine.State.Player1; } }
        private PlayerState Opponent { get { return _engine.State.Player2; } }
        private bool IsMyTurn { get { return _engine.State.CurrentPlayer == Me; } }

        // НОВЫЕ СВОЙСТВА ДЛЯ ИНТЕРФЕЙСА
        public string MyHeroName { get { return Me.Hero.Name; } }
        public string EnemyHeroName { get { return Opponent.Hero.Name; } }
        public string ModifierText { get; private set; }

        public GameViewModel(List<GameModifier> modifiers, HeroDefinition p1Hero, HeroDefinition p2Hero)
        {
            MyHand = new ObservableCollection<CardViewModel>();
            MyBoard = new ObservableCollection<MinionViewModel>();
            EnemyBoard = new ObservableCollection<MinionViewModel>();

            _engine = new GameEngine(modifiers, p1Hero, p2Hero);
            _engine.StateChanged += OnStateChanged;

            // Сохраняем текст модификатора
            if (modifiers != null && modifiers.Count > 0)
                ModifierText = "Режим: " + modifiers[0].Name + " (" + modifiers[0].Description + ")";
            else
                ModifierText = "Режим: Стандартная игра";

            PlayCardCommand = new RelayCommand<CardViewModel>(PlayCard, _ => IsMyTurn && !_engine.State.IsGameOver);
            EndTurnCommand = new RelayCommand(EndTurn, () => IsMyTurn && !_engine.State.IsGameOver);
            ClickMyMinionCommand = new RelayCommand<MinionViewModel>(ClickMyMinion);
            ClickEnemyMinionCommand = new RelayCommand<MinionViewModel>(ClickEnemyMinion);
            ClickEnemyHeroCommand = new RelayCommand(ClickEnemyHero);

            _engine.StartGame();
            Refresh();
        }

        private void PlayCard(CardViewModel card)
        {
            if (card == null || !IsMyTurn) return;
            int index = MyHand.IndexOf(card);
            if (index < 0) return;
            _engine.PlayCard(index);
        }

        private void EndTurn()
        {
            if (!IsMyTurn) return;
            _selectedAttackerId = null;
            _engine.EndTurn();
            if (!_engine.State.IsGameOver && _engine.State.CurrentPlayer == Opponent)
                RunBotTurnAsync();
        }

        private void ClickMyMinion(MinionViewModel m)
        {
            if (m == null || !IsMyTurn) return;
            if (_selectedAttackerId == m.Minion.Id) _selectedAttackerId = null;
            else if (m.CanAttack) _selectedAttackerId = m.Minion.Id;
            Refresh();
        }

        private void ClickEnemyMinion(MinionViewModel m)
        {
            if (m == null || _selectedAttackerId == null || !IsMyTurn) return;
            _engine.Attack(_selectedAttackerId.Value, m.Minion.Id);
            _selectedAttackerId = null;
        }

        private void ClickEnemyHero()
        {
            if (_selectedAttackerId == null || !IsMyTurn) return;
            _engine.Attack(_selectedAttackerId.Value, Opponent.Id);
            _selectedAttackerId = null;
        }

        private async void RunBotTurnAsync()
        {
            await Task.Delay(700);
            var bot = _engine.State.CurrentPlayer;
            if (bot != Opponent) return;

            bool acted = true;
            while (acted && !_engine.State.IsGameOver)
            {
                acted = false;
                for (int i = 0; i < bot.Hand.Count; i++)
                {
                    if (bot.CanPlay(bot.Hand.Cards[i].Definition))
                    {
                        _engine.PlayCard(i);
                        acted = true;
                        await Task.Delay(400);
                        break;
                    }
                }
            }

            var botBoard = bot.Board.ToList();
            foreach (var minion in botBoard)
            {
                if (_engine.State.IsGameOver) break;
                if (!minion.CanAttack) continue;
                _engine.Attack(minion.Id, Me.Id);
                await Task.Delay(450);
            }

            if (!_engine.State.IsGameOver)
            {
                _engine.EndTurn();
                _selectedAttackerId = null;
            }
        }

        private void OnStateChanged()
        {
            if (Application.Current != null && Application.Current.Dispatcher != null && !Application.Current.Dispatcher.CheckAccess())
                Application.Current.Dispatcher.Invoke(Refresh);
            else
                Refresh();
        }

        private void Refresh()
        {
            MyHand.Clear();
            foreach (var c in Me.Hand.Cards)
            {
                var cvm = new CardViewModel(c);
                cvm.IsPlayable = IsMyTurn && Me.CanPlay(c.Definition);
                MyHand.Add(cvm);
            }

            MyBoard.Clear();
            foreach (var m in Me.Board)
            {
                var mvm = new MinionViewModel(m);
                mvm.IsSelected = _selectedAttackerId.HasValue && m.Id == _selectedAttackerId.Value;
                MyBoard.Add(mvm);
            }

            EnemyBoard.Clear();
            foreach (var m in Opponent.Board)
            {
                EnemyBoard.Add(new MinionViewModel(m));
            }

            MyHealth = Me.Health;
            MyMana = Me.Mana + "/" + Me.MaxMana;
            MyDeck = Me.Deck.Count;

            EnemyHealth = Opponent.Health;
            EnemyMana = Opponent.Mana + "/" + Opponent.MaxMana;
            EnemyDeck = Opponent.Deck.Count;

            if (_engine.State.IsGameOver)
            {
                StatusText = "Игра окончена.";
                IsGameOver = true;
                if (_engine.State.Winner != null && _engine.State.Winner.Name == "Ты")
                    WinnerMessage = "ПОБЕДА!";
                else
                    WinnerMessage = "ПОРАЖЕНИЕ...";
            }
            else
            {
                StatusText = "Ход " + _engine.State.TurnNumber + " — " + _engine.State.CurrentPlayer.Name;
                IsGameOver = false;
            }

            // Обновляем имена героев (на случай если они меняются)
            OnPropertyChanged("MyHeroName");
            OnPropertyChanged("EnemyHeroName");

            OnPropertyChanged("MyHealth");
            OnPropertyChanged("MyMana");
            OnPropertyChanged("MyDeck");
            OnPropertyChanged("EnemyHealth");
            OnPropertyChanged("EnemyMana");
            OnPropertyChanged("EnemyDeck");
            OnPropertyChanged("StatusText");
        }

        private int _myHealth;
        public int MyHealth { get { return _myHealth; } set { _myHealth = value; OnPropertyChanged(); } }
        private int _enemyHealth;
        public int EnemyHealth { get { return _enemyHealth; } set { _enemyHealth = value; OnPropertyChanged(); } }
        private string _myMana;
        public string MyMana { get { return _myMana; } set { _myMana = value; OnPropertyChanged(); } }
        private string _enemyMana;
        public string EnemyMana { get { return _enemyMana; } set { _enemyMana = value; OnPropertyChanged(); } }
        private int _myDeck;
        public int MyDeck { get { return _myDeck; } set { _myDeck = value; OnPropertyChanged(); } }
        private int _enemyDeck;
        public int EnemyDeck { get { return _enemyDeck; } set { _enemyDeck = value; OnPropertyChanged(); } }
        private string _statusText;
        public string StatusText { get { return _statusText; } set { _statusText = value; OnPropertyChanged(); } }
        private bool _isGameOver;
        public bool IsGameOver { get { return _isGameOver; } set { _isGameOver = value; OnPropertyChanged(); } }
        private string _winnerMessage;
        public string WinnerMessage { get { return _winnerMessage; } set { _winnerMessage = value; OnPropertyChanged(); } }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string name = null)
        {
            if (PropertyChanged != null) PropertyChanged(this, new PropertyChangedEventArgs(name));
        }
    }
}