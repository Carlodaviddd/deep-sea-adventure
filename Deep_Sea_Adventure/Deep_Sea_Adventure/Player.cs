namespace Deep_Sea_Adventure
{
    public class Player
    {
        public string Name { get; }

        // 0 is the submarine, 1 and up are the board tiles
        public int Position { get; set; }

        // Once true, the diver only swims toward the submarine
        public bool TurnedBack { get; set; }

        // Safe on the submarine for the rest of the dive
        public bool IsBack => TurnedBack && Position == 0;

        // Treasures brought back to the submarine in earlier dives
        public List<Treasure> Kept { get; } = new();

        public int Score => Kept.Sum(t => t.Value);

        // Treasures being carried back to the submarine
        public List<Treasure> Treasures { get; } = new();

        public int CarriedWeight => Treasures.Sum(t => t.Weight);

        public Player(string name)
        {
            Name = name;
        }
    }
}
