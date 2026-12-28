namespace TicTacToe.Game
{
    public class GameEngine
    {
        public GameEngine(IPlayer player1, IPlayer player2)
        {
            Player1 = player1;
            Player2 = player2;
        }

        public IPlayer Player1 { get; private set; }
        public IPlayer Player2 { get; private set; }
    }
}
