namespace Deep_Sea_Adventure
{
    public class Treasure
    {
        // Points this treasure is worth at the end of the game
        public int Value { get; }

        // How much it uses up oxygen while carried
        public int Weight { get; } = 1;

        // 1 triangle, 2 square, 3 pentagon, 4 hexagon
        public int Level => Value / 4 + 1;

        public Treasure(int value)
        {
            Value = value;
        }
    }
}
