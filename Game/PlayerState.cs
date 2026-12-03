using System;
using System.Collections.Generic;

namespace GameWPF.Game
{
    public class PlayerState
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; }

        // ОТКРЫТО ДЛЯ ИЗМЕНЕНИЙ (чтобы работали модификаторы)
        public int Health { get; set; }
        public int Mana { get; set; }
        public int MaxMana { get; set; }

        public Deck Deck { get; private set; }
        public Hand Hand { get; private set; }
        public List<Minion> Board { get; private set; }

        public bool IsDead { get { return Health <= 0; } }

        public PlayerState(string name, Deck deck)
        {
            Id = Guid.NewGuid();
            Name = name;
            Health = 30;
            MaxMana = 0;
            Mana = 0;
            Deck = deck;
            Hand = new Hand();
            Board = new List<Minion>();
        }

        public void TakeDamage(int amount)
        {
            if (amount <= 0) return;
            Health -= amount;
        }

        public void StartTurn()
        {
            MaxMana = Math.Min(MaxMana + 1, 10);
            Mana = MaxMana;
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