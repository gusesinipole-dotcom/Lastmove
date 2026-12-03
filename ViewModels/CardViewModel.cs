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

        public CardViewModel(CardInstance card)
        {
            Card = card;
        }
    }
}