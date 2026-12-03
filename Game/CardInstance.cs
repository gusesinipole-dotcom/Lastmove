using System;

namespace GameWPF.Game
{
    public class CardInstance
    {
        public Guid Id { get; private set; }
        public CardDefinition Definition { get; private set; }

        public CardInstance(CardDefinition definition)
        {
            Id = Guid.NewGuid();
            Definition = definition;
        }
    }
}