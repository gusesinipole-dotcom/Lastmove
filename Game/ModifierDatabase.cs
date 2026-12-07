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
                // 1
                new GameModifier("Хрустальный череп", "У героев по 15 HP. Один неверный ход — и ты труп.",
                    delegate(PlayerState p1, PlayerState p2) { p1.Health = 15; p1.MaxHealth = 15; p2.Health = 15; p2.MaxHealth = 15; }),

                // 2
                new GameModifier("Магический перегруз", "Оба игрока начинают с 10 маны (максимум).",
                    delegate(PlayerState p1, PlayerState p2) { p1.MaxMana = 10; p1.Mana = 10; p2.MaxMana = 10; p2.Mana = 10; }),

                // 3
                new GameModifier("Кровь Титанов", "У героев по 50 HP. Битва будет долгой и изнурительной.",
                    delegate(PlayerState p1, PlayerState p2) { p1.Health = 50; p1.MaxHealth = 50; p2.Health = 50; p2.MaxHealth = 50; }),

                // 4
                new GameModifier("Бойцовский клуб", "У героев по 10 HP. Игра на один-два удара.",
                    delegate(PlayerState p1, PlayerState p2) { p1.Health = 10; p1.MaxHealth = 10; p2.Health = 10; p2.MaxHealth = 10; }),

                // 5
                new GameModifier("Синергия маны", "Оба игрока начинают игру с 5 маны.",
                    delegate(PlayerState p1, PlayerState p2) { p1.MaxMana = 5; p1.Mana = 5; p2.MaxMana = 5; p2.Mana = 5; }),

                // 6
                new GameModifier("Скованная магия", "У героев по 40 HP, но лимит маны — 6.",
                    delegate(PlayerState p1, PlayerState p2) { p1.Health = 40; p1.MaxHealth = 40; p2.Health = 40; p2.MaxHealth = 40; p1.MaxMana = 6; p2.MaxMana = 6; }),

                // 7
                new GameModifier("Бесконечная осада", "У героев по 60 HP. Обычная игра, но здоровья очень много.",
                    delegate(PlayerState p1, PlayerState p2) { p1.Health = 60; p1.MaxHealth = 60; p2.Health = 60; p2.MaxHealth = 60; }),

                // 8
                new GameModifier("Ученики чародея", "У героев по 25 HP, стартовая мана — 4.",
                    delegate(PlayerState p1, PlayerState p2) { p1.Health = 25; p1.MaxHealth = 25; p2.Health = 25; p2.MaxHealth = 25; p1.MaxMana = 4; p1.Mana = 4; p2.MaxMana = 4; p2.Mana = 4; }),

                // 9
                new GameModifier("Последний вздох", "У героев по 15 HP, но стартовая мана — 6.",
                    delegate(PlayerState p1, PlayerState p2) { p1.Health = 15; p1.MaxHealth = 15; p2.Health = 15; p2.MaxHealth = 15; p1.MaxMana = 6; p1.Mana = 6; p2.MaxMana = 6; p2.Mana = 6; }),

                // 10. СЛУЧАЙНОСТЬ
                new GameModifier("Колесо фортуны", "У каждого игрока случайное количество HP (от 15 до 50). Шансы не равны!",
                    delegate(PlayerState p1, PlayerState p2) {
                        Random rnd = new Random();
                        int hp1 = rnd.Next(15, 51);
                        int hp2 = rnd.Next(15, 51);
                        p1.Health = hp1; p1.MaxHealth = hp1;
                        p2.Health = hp2; p2.MaxHealth = hp2;
                    }),

                // 11
                new GameModifier("Палец на курке", "У героев по 1 HP, но у каждого 10 маны. Кто ударит первым — тот и победил.",
                    delegate(PlayerState p1, PlayerState p2) { p1.Health = 1; p1.MaxHealth = 1; p2.Health = 1; p2.MaxHealth = 1; p1.MaxMana = 10; p1.Mana = 10; p2.MaxMana = 10; p2.Mana = 10; }),

                // 12
                new GameModifier("Мясорубка", "У героев по 100 HP. Настоящая проверка на выносливость.",
                    delegate(PlayerState p1, PlayerState p2) { p1.Health = 100; p1.MaxHealth = 100; p2.Health = 100; p2.MaxHealth = 100; }),

                // 13
                new GameModifier("Голодные игры", "У героев по 40 HP, но стартовая мана всего 2. Придется экономить.",
                    delegate(PlayerState p1, PlayerState p2) { p1.Health = 40; p1.MaxHealth = 40; p2.Health = 40; p2.MaxHealth = 40; p1.MaxMana = 2; p1.Mana = 2; p2.MaxMana = 2; p2.Mana = 2; }),

                // 14
                new GameModifier("Магический вакуум", "У героев по 30 HP, мана не может подняться выше 4.",
                    delegate(PlayerState p1, PlayerState p2) { p1.Health = 30; p1.MaxHealth = 30; p2.Health = 30; p2.MaxHealth = 30; p1.MaxMana = 4; p2.MaxMana = 4; }),

                // 15
                new GameModifier("Берсерк", "У героев по 15 HP, но мана на максимуме (10).",
                    delegate(PlayerState p1, PlayerState p2) { p1.Health = 15; p1.MaxHealth = 15; p2.Health = 15; p2.MaxHealth = 15; p1.MaxMana = 10; p1.Mana = 10; p2.MaxMana = 10; p2.Mana = 10; }),

                // 16
                new GameModifier("Аванпост", "У героев по 50 HP, но у каждого есть 5 стартовой маны.",
                    delegate(PlayerState p1, PlayerState p2) { p1.Health = 50; p1.MaxHealth = 50; p2.Health = 50; p2.MaxHealth = 50; p1.MaxMana = 5; p1.Mana = 5; p2.MaxMana = 5; p2.Mana = 5; }),

                // 17
                new GameModifier("Золотая середина", "У героев по 35 HP, а максимальная мана — 8.",
                    delegate(PlayerState p1, PlayerState p2) { p1.Health = 35; p1.MaxHealth = 35; p2.Health = 35; p2.MaxHealth = 35; p1.MaxMana = 8; p2.MaxMana = 8; }),

                // 18
                new GameModifier("Смертельный удар", "У героев по 20 HP, но старт с 10 маны.",
                    delegate(PlayerState p1, PlayerState p2) { p1.Health = 20; p1.MaxHealth = 20; p2.Health = 20; p2.MaxHealth = 20; p1.MaxMana = 10; p1.Mana = 10; p2.MaxMana = 10; p2.Mana = 10; }),

                // 19
                new GameModifier("Узкие рамки", "У героев по 12 HP, но стартовая мана — 3.",
                    delegate(PlayerState p1, PlayerState p2) { p1.Health = 12; p1.MaxHealth = 12; p2.Health = 12; p2.MaxHealth = 12; p1.MaxMana = 3; p1.Mana = 3; p2.MaxMana = 3; p2.Mana = 3; }),

                // 20
                new GameModifier("Просветление", "У героев по 30 HP, но мана с самого начала 8.",
                    delegate(PlayerState p1, PlayerState p2) { p1.Health = 30; p1.MaxHealth = 30; p2.Health = 30; p2.MaxHealth = 30; p1.MaxMana = 8; p1.Mana = 8; p2.MaxMana = 8; p2.Mana = 8; })
            };
        }
    }
}