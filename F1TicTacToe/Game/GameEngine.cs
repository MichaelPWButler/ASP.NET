using Microsoft.AspNetCore.Hosting.Server;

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

        private static readonly int[][] WinningLines =
        [
            [1, 2, 3], [4, 5, 6], [7, 8, 9],   // rows
            [1, 4, 7], [2, 5, 8], [3, 6, 9],   // columns
            [1, 5, 9], [3, 5, 7]               // diagonals
        ];

        public Player? Winner =>
            HasWon(Player1) ? Player1 :
            HasWon(Player2) ? Player2 : 
            null;

        public bool IsDraw =>
            Winner is null && Player1.Squares.Count + Player2.Squares.Count == 9;

        public bool IsGameFinished => Winner is not null || IsDraw;

        public void MakeMove(int number)
        {
            if (IsGameFinished || GetMark(number) != Mark.None)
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

        private static bool HasWon(Player player) =>
            WinningLines.Any(line => line.All(player.Squares.Contains));
    }
}
