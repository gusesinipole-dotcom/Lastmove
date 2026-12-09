using System;

namespace GameWPF.Game
{
    [Serializable]
    public class Minion
    {
        public Guid Id { get; private set; }
        public CardDefinition Definition { get; private set; }
        public int Attack { get; private set; }
        public int Health { get; private set; }
        public int MaxHealth { get; private set; }
        public bool CanAttack { get; set; }
        public bool JustSummoned { get; set; }
        public bool HasTaunt { get; set; }

        public bool IsDead { get { return Health <= 0; } }

        public Minion(CardDefinition def, int bonusAttack = 0, int bonusHealth = 0)
        {
            Id = Guid.NewGuid();
            Definition = def;
            Attack = def.Attack + bonusAttack;
            Health = def.Health + bonusHealth;
            MaxHealth = def.Health + bonusHealth;
            HasTaunt = def.HasTaunt;
        }

        public void TakeDamage(int amount)
        {
            if (amount <= 0) return;
            Health -= amount;
        }
    }
}