using System;
using System.Collections.Generic;

namespace GameWPF.Game
{
    [Serializable]
    public class Hand
    {
        public const int MaxSize = 7;
        private List<CardInstance> _cards = new List<CardInstance>();

        public List<CardInstance> Cards { get { return _cards; } }
        public int Count { get { return _cards.Count; } }
        public bool IsFull { get { return _cards.Count >= MaxSize; } }

        public bool TryAdd(CardInstance card)
        {
            if (IsFull) return false;
            _cards.Add(card);
            return true;
        }

        public void RemoveAt(int index)
        {
            if (index < 0 || index >= _cards.Count) return;
            _cards.RemoveAt(index);
        }
    }
}