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
                new GameModifier("Стеклянная пушка", "У героев по 15 HP. Один неверный ход — и ты труп.", delegate(PlayerState p1, PlayerState p2) { p1.Health = 15; p1.MaxHealth = 15; p2.Health = 15; p2.MaxHealth = 15; }),
                new GameModifier("Мана-шторм", "Оба игрока начинают с 10 маны (максимум).", delegate(PlayerState p1, PlayerState p2) { p1.MaxMana = 10; p1.Mana = 10; p2.MaxMana = 10; p2.Mana = 10; }),
                new GameModifier("Колоссы", "У героев по 50 HP. Битва будет долгой.", delegate(PlayerState p1, PlayerState p2) { p1.Health = 50; p1.MaxHealth = 50; p2.Health = 50; p2.MaxHealth = 50; }),
                new GameModifier("Кровавая баня", "У героев по 10 HP.", delegate(PlayerState p1, PlayerState p2) { p1.Health = 10; p1.MaxHealth = 10; p2.Health = 10; p2.MaxHealth = 10; }),
                new GameModifier("Быстрый старт", "Оба игрока начинают игру с 5 маны.", delegate(PlayerState p1, PlayerState p2) { p1.MaxMana = 5; p1.Mana = 5; p2.MaxMana = 5; p2.Mana = 5; }),
                new GameModifier("Титаны", "У героев по 40 HP, но лимит маны — 6.", delegate(PlayerState p1, PlayerState p2) { p1.Health = 40; p1.MaxHealth = 40; p2.Health = 40; p2.MaxHealth = 40; p1.MaxMana = 6; p2.MaxMana = 6; }),
                new GameModifier("Долгий бой", "У героев по 60 HP.", delegate(PlayerState p1, PlayerState p2) { p1.Health = 60; p1.MaxHealth = 60; p2.Health = 60; p2.MaxHealth = 60; }),
                new GameModifier("Маг", "У героев по 25 HP, стартовая мана — 4.", delegate(PlayerState p1, PlayerState p2) { p1.Health = 25; p1.MaxHealth = 25; p2.Health = 25; p2.MaxHealth = 25; p1.MaxMana = 4; p1.Mana = 4; p2.MaxMana = 4; p2.Mana = 4; }),
                new GameModifier("Агония", "У героев по 15 HP, но стартовая мана — 6.", delegate(PlayerState p1, PlayerState p2) { p1.Health = 15; p1.MaxHealth = 15; p2.Health = 15; p2.MaxHealth = 15; p1.MaxMana = 6; p1.Mana = 6; p2.MaxMana = 6; p2.Mana = 6; }),
                new GameModifier("Хаос", "Случайное количество HP у обоих игроков (от 20 до 40).", delegate(PlayerState p1, PlayerState p2) { Random rnd = new Random(); int hp = rnd.Next(20, 41); p1.Health = hp; p1.MaxHealth = hp; p2.Health = hp; p2.MaxHealth = hp; }),
                new GameModifier("Дуэль", "У героев по 1 HP, но у каждого 10 маны.", delegate(PlayerState p1, PlayerState p2) { p1.Health = 1; p1.MaxHealth = 1; p2.Health = 1; p2.MaxHealth = 1; p1.MaxMana = 10; p1.Mana = 10; p2.MaxMana = 10; p2.Mana = 10; }),
                new GameModifier("Неубиваемые", "У героев по 100 HP. Проверка на выносливость.", delegate(PlayerState p1, PlayerState p2) { p1.Health = 100; p1.MaxHealth = 100; p2.Health = 100; p2.MaxHealth = 100; }),
                new GameModifier("Гладиаторы", "У героев по 40 HP, но стартовая мана всего 2.", delegate(PlayerState p1, PlayerState p2) { p1.Health = 40; p1.MaxHealth = 40; p2.Health = 40; p2.MaxHealth = 40; p1.MaxMana = 2; p1.Mana = 2; p2.MaxMana = 2; p2.Mana = 2; }),
                new GameModifier("Тяжелая броня", "У героев по 30 HP, мана не может подняться выше 4.", delegate(PlayerState p1, PlayerState p2) { p1.Health = 30; p1.MaxHealth = 30; p2.Health = 30; p2.MaxHealth = 30; p1.MaxMana = 4; p2.MaxMana = 4; }),
                new GameModifier("Берсерки", "У героев по 15 HP, но мана на максимуме (10).", delegate(PlayerState p1, PlayerState p2) { p1.Health = 15; p1.MaxHealth = 15; p2.Health = 15; p2.MaxHealth = 15; p1.MaxMana = 10; p1.Mana = 10; p2.MaxMana = 10; p2.Mana = 10; }),
                new GameModifier("Выживание", "У героев по 50 HP, старт с 5 маны.", delegate(PlayerState p1, PlayerState p2) { p1.Health = 50; p1.MaxHealth = 50; p2.Health = 50; p2.MaxHealth = 50; p1.MaxMana = 5; p1.Mana = 5; p2.MaxMana = 5; p2.Mana = 5; }),
                new GameModifier("Стандарт Плюс", "У героев по 35 HP, а лимит маны — 8.", delegate(PlayerState p1, PlayerState p2) { p1.Health = 35; p1.MaxHealth = 35; p2.Health = 35; p2.MaxHealth = 35; p1.MaxMana = 8; p2.MaxMana = 8; }),
                new GameModifier("Хрупкий мир", "У героев по 20 HP, но старт с 10 маны.", delegate(PlayerState p1, PlayerState p2) { p1.Health = 20; p1.MaxHealth = 20; p2.Health = 20; p2.MaxHealth = 20; p1.MaxMana = 10; p1.Mana = 10; p2.MaxMana = 10; p2.Mana = 10; }),
                new GameModifier("Смертельный яд", "У героев по 12 HP, но стартовая мана — 3.", delegate(PlayerState p1, PlayerState p2) { p1.Health = 12; p1.MaxHealth = 12; p2.Health = 12; p2.MaxHealth = 12; p1.MaxMana = 3; p1.Mana = 3; p2.MaxMana = 3; p2.Mana = 3; }),
                new GameModifier("Архимаг", "У героев по 30 HP, но мана с самого начала 8.", delegate(PlayerState p1, PlayerState p2) { p1.Health = 30; p1.MaxHealth = 30; p2.Health = 30; p2.MaxHealth = 30; p1.MaxMana = 8; p1.Mana = 8; p2.MaxMana = 8; p2.Mana = 8; })
            };
        }
    }
}