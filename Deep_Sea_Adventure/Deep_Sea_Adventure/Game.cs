namespace Deep_Sea_Adventure
{
    // What happened to one diver in a dive
    public record DiveResult(Player Player, bool MadeIt, List<Treasure> Brought);

    public class Game
    {
        private const int TileCount = 32;
        private const int StartingOxygen = 25;
        public const int TotalDives = 3;

        private readonly List<Player> players = new();
        private int currentPlayerIndex = 0;

        // One entry per tile, null means the tile is blank
        private List<Treasure?> board = new();

        // Players in the order they got back to the submarine this dive
        private readonly List<Player> returnOrder = new();

        // Treasure lost by divers who did not make it back, waiting to be stacked
        private readonly List<Treasure> sunken = new();

        // Who took the first turn of the current dive
        private int diveStarterIndex = 0;

        // First diver back on the latest dive where anyone made it
        private Player? firstBack;

        // Position of the last tile; blank tiles are removed between dives
        private int LastTile => board.Count;

        // 1 for the first dive, up to TotalDives
        public int DiveNumber { get; private set; } = 1;

        public bool IsLastDive => DiveNumber >= TotalDives;

        // Shared by all players
        public int Oxygen { get; private set; } = StartingOxygen;

        public Game(IEnumerable<string> playerNames)
        {
            foreach (string name in playerNames)
            {
                players.Add(new Player(name));
            }

            FillBoard();
        }

        public Player CurrentPlayer => players[currentPlayerIndex];

        // 0 for Player 1, 1 for Player 2, and so on
        public int CurrentPlayerIndex => currentPlayerIndex;

        public IReadOnlyList<Player> Players => players;

        // True once the air has run out; the current turn is the last of the dive
        public bool LastTurn { get; private set; }

        public bool EveryoneBack => players.All(p => p.IsBack);

        // A diver can change direction only once per dive
        public bool CanTurnBack => !CurrentPlayer.TurnedBack && CurrentPlayer.Position > 0;

        public void TurnBack()
        {
            if (CanTurnBack)
            {
                CurrentPlayer.TurnedBack = true;
            }
        }

        // Called at the start of a turn, before the dice are rolled
        public void UseOxygen()
        {
            Oxygen = Math.Max(0, Oxygen - CurrentPlayer.CarriedWeight);

            if (Oxygen == 0)
            {
                LastTurn = true;
            }
        }

        // Carried treasure slows the diver down, possibly to a standstill
        public int StepsFor(int roll)
        {
            return Math.Max(0, roll - CurrentPlayer.CarriedWeight);
        }

        public void MoveCurrentPlayer(int steps)
        {
            int position = CurrentPlayer.Position;
            int destination = position;
            int movementCount = 0;

            int direction = CurrentPlayer.TurnedBack ? -1 : 1;

            while (movementCount < steps)
            {
                position += direction;

                // Reached the submarine, no exact roll needed
                if (position <= 0)
                {
                    destination = 0;
                    break;
                }

                // Past the last tile, the rest of the roll is lost
                if (position > LastTile)
                {
                    break;
                }

                // Occupied tiles do not count as movement, and nobody can stop on one
                if (!IsOccupied(position))
                {
                    destination = position;
                    movementCount++;
                }
            }

            CurrentPlayer.Position = destination;

            if (CurrentPlayer.IsBack && !returnOrder.Contains(CurrentPlayer))
            {
                returnOrder.Add(CurrentPlayer);
            }
        }

        // Returns null on the submarine and on blank tiles
        public Treasure? TreasureAt(int position)
        {
            return position == 0 ? null : board[position - 1];
        }

        public void PickUpTreasure()
        {
            Treasure? treasure = TreasureAt(CurrentPlayer.Position);

            if (treasure == null)
            {
                return;
            }

            // A stack is picked up as its separate treasures
            if (treasure.IsStack)
            {
                CurrentPlayer.Treasures.AddRange(treasure.Parts);
            }
            else
            {
                CurrentPlayer.Treasures.Add(treasure);
            }

            board[CurrentPlayer.Position - 1] = null;
        }

        // Only works on a blank tile
        public void DropTreasure(Treasure treasure)
        {
            int position = CurrentPlayer.Position;

            if (position == 0 || board[position - 1] != null)
            {
                return;
            }

            if (CurrentPlayer.Treasures.Remove(treasure))
            {
                board[position - 1] = treasure;
            }
        }

        // Divers who made it back keep their treasure and score it
        public List<DiveResult> EndDive()
        {
            var results = new List<DiveResult>();

            foreach (Player player in players)
            {
                if (player.IsBack)
                {
                    var brought = player.Treasures.ToList();
                    player.Kept.AddRange(brought);
                    player.Treasures.Clear();
                    results.Add(new DiveResult(player, true, brought));
                }
                else
                {
                    // Their treasure sinks to the end of the line
                    var lost = player.Treasures.ToList();
                    sunken.AddRange(lost);
                    player.Treasures.Clear();
                    results.Add(new DiveResult(player, false, lost));
                }
            }

            return results;
        }

        // Best first: by score, then by most treasures of the highest levels
        public List<Player> Standings()
        {
            var order = players.ToList();
            order.Sort((a, b) => Compare(b, a));
            return order;
        }

        // More than one player means the game is a draw between them
        public List<Player> Winners()
        {
            Player best = Standings()[0];
            return players.Where(p => Compare(p, best) == 0).ToList();
        }

        // How a tie on points was broken: the closest rival and the treasure level
        // that decided it. Null if the points differ or the game is a draw
        public (Player Rival, int Level)? TieBreak()
        {
            List<Player> order = Standings();
            Player first = order[0];
            Player second = order[1];

            if (first.Score != second.Score)
            {
                return null;
            }

            for (int level = 4; level >= 1; level--)
            {
                if (first.Kept.Count(t => t.Level == level) > second.Kept.Count(t => t.Level == level))
                {
                    return (second, level);
                }
            }

            return null;
        }

        // Positive if a ranks above b, 0 if they are completely tied
        private static int Compare(Player a, Player b)
        {
            int result = a.Score.CompareTo(b.Score);

            // Tie on score: compare level 4 treasures, then 3, 2 and 1
            for (int level = 4; level >= 1 && result == 0; level--)
            {
                result = a.Kept.Count(t => t.Level == level)
                    .CompareTo(b.Kept.Count(t => t.Level == level));
            }

            return result;
        }

        // Resets everything for the next dive; the last diver back goes first
        public void StartNextDive()
        {
            // Blank tiles are removed and the line closes up
            board = board.Where(t => t != null).ToList();

            // Lost treasure lands at the end of the line, up to 3 per tile
            var shuffled = sunken.OrderBy(t => Random.Shared.Next()).ToList();

            for (int i = 0; i < shuffled.Count; i += 3)
            {
                board.Add(new Treasure(shuffled.Skip(i).Take(3)));
            }

            sunken.Clear();

            foreach (Player player in players)
            {
                player.Position = 0;
                player.TurnedBack = false;
            }

            Oxygen = StartingOxygen;
            LastTurn = false;
            DiveNumber++;

            // The last diver back starts. If nobody made it back, the start goes
            // to whoever was first back the last time anyone made it
            if (returnOrder.Count > 0)
            {
                diveStarterIndex = players.IndexOf(returnOrder[^1]);
                firstBack = returnOrder[0];
            }
            else if (firstBack != null)
            {
                diveStarterIndex = players.IndexOf(firstBack);
            }

            returnOrder.Clear();
            currentPlayerIndex = diveStarterIndex;
        }

        // Skips divers who are already back on the submarine
        public void NextTurn()
        {
            do
            {
                currentPlayerIndex = (currentPlayerIndex + 1) % players.Count;
            }
            while (CurrentPlayer.IsBack && !EveryoneBack);
        }

        public int BoardLength => board.Count;

        // 8 tiles per level, 2 of each value, shuffled within the level
        private void FillBoard()
        {
            for (int level = 0; level < 4; level++)
            {
                var values = Enumerable.Range(level * 4, 4).ToList();
                values.AddRange(values.ToList());

                int[] shuffled = values.OrderBy(v => Random.Shared.Next()).ToArray();

                for (int i = 0; i < shuffled.Length; i++)
                {
                    board.Add(new Treasure(shuffled[i]));
                }
            }
        }

        // True if another player is on this tile
        private bool IsOccupied(int position)
        {
            return players.Any(p => p != CurrentPlayer && p.Position == position);
        }
    }
}
