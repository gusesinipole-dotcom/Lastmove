using System.Collections.Generic;

namespace GameWPF.Game
{
    public static class StarterCards
    {
        public static IEnumerable<CardDefinition> CreateStarterDeck()
        {
            var list = new List<CardDefinition>();

            // ================= СУЩЕСТВА (MINIONS) =================

            // Атакующие
            list.Add(new CardDefinition { Id = "m_wolf", Name = "Лесной Волк", Cost = 1, Type = CardType.Minion, Attack = 1, Health = 2, Text = "Атакующий" });
            list.Add(new CardDefinition { Id = "m_guard", Name = "Стражник", Cost = 2, Type = CardType.Minion, Attack = 2, Health = 3, Text = "Атакующий" });
            list.Add(new CardDefinition { Id = "m_ooze", Name = "Слизень", Cost = 2, Type = CardType.Minion, Attack = 3, Health = 2, Text = "Атакующий" });
            list.Add(new CardDefinition { Id = "m_bear", Name = "Бурый Медведь", Cost = 3, Type = CardType.Minion, Attack = 3, Health = 4, Text = "Атакующий" });
            list.Add(new CardDefinition { Id = "m_knight", Name = "Рыцарь", Cost = 3, Type = CardType.Minion, Attack = 4, Health = 3, Text = "Атакующий" });
            list.Add(new CardDefinition { Id = "m_yeti", Name = "Йети", Cost = 4, Type = CardType.Minion, Attack = 4, Health = 5, Text = "Атакующий" });
            list.Add(new CardDefinition { Id = "m_ogre", Name = "Огр", Cost = 4, Type = CardType.Minion, Attack = 5, Health = 4, Text = "Атакующий" });
            list.Add(new CardDefinition { Id = "m_drake", Name = "Дракончик", Cost = 5, Type = CardType.Minion, Attack = 5, Health = 5, Text = "Атакующий" });
            list.Add(new CardDefinition { Id = "m_dragon", Name = "Взрослый Дракон", Cost = 6, Type = CardType.Minion, Attack = 6, Health = 6, Text = "Атакующий" });
            list.Add(new CardDefinition { Id = "m_deathwing", Name = "Смертокрыл", Cost = 9, Type = CardType.Minion, Attack = 12, Health = 12, Text = "Атакующий" });

            // Провокация
            list.Add(new CardDefinition { Id = "m_shield", Name = "Щитоносец", Cost = 1, Type = CardType.Minion, Attack = 0, Health = 4, HasTaunt = true, Text = "Провокация" });
            list.Add(new CardDefinition { Id = "m_taunt2", Name = "Стена щитов", Cost = 2, Type = CardType.Minion, Attack = 1, Health = 5, HasTaunt = true, Text = "Провокация" });
            list.Add(new CardDefinition { Id = "m_ironfur", Name = "Железношкурый", Cost = 3, Type = CardType.Minion, Attack = 2, Health = 5, HasTaunt = true, Text = "Провокация" });
            list.Add(new CardDefinition { Id = "m_taunt5", Name = "Древний Страж", Cost = 5, Type = CardType.Minion, Attack = 4, Health = 8, HasTaunt = true, Text = "Провокация" });


            // ================= ЗАКЛИНАНИЯ (SPELLS) =================

            // Спел
            list.Add(new CardDefinition { Id = "s_fireball", Name = "Огненный шар", Cost = 2, Type = CardType.Spell, Attack = 3, Text = "Заклинание. Наносит 3 урона герою врага." });
            list.Add(new CardDefinition { Id = "s_pyroblast", Name = "Пиробласт", Cost = 6, Type = CardType.Spell, Attack = 10, Text = "Заклинание. Наносит 10 урона герою." });
            list.Add(new CardDefinition { Id = "s_chain", Name = "Цепная молния", Cost = 3, Type = CardType.Spell, Attack = 2, SpellTargets = 3, Text = "Заклинание. Бьет по 2 урона по 3 случайным врагам." });
            list.Add(new CardDefinition { Id = "s_hellfire", Name = "Адское пламя", Cost = 4, Type = CardType.Spell, Attack = 3, SpellTargets = 7, Text = "Заклинание. Наносит 3 урона всем существам врага и герою." });
            list.Add(new CardDefinition { Id = "s_flamestrike", Name = "Огненный шторм", Cost = 7, Type = CardType.Spell, Attack = 5, SpellTargets = 7, Text = "Заклинание. Наносит 5 урона всем существам врага и герою." });

            // Хилер
            list.Add(new CardDefinition { Id = "s_heal1", Name = "Лечебное зелье", Cost = 1, Type = CardType.Spell, Attack = 5, IsHealing = true, Text = "Зелья лечения. Восстанавливает 5 здоровья вашему герою." });
            list.Add(new CardDefinition { Id = "s_heal2", Name = "Великое исцеление", Cost = 3, Type = CardType.Spell, Attack = 10, IsHealing = true, Text = "Зелья лечения. Восстанавливает 10 здоровья вашему герою." });
            list.Add(new CardDefinition { Id = "s_heal3", Name = "Массовое исцеление", Cost = 5, Type = CardType.Spell, Attack = 15, IsHealing = true, Text = "Зелья лечения. Восстанавливает 15 здоровья вашему герою." });

            return list;
        }
    }
}