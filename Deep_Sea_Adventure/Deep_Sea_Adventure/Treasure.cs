namespace Deep_Sea_Adventure
{
    public class Treasure
    {
        // Points this treasure is worth at the end of the game
        public int Value { get; }

        // How much it uses up oxygen while carried
        public int Weight { get; } = 1;

        public Treasure(int value)
        {
            Value = value;
        }
    }
}
