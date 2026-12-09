using System;
using System.Collections.Generic;
using System.Linq;

namespace GameWPF.Game
{
    [Serializable]
    public class Deck
    {
        private List<CardDefinition> _cards;
        [NonSerialized]
        private Random _random;

        public int Count { get { return _cards.Count; } }

        public Deck(IEnumerable<CardDefinition> cards, Random random = null)
        {
            _cards = cards.ToList();
            _random = random ?? new Random();
        }

        public void Shuffle()
        {
            if (_random == null) _random = new Random();
            for (int i = _cards.Count - 1; i > 0; i--)
            {
                int j = _random.Next(i + 1);
                var temp = _cards[i];
                _cards[i] = _cards[j];
                _cards[j] = temp;
            }
        }

        public CardDefinition Draw()
        {
            if (_cards.Count == 0) return null;
            var top = _cards[_cards.Count - 1];
            _cards.RemoveAt(_cards.Count - 1);
            return top;
        }
    }
}