namespace Deep_Sea_Adventure
{
    // The first screen: start a game, read the rules, see past scores or exit
    public partial class MainMenuForm : Form
    {
        public MainMenuForm()
        {
            InitializeComponent();
            LoadPictures();
        }

        // Uses the same pictures as the game board
        private void LoadPictures()
        {
            using var water = LoadImage("underwater.jpg");

            // Shrunk once to the window size, so the menu redraws quickly
            BackgroundImage = new Bitmap(water, ClientSize);

            pic_Submarine.Image = LoadImage("submarine.png");
            pic_Diver1.Image = LoadImage("player-1.png");
            pic_Diver2.Image = LoadImage("player-2.png");
        }

        private static Image LoadImage(string fileName)
        {
            return Image.FromFile(Path.Combine(AppContext.BaseDirectory, "Resources", fileName));
        }

        private void btn_Play_Click(object sender, EventArgs e)
        {
            // Asks for the players while the menu is still showing
            using var game = new DeepSeaAdventure();

            if (game.SetupCancelled)
            {
                return;
            }

            // The menu comes back when the game window is closed
            Hide();
            game.ShowDialog();

            if (game.ExitRequested)
            {
                Close();
                return;
            }

            Show();
        }

        private void btn_HowToPlay_Click(object sender, EventArgs e)
        {
            using var form = new HowToPlayForm();
            form.ShowDialog(this);
        }

        private void btn_Leaderboard_Click(object sender, EventArgs e)
        {
            try
            {
                using var form = new LeaderboardForm(SavedScores.Scores);
                form.ShowDialog(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show("The leaderboard could not be opened.\n" + ex.Message, "Leaderboard",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btn_Exit_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
