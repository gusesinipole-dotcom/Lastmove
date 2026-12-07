using System;
using System.Collections.Generic;

namespace GameWPF.Game
{
    public class PlayerState
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; }
        public HeroDefinition Hero { get; private set; }

        public int Health { get; set; }
        public int MaxHealth { get; set; }

        public int Mana { get; set; }
        public int MaxMana { get; set; }

        public Deck Deck { get; private set; }
        public Hand Hand { get; private set; }
        public List<Minion> Board { get; private set; }

        // НОВЫЙ ФЛАГ: проверяем, первый ли это ход
        public bool IsFirstTurn { get; set; } = true;

        public bool IsDead { get { return Health <= 0; } }

        public PlayerState(string name, Deck deck, HeroDefinition hero)
        {
            Id = Guid.NewGuid();
            Name = name;
            Hero = hero;

            Health = hero.BaseHealth;
            MaxHealth = hero.BaseHealth;

            MaxMana = hero.StartingMana;
            Mana = hero.StartingMana;

            Deck = deck;
            Hand = new Hand();
            Board = new List<Minion>();
        }

        public void TakeDamage(int amount)
        {
            if (amount <= 0) return;
            Health -= amount;
        }

        public void Heal(int amount)
        {
            if (amount <= 0 || IsDead) return;
            Health += amount;
            if (Health > MaxHealth) Health = MaxHealth;
        }

        public void StartTurn()
        {
            // Если это самый первый ход в игре, мы НЕ прибавляем ману от способности героя.
            // Мы оставляем ровно столько, сколько дал модификатор (или база героя).
            if (IsFirstTurn)
            {
                IsFirstTurn = false;
                // Просто на всякий случай ограничиваем максимумом
                MaxMana = Math.Min(MaxMana, 10);
                Mana = Math.Min(Mana, 10);
            }
            else
            {
                // Со второго хода мана растет как положено
                MaxMana = Math.Min(MaxMana + Hero.ManaGrowth, 10);
                Mana = Math.Min(Mana + Hero.ManaGrowth, 10);
            }

            // Лечение (например, Жрец лечится даже в первый ход, это нормально)
            if (Hero.HealPerTurn > 0)
            {
                Heal(Hero.HealPerTurn);
            }

            foreach (var m in Board)
            {
                m.CanAttack = true;
                m.JustSummoned = false;
            }
        }

        public void EndTurn()
        {
            foreach (var m in Board) m.CanAttack = false;
        }

        public bool CanPlay(CardDefinition def) { return Mana >= def.Cost; }
        public void SpendMana(int amount) { Mana = Math.Max(0, Mana - amount); }

        public CardInstance DrawCard()
        {
            var drawn = Deck.Draw();
            if (drawn == null) return null;
            var inst = new CardInstance(drawn);
            if (!Hand.TryAdd(inst)) return null;
            return inst;
        }
    }
}