using System;

namespace GameWPF.Game
{
    [Serializable]
    public class GameModifier
    {
        public string Name { get; set; }
        public string Description { get; set; }

        [NonSerialized]
        public Action<PlayerState, PlayerState> Apply;

        public GameModifier(string name, string desc, Action<PlayerState, PlayerState> apply)
        {
            Name = name;
            Description = desc;
            Apply = apply;
        }
    }
}