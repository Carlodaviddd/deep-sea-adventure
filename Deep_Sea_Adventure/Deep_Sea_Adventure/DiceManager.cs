namespace Deep_Sea_Adventure
{
    public class DiceManager
    {
        private readonly Random rng = new Random();
        private readonly Image[] diceImages = new Image[6];

        private readonly PictureBox die1;
        private readonly PictureBox die2;

        public DiceManager(PictureBox die1, PictureBox die2)
        {
            this.die1 = die1;
            this.die2 = die2;

            LoadDiceImages();
        }

        private void LoadDiceImages()
        {
            for (int i = 1; i <= 6; i++)
            {
                diceImages[i - 1] = LoadImage($"die-{i}");
            }
        }

        private Image LoadImage(string name)
        {
            string folder = Path.Combine(
                AppContext.BaseDirectory, "Resources");

            string[] matches = Directory.GetFiles(folder, name + ".*");

            if (matches.Length == 0)
            {
                throw new FileNotFoundException(
                    $"No image named '{name}' in {folder}");
            }

            using (Image original = Image.FromFile(matches[0]))
            {
                return new Bitmap(original);
            }
        }

        public int RollDice()
        {
            // Each die rolls from 1 to 3
            int roll1 = rng.Next(1, 4);
            int roll2 = rng.Next(1, 4);

            die1.Image = diceImages[roll1 - 1];
            die2.Image = diceImages[roll2 - 1];

            return roll1 + roll2;
        }
    }
}
