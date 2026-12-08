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
        public int ManaCap { get; set; } // НОВОЕ: лимит, выше которого мана не растет

        public Deck Deck { get; private set; }
        public Hand Hand { get; private set; }
        public List<Minion> Board { get; private set; }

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
            ManaCap = 10; // По умолчанию мана растет до 10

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
            // На первом ходу мы просто применяем лимит (ManaCap), но НЕ прибавляем ману от героя
            if (IsFirstTurn)
            {
                IsFirstTurn = false;
                MaxMana = Math.Min(MaxMana, ManaCap);
                Mana = Math.Min(Mana, ManaCap);
            }
            else
            {
                // На последующих ходах мана растет, но строго упирается в ManaCap
                MaxMana = Math.Min(MaxMana + Hero.ManaGrowth, ManaCap);
                Mana = Math.Min(Mana + Hero.ManaGrowth, ManaCap);
            }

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