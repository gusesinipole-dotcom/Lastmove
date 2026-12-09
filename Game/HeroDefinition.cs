using System;

namespace GameWPF.Game
{
    [Serializable]
    public class HeroDefinition
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public int BaseHealth { get; set; }
        public int ExtraCards { get; set; }
        public int BonusSpellDamage { get; set; }
        public int HealPerTurn { get; set; }
        public int MinionAttackBonus { get; set; }
        public int MinionHealthBonus { get; set; }
        public int ManaGrowth { get; set; }
        public int ExtraDrawPerTurn { get; set; }
        public int StartingMana { get; set; }

        public HeroDefinition(string name, string desc, int hp, int extraCards = 0, int bonusSpell = 0,
            int heal = 0, int minionAtk = 0, int minionHp = 0, int manaGrowth = 2, int extraDraw = 0, int startMana = 0)
        {
            Name = name;
            Description = desc;
            BaseHealth = hp;
            ExtraCards = extraCards;
            BonusSpellDamage = bonusSpell;
            HealPerTurn = heal;
            MinionAttackBonus = minionAtk;
            MinionHealthBonus = minionHp;
            ManaGrowth = manaGrowth;
            ExtraDrawPerTurn = extraDraw;
            StartingMana = startMana;
        }
    }
}