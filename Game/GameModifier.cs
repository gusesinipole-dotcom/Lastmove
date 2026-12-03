using System;

namespace GameWPF.Game
{
    public class GameModifier
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public Action<PlayerState, PlayerState> Apply { get; set; }

        public GameModifier(string name, string desc, Action<PlayerState, PlayerState> apply)
        {
            Name = name;
            Description = desc;
            Apply = apply;
        }
    }
}