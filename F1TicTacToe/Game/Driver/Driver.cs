namespace F1TicTacToe.Game.Driver
{
    public class Driver
    {
        public required string Name { get; init; }
        public required string Nationality { get; init; }
        public bool IsPoleSitter { get; init; }
        public bool IsRaceWinner { get; init; }

        public List<string> Teams { get; init; } = [];
    }
}
