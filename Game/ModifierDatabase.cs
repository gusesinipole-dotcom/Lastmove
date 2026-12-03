using System;
using System.Collections.Generic;

namespace GameWPF.Game
{
    public static class ModifierDatabase
    {
        public static List<GameModifier> GetAll()
        {
            return new List<GameModifier>
            {
                new GameModifier("Стеклянная пушка", "У героев по 15 HP, игра идет очень быстро",
                    delegate(PlayerState p1, PlayerState p2) { p1.Health = 15; p2.Health = 15; }),

                new GameModifier("Мана-шторм", "Максимальная мана удвоена (20), у героев по 20 HP",
                    delegate(PlayerState p1, PlayerState p2) { p1.MaxMana = 20; p1.Mana = 20; p2.MaxMana = 20; p2.Mana = 20; p1.Health = 20; p2.Health = 20; }),

                new GameModifier("Колоссы", "У героев по 50 HP, битва будет долгой",
                    delegate(PlayerState p1, PlayerState p2) { p1.Health = 50; p2.Health = 50; }),

                new GameModifier("Кровавая баня", "У героев по 10 HP",
                    delegate(PlayerState p1, PlayerState p2) { p1.Health = 10; p2.Health = 10; }),

                new GameModifier("Быстрый старт", "Оба игрока начинают с 3 маны",
                    delegate(PlayerState p1, PlayerState p2) { p1.MaxMana = 3; p1.Mana = 3; p2.MaxMana = 3; p2.Mana = 3; }),

                new GameModifier("Титаны", "У героев по 40 HP, а максимальная мана не превышает 5",
                    delegate(PlayerState p1, PlayerState p2) { p1.Health = 40; p2.Health = 40; p1.MaxMana = 5; p2.MaxMana = 5; }),

                new GameModifier("Безграничная мана", "У героев по 30 HP, но мана дается сразу вся (10)",
                    delegate(PlayerState p1, PlayerState p2) { p1.MaxMana = 10; p1.Mana = 10; p2.MaxMana = 10; p2.Mana = 10; }),

                new GameModifier("Долгий бой", "У героев по 60 HP",
                    delegate(PlayerState p1, PlayerState p2) { p1.Health = 60; p2.Health = 60; }),

                new GameModifier("Маг", "У героев по 25 HP, но старт с 4 маны",
                    delegate(PlayerState p1, PlayerState p2) { p1.Health = 25; p2.Health = 25; p1.MaxMana = 4; p1.Mana = 4; p2.MaxMana = 4; p2.Mana = 4; }),

                new GameModifier("Агония", "У героев по 15 HP, но мана стартует с 5",
                    delegate(PlayerState p1, PlayerState p2) { p1.Health = 15; p2.Health = 15; p1.MaxMana = 5; p1.Mana = 5; p2.MaxMana = 5; p2.Mana = 5; }),

                new GameModifier("Осада", "У героев по 35 HP, мана растет медленнее (максимум 8)",
                    delegate(PlayerState p1, PlayerState p2) { p1.Health = 35; p2.Health = 35; p1.MaxMana = 8; p2.MaxMana = 8; }),

                new GameModifier("Хаос", "Случайные HP от 20 до 40 у обоих игроков",
                    delegate(PlayerState p1, PlayerState p2) {
                        Random rnd = new Random();
                        int hp = rnd.Next(20, 41);
                        p1.Health = hp;
                        p2.Health = hp;
                    })
            };
        }
    }
}