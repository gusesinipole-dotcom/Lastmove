using System;

namespace GameWPF.Game
{
    public enum CardType { Minion, Spell }

    public class CardDefinition
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public int Cost { get; set; }
        public CardType Type { get; set; }
        public int Attack { get; set; }
        public int Health { get; set; }
        public string Text { get; set; }

        public bool HasTaunt { get; set; }
        public int SpellTargets { get; set; }
        public bool IsHealing { get; set; } // НОВОЕ: если true, то лечит, а не бьет

        public CardDefinition()
        {
            Id = Guid.NewGuid().ToString();
            Name = "Card";
            Text = "";
            SpellTargets = 1;
            IsHealing = false;
        }
    }
}