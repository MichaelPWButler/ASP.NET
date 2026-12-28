namespace TicTacToe.Game
{
    public class Player
    {
        public Player(Mark mark)
        {
            Mark = mark;
            Squares = [];
        }

        public Mark Mark { get; }

        public List<int> Squares { get; }

        public void AddSquare(int square) => Squares.Add(square);
    }
}