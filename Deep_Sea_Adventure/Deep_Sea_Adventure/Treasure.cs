namespace Deep_Sea_Adventure
{
    public class Treasure
    {
        // Points this treasure is worth at the end of the game
        public int Value { get; }

        // How much it uses up oxygen while carried
        public int Weight { get; } = 1;

        // 1 triangle, 2 square, 3 pentagon, 4 hexagon, 0 for a stack
        public int Level { get; }

        // The treasures inside a stack; empty for a single treasure
        public IReadOnlyList<Treasure> Parts { get; } = new List<Treasure>();

        public bool IsStack => Parts.Count > 0;

        public Treasure(int value)
        {
            Value = value;
            Level = value / 4 + 1;
        }

        // Sunken treasure: up to 3 lost treasures lying on one tile
        public Treasure(IEnumerable<Treasure> parts)
        {
            Parts = parts.ToList();
            Value = Parts.Sum(t => t.Value);
            Weight = Parts.Sum(t => t.Weight);
            Level = 0;
        }
    }
}
