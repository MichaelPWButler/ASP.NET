namespace TicTacToe.Game
{
    public class GameEngine
    {
        public GameEngine(Player player1, Player player2)
        {
            Player1 = player1;
            Player2 = player2;
            NextMark = player1.Mark;
        }

        public Player Player1 { get; private set; }
        public Player Player2 { get; private set; }
        public Mark NextMark { get; private set; }

        public void MakeMove(int number)
        {
            if (GetMark(number) != Mark.None)
            {
                return;
            }

            if (NextMark == Player1.Mark)
            {
                Player1.AddSquare(number);
                NextMark = Player2.Mark;
            }
            else
            {
                Player2.AddSquare(number);
                NextMark = Player1.Mark;
            }
        }

        public Mark GetMark(int number)
        {
            if (Player1.Squares.Contains(number))
            {
                return Player1.Mark;
            }

            if (Player2.Squares.Contains(number))
            {
                return Player2.Mark;
            }
            
            return Mark.None;
        }
    }
}
