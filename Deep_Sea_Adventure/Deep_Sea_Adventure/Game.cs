namespace Deep_Sea_Adventure
{
    public class Game
    {
        private const int LastTile = 32;
        private const int StartingOxygen = 25;

        private readonly List<Player> players = new();
        private int currentPlayerIndex = 0;

        // Shared by all players
        public int Oxygen { get; private set; } = StartingOxygen;

        public Game(IEnumerable<string> playerNames)
        {
            foreach (string name in playerNames)
            {
                players.Add(new Player(name));
            }
        }

        public Player CurrentPlayer => players[currentPlayerIndex];

        // 0 for Player 1, 1 for Player 2, and so on
        public int CurrentPlayerIndex => currentPlayerIndex;

        // Called at the start of a turn, before the dice are rolled
        public void UseOxygen()
        {
            Oxygen = Math.Max(0, Oxygen - CurrentPlayer.CarriedWeight);
        }

        public void MoveCurrentPlayer(int steps)
        {
            int position = CurrentPlayer.Position;
            int movementCount = 0;

            while (movementCount < steps)
            {
                position++;

                // Occupied tiles do not count as movement
                if (!IsOccupied(position))
                {
                    movementCount++;
                }

                // Stop at the deepest tile
                if (position >= LastTile)
                {
                    position = LastTile;
                    break;
                }
            }

            CurrentPlayer.Position = position;
        }

        public void NextTurn()
        {
            currentPlayerIndex = (currentPlayerIndex + 1) % players.Count;
        }

        // True if another player is on this tile
        private bool IsOccupied(int position)
        {
            return players.Any(p => p != CurrentPlayer && p.Position == position);
        }
    }
}
