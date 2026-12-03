using System;
using System.Collections.Generic;
using System.Linq;

namespace GameWPF.Game
{
    public class GameEngine
    {
        public GameState State { get; private set; }
        public List<GameModifier> ActiveModifiers { get; private set; }

        public event Action StateChanged;
        public event Action<Minion> MinionDied;
        public event Action<PlayerState, CardInstance> CardDrawn;
        public event Action<PlayerState> CardBurned;
        public event Action<PlayerState> DeckEmpty;

        // НОВОЕ: передаем модификаторы в конструктор
        public GameEngine(List<GameModifier> modifiers = null)
        {
            ActiveModifiers = modifiers ?? new List<GameModifier>();

            State = new GameState(
                new PlayerState("Ты", new Deck(StarterCards.CreateStarterDeck())),
                new PlayerState("Бот", new Deck(StarterCards.CreateStarterDeck())));
        }

        public void StartGame()
        {
            // НОВОЕ: применяем модификаторы к игрокам
            foreach (var mod in ActiveModifiers)
            {
                mod.Apply(State.Player1, State.Player2);
            }

            State.Player1.Deck.Shuffle();
            State.Player2.Deck.Shuffle();

            for (int i = 0; i < 3; i++) DrawFor(State.Player1);
            for (int i = 0; i < 3; i++) DrawFor(State.Player2);
            DrawFor(State.Player2);

            State.CurrentPlayer.StartTurn();
            RaiseChanged();
        }

        private void DrawFor(PlayerState p)
        {
            if (p.Deck.Count == 0) { if (DeckEmpty != null) DeckEmpty(p); return; }
            var card = p.DrawCard();
            if (card != null) { if (CardDrawn != null) CardDrawn(p, card); }
            else { if (CardBurned != null) CardBurned(p); }
        }

        public bool PlayCard(int handIndex)
        {
            if (State.IsGameOver) return false;
            var player = State.CurrentPlayer;
            if (handIndex < 0 || handIndex >= player.Hand.Count) return false;

            var card = player.Hand.Cards[handIndex];
            var def = card.Definition;

            if (!player.CanPlay(def)) return false;
            if (def.Type == CardType.Minion && player.Board.Count >= 7) return false;

            player.Hand.RemoveAt(handIndex);
            player.SpendMana(def.Cost);

            if (def.Type == CardType.Minion)
            {
                player.Board.Add(new Minion(def) { CanAttack = false, JustSummoned = true });
            }
            else
            {
                var opponent = State.OtherThan(player);
                opponent.TakeDamage(def.Attack);
            }

            CheckDeaths();
            CheckWinCondition();
            RaiseChanged();
            return true;
        }

        public bool Attack(Guid attackerId, Guid targetId)
        {
            if (State.IsGameOver) return false;
            var player = State.CurrentPlayer;
            var opponent = State.Opponent;

            var attacker = player.Board.FirstOrDefault(m => m.Id == attackerId);
            if (attacker == null || !attacker.CanAttack || attacker.JustSummoned) return false;

            if (targetId == opponent.Id)
            {
                opponent.TakeDamage(attacker.Attack);
            }
            else
            {
                var target = opponent.Board.FirstOrDefault(m => m.Id == targetId);
                if (target == null) return false;
                attacker.TakeDamage(target.Attack);
                target.TakeDamage(attacker.Attack);
            }

            attacker.CanAttack = false;
            CheckDeaths();
            CheckWinCondition();
            RaiseChanged();
            return true;
        }

        public void EndTurn()
        {
            if (State.IsGameOver) return;
            State.CurrentPlayer.EndTurn();
            State.SwitchPlayer();
            State.CurrentPlayer.StartTurn();
            DrawFor(State.CurrentPlayer);
            RaiseChanged();
        }

        private void CheckDeaths()
        {
            var players = new[] { State.Player1, State.Player2 };
            foreach (var p in players)
            {
                var dead = p.Board.Where(m => m.IsDead).ToList();
                foreach (var m in dead)
                {
                    p.Board.Remove(m);
                    if (MinionDied != null) MinionDied(m);
                }
            }
        }

        private void CheckWinCondition()
        {
            if (State.Player1.IsDead) State.EndGame(State.Player2);
            else if (State.Player2.IsDead) State.EndGame(State.Player1);
        }

        private void RaiseChanged()
        {
            if (StateChanged != null) StateChanged();
        }
    }
}