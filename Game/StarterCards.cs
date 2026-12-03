using System.Collections.Generic;

namespace GameWPF.Game
{
    public static class StarterCards
    {
        public static IEnumerable<CardDefinition> CreateStarterDeck()
        {
            var list = new List<CardDefinition>();

            for (int i = 0; i < 8; i++)
                list.Add(new CardDefinition { Id = "minion_wolf", Name = "Wolf", Cost = 1, Type = CardType.Minion, Attack = 1, Health = 2 });
            for (int i = 0; i < 6; i++)
                list.Add(new CardDefinition { Id = "minion_guard", Name = "Guard", Cost = 2, Type = CardType.Minion, Attack = 2, Health = 3 });
            for (int i = 0; i < 4; i++)
                list.Add(new CardDefinition { Id = "minion_bear", Name = "Bear", Cost = 3, Type = CardType.Minion, Attack = 3, Health = 4 });
            for (int i = 0; i < 2; i++)
                list.Add(new CardDefinition { Id = "minion_dragon", Name = "Dragon", Cost = 6, Type = CardType.Minion, Attack = 6, Health = 6 });
            for (int i = 0; i < 4; i++)
                list.Add(new CardDefinition { Id = "spell_fireball", Name = "Fireball", Cost = 2, Type = CardType.Spell, Attack = 3, Health = 0 });

            return list;
        }
    }
}