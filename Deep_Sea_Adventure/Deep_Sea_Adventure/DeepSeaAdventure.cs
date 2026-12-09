using System.Drawing.Imaging;
using System.Drawing.Text;

namespace Deep_Sea_Adventure
{
    public partial class DeepSeaAdventure : Form
    {
        private readonly Random rng = new();
        private readonly Image[] diceImages = new Image[6];

        public DeepSeaAdventure()
        {
            InitializeComponent();
            LoadDiceImages();

            var scores = SavedScores.Scores;
        }

        private void LoadDiceImages()
        {
            for (int i = 1; i <= 6; i++)
                diceImages[i - 1] = LoadImage($"die-{i}");
        }

        private void btn_Roll_Click(object sender, EventArgs e)
        {
            int roll1 = rng.Next(1, 4);
            int roll2 = rng.Next(1, 4);

            die_1.Image = diceImages[roll1 - 1];
            die_2.Image = diceImages[roll2 - 1];
        }

        private void btnRoll_Click(object sender, EventArgs e)
        {
            int roll1 = rng.Next(1, 4);
            int roll2 = rng.Next(1, 4);

            die_1.Image = diceImages[roll1 - 1];
            die_2.Image = diceImages[roll2 - 1];
        }

        private static Image LoadImage(string name)
        {
            string folder = Path.Combine(AppContext.BaseDirectory, "Resources");
            string[] matches = Directory.GetFiles(folder, name + ".*");
            if (matches.Length == 0)
                throw new FileNotFoundException($"No image named '{name}' in {folder}");

            using var fs = new FileStream(matches[0], FileMode.Open, FileAccess.Read);
            using var ms = new MemoryStream();
            fs.CopyTo(ms);
            return Image.FromStream(ms);
        }
    }
}
