using System.Collections.Generic;

namespace GameWPF.Game
{
    public static class StarterCards
    {
        public static IEnumerable<CardDefinition> CreateStarterDeck()
        {
            var list = new List<CardDefinition>();

            // ================= СУЩЕСТВА (MINIONS) =================
            list.Add(new CardDefinition { Id = "m_wolf", Name = "Лесной Волк", Cost = 1, Type = CardType.Minion, Attack = 1, Health = 2, Text = "Обычный зверь. Дешевый и сердитый." });
            list.Add(new CardDefinition { Id = "m_shield", Name = "Щитоносец", Cost = 1, Type = CardType.Minion, Attack = 0, Health = 4, HasTaunt = true, Text = "Провокация. Враг ОБЯЗАН атаковать его первым." });
            list.Add(new CardDefinition { Id = "m_guard", Name = "Стражник", Cost = 2, Type = CardType.Minion, Attack = 2, Health = 3, Text = "Надежный боец за свою цену." });
            list.Add(new CardDefinition { Id = "m_ooze", Name = "Слизень", Cost = 2, Type = CardType.Minion, Attack = 3, Health = 2, Text = "Бьет больно, но быстро умирает." });
            list.Add(new CardDefinition { Id = "m_taunt2", Name = "Стена щитов", Cost = 2, Type = CardType.Minion, Attack = 1, Health = 5, HasTaunt = true, Text = "Провокация. Защищает вас от атак." });
            list.Add(new CardDefinition { Id = "m_bear", Name = "Бурый Медведь", Cost = 3, Type = CardType.Minion, Attack = 3, Health = 4, Text = "Сбалансированное существо." });
            list.Add(new CardDefinition { Id = "m_ironfur", Name = "Железношкурый", Cost = 3, Type = CardType.Minion, Attack = 2, Health = 5, HasTaunt = true, Text = "Провокация. Крепкий орешек." });
            list.Add(new CardDefinition { Id = "m_knight", Name = "Рыцарь", Cost = 3, Type = CardType.Minion, Attack = 4, Health = 3, Text = "Агрессивный воин." });
            list.Add(new CardDefinition { Id = "m_yeti", Name = "Йети", Cost = 4, Type = CardType.Minion, Attack = 4, Health = 5, Text = "Лучшая карта на 4 маны." });
            list.Add(new CardDefinition { Id = "m_ogre", Name = "Огр", Cost = 4, Type = CardType.Minion, Attack = 5, Health = 4, Text = "Очень сильный удар." });
            list.Add(new CardDefinition { Id = "m_drake", Name = "Дракончик", Cost = 5, Type = CardType.Minion, Attack = 5, Health = 5, Text = "Начало вашей силы." });
            list.Add(new CardDefinition { Id = "m_taunt5", Name = "Древний Страж", Cost = 5, Type = CardType.Minion, Attack = 4, Health = 8, HasTaunt = true, Text = "Провокация. Огромный запас здоровья." });
            list.Add(new CardDefinition { Id = "m_dragon", Name = "Взрослый Дракон", Cost = 6, Type = CardType.Minion, Attack = 6, Health = 6, Text = "Мощное летающее существо." });
            list.Add(new CardDefinition { Id = "m_deathwing", Name = "Смертокрыл", Cost = 9, Type = CardType.Minion, Attack = 12, Health = 12, Text = "Бог разрушения. Уничтожает всё на своем пути." });

            // ================= ЗАКЛИНАНИЯ (SPELLS) =================

            // Урон в лицо
            list.Add(new CardDefinition { Id = "s_fireball", Name = "Огненный шар", Cost = 2, Type = CardType.Spell, Attack = 3, Text = "Наносит 3 урона герою врага." });
            list.Add(new CardDefinition { Id = "s_pyroblast", Name = "Пиробласт", Cost = 6, Type = CardType.Spell, Attack = 10, Text = "Наносит 10 урона герою. Огромный урон!" });

            // Мультиурон и АоЕ
            list.Add(new CardDefinition { Id = "s_chain", Name = "Цепная молния", Cost = 3, Type = CardType.Spell, Attack = 2, SpellTargets = 3, Text = "Бьет на 2 урона по 3 СЛУЧАЙНЫМ врагам." });
            list.Add(new CardDefinition { Id = "s_hellfire", Name = "Адское пламя", Cost = 4, Type = CardType.Spell, Attack = 3, SpellTargets = 7, Text = "АоЕ. Наносит 3 урона ВСЕМ существам врага и герою." });
            list.Add(new CardDefinition { Id = "s_flamestrike", Name = "Огненный шторм", Cost = 7, Type = CardType.Spell, Attack = 5, SpellTargets = 7, Text = "АоЕ. Наносит 5 урона ВСЕМ существам врага и герою." });

            // ЗЕЛЬЯ ЛЕЧЕНИЯ
            list.Add(new CardDefinition { Id = "s_heal1", Name = "Лечебное зелье", Cost = 1, Type = CardType.Spell, Attack = 5, IsHealing = true, Text = "Восстанавливает 5 здоровья вашему герою." });
            list.Add(new CardDefinition { Id = "s_heal2", Name = "Великое исцеление", Cost = 3, Type = CardType.Spell, Attack = 10, IsHealing = true, Text = "Восстанавливает 10 здоровья вашему герою." });
            list.Add(new CardDefinition { Id = "s_heal3", Name = "Массовое исцеление", Cost = 5, Type = CardType.Spell, Attack = 15, IsHealing = true, Text = "Восстанавливает 15 здоровья вашему герою." });

            return list;
        }
    }
}