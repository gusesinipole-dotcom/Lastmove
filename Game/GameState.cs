namespace GameWPF.Game
{
    public class GameState
    {
        public PlayerState Player1 { get; private set; }
        public PlayerState Player2 { get; private set; }
        public PlayerState CurrentPlayer { get; private set; }
        public int TurnNumber { get; private set; }
        public bool IsGameOver { get; private set; }
        public PlayerState Winner { get; private set; }

        public PlayerState Opponent
        {
            get { return CurrentPlayer == Player1 ? Player2 : Player1; }
        }

        public GameState(PlayerState p1, PlayerState p2)
        {
            Player1 = p1;
            Player2 = p2;
            CurrentPlayer = p1;
            TurnNumber = 1;
        }

        public PlayerState OtherThan(PlayerState p)
        {
            return p == Player1 ? Player2 : Player1;
        }

        public void SwitchPlayer()
        {
            CurrentPlayer = OtherThan(CurrentPlayer);
            TurnNumber++;
        }

        public void EndGame(PlayerState winner)
        {
            IsGameOver = true;
            Winner = winner;
        }
    }
}