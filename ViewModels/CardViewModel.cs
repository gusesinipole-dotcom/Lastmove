using GameWPF.Game;

namespace GameWPF.ViewModels
{
    public class CardViewModel
    {
        public CardInstance Card { get; private set; }
        public string Name { get { return Card.Definition.Name; } }
        public int Cost { get { return Card.Definition.Cost; } }
        public int Attack { get { return Card.Definition.Attack; } }
        public int Health { get { return Card.Definition.Health; } }
        public bool IsPlayable { get; set; }
        public string Description { get { return Card.Definition.Text; } }

        // Новые свойства для отображения
        public bool IsHealing { get { return Card.Definition.IsHealing; } }
        public string StatIcon { get { return Card.Definition.IsHealing ? "💚 " : "⚔ "; } }
        public string StatColor { get { return Card.Definition.IsHealing ? "#6BFF6B" : "#FF6B6B"; } }

        public CardViewModel(CardInstance card)
        {
            Card = card;
        }
    }
}