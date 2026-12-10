namespace Deep_Sea_Adventure
{
    public class Player
    {
        public string Name { get; }

        // 0 is the submarine, 1 and up are the board tiles
        public int Position { get; set; }

        public Player(string name)
        {
            Name = name;
        }
    }
}
