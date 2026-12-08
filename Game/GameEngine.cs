using System;
using System.Collections.Generic;
using System.Linq;

namespace GameWPF.Game
{
    public class GameEngine
    {
        public GameState State { get; private set; }

        public event Action StateChanged;
        public event Action<Minion> MinionDied;
        public event Action<PlayerState, CardInstance> CardDrawn;
        public event Action<PlayerState> CardBurned;
        public event Action<PlayerState> DeckEmpty;

        public GameEngine(List<GameModifier> modifiers, HeroDefinition p1Hero, HeroDefinition p2Hero)
        {
            State = new GameState(
                new PlayerState("Ты", new Deck(StarterCards.CreateStarterDeck()), p1Hero),
                new PlayerState("Бот", new Deck(StarterCards.CreateStarterDeck()), p2Hero));

            if (modifiers != null)
            {
                foreach (var mod in modifiers)
                {
                    mod.Apply(State.Player1, State.Player2);
                }
            }
        }

        public void StartGame()
        {
            State.Player1.Deck.Shuffle();
            State.Player2.Deck.Shuffle();

            // ИЗМЕНЕНО: Теперь раздаем по 1 карте в начале (было 3)
            for (int i = 0; i < 1 + State.Player1.Hero.ExtraCards; i++) DrawFor(State.Player1);

            // Бот (второй игрок) получает 1 карту + 1 компенсацию за то, что ходит вторым
            for (int i = 0; i < 1 + State.Player2.Hero.ExtraCards; i++) DrawFor(State.Player2);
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
                player.Board.Add(new Minion(def, player.Hero.MinionAttackBonus, player.Hero.MinionHealthBonus)
                {
                    CanAttack = false,
                    JustSummoned = true
                });
            }
            else
            {
                ApplySpell(player, def);
            }

            CheckDeaths();
            CheckWinCondition();
            RaiseChanged();
            return true;
        }

        private void ApplySpell(PlayerState caster, CardDefinition def)
        {
            var opponent = State.OtherThan(caster);
            var random = new Random();

            int amount = def.Attack;
            if (!def.IsHealing) amount += caster.Hero.BonusSpellDamage;

            if (def.IsHealing)
            {
                caster.Heal(amount);
                return;
            }

            var tauntTargets = opponent.Board.Where(m => m.HasTaunt).ToList();

            if (def.SpellTargets == 1)
            {
                if (tauntTargets.Count > 0)
                    tauntTargets[0].TakeDamage(amount);
                else
                    opponent.TakeDamage(amount);
            }
            else if (def.SpellTargets == 3)
            {
                var targets = new List<object>();
                targets.AddRange(tauntTargets);
                var others = opponent.Board.Where(m => !m.HasTaunt).Cast<object>().ToList();
                others.Add(opponent);
                targets.AddRange(others.OrderBy(x => random.Next()).ToList());

                foreach (var target in targets.Take(3))
                {
                    if (target is Minion m) m.TakeDamage(amount);
                    else if (target is PlayerState p) p.TakeDamage(amount);
                }
            }
            else if (def.SpellTargets == 7)
            {
                opponent.TakeDamage(amount);
                foreach (var m in opponent.Board) m.TakeDamage(amount);
            }
        }

        public bool Attack(Guid attackerId, Guid targetId)
        {
            if (State.IsGameOver) return false;
            var player = State.CurrentPlayer;
            var opponent = State.Opponent;

            var attacker = player.Board.FirstOrDefault(m => m.Id == attackerId);
            if (attacker == null || !attacker.CanAttack || attacker.JustSummoned) return false;

            var tauntMinions = opponent.Board.Where(m => m.HasTaunt).ToList();
            if (tauntMinions.Count > 0)
            {
                if (targetId == opponent.Id) return false;
                var tauntTarget = tauntMinions.FirstOrDefault(m => m.Id == targetId);
                if (tauntTarget == null) return false;

                attacker.TakeDamage(tauntTarget.Attack);
                tauntTarget.TakeDamage(attacker.Attack);
            }
            else
            {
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

            // Добор карт (с учетом бонусов героя)
            for (int i = 0; i <= State.CurrentPlayer.Hero.ExtraDrawPerTurn; i++)
            {
                DrawFor(State.CurrentPlayer);
            }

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