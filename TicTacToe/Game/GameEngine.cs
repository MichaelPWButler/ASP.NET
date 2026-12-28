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
            if (NextMark == Mark.Crosses)
            {
                Player1.AddSquare(number);
                NextMark = Mark.Naughts;
            }
            else
            {
                Player2.AddSquare(number);
                NextMark = Mark.Crosses;
            }
        }
    }
}
