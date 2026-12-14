using System.Text.RegularExpressions;
using Microsoft.VisualBasic;

namespace Deep_Sea_Adventure
{
    public partial class DeepSeaAdventure : Form
    {
        #region FIELDS AND VARIABLES
        private DiceManager diceManager;
        private int lastDiceTotal;

        // Turns and player positions
        private Game game;

        // Number of players and usernames
        private int numberOfPlayers;
        private bool setupCancelled = false;
        private string[] playerNames = new string[4];

        // Where each piece waits on the submarine
        private Point[] startSpots;

        // All 32 board tiles in movement order
        private PictureBox[] boardTiles;

        // Shape name and picture for each treasure level
        private readonly string[] shapeNames = { "triangle", "square", "pentagon", "hexagon" };
        private readonly Image?[] levelImages = new Image?[4];
        #endregion

        // True if the player questions were cancelled, so there is no game to show
        public bool SetupCancelled => setupCancelled;

        // True after Close on the Game Over popup, so the menu closes too
        public bool ExitRequested { get; private set; }

        #region CONSTRUCTOR
        public DeepSeaAdventure()
        {
            InitializeComponent();
            var scores = SavedScores.Scores;

            SetupPlayers();

            if (setupCancelled)
            {
                return;
            }

            game = new Game(playerNames.Take(numberOfPlayers));
            diceManager = new DiceManager(die_1, die_2);

            SetupBoardTiles();
            MakePlayerPanelsTransparent();
            startSpots = GetPlayerPanels().Select(p => p.Location).ToArray();
        }
        #endregion

        #region DICE ROLL BUTTON
        private void btn_Roll_Click(object sender, EventArgs e)
        {
            game.UseOxygen();
            lbl_Oxygen.Text = game.Oxygen.ToString();

            if (game.CanTurnBack &&
                Ask(game.CurrentPlayer.Name + ", turn back toward the submarine?", "Direction"))
            {
                game.TurnBack();
            }

            lastDiceTotal = diceManager.RollDice();

            string currentPlayerName = game.CurrentPlayer.Name;
            int steps = game.StepsFor(lastDiceTotal);
            string message = currentPlayerName + " rolled " + lastDiceTotal + "!";

            if (game.CurrentPlayer.CarriedWeight > 0)
            {
                message += "\nCarrying " + game.CurrentPlayer.CarriedWeight + " treasure, so moves " + steps + ".";
            }

            MessageBox.Show(message, "Dice Result");

            // Move the current player
            MoveCurrentPlayer(steps);

            TreasureHunt();

            if (game.CurrentPlayer.IsBack)
            {
                MessageBox.Show(currentPlayerName + " made it back to the submarine!", "Safe");
            }

            if (game.EveryoneBack || game.LastTurn)
            {
                EndDive();
                return;
            }

            // Switch to the next player
            game.NextTurn();
        }
        #endregion

        #region START OVER
        // Asks for the players again and deals a new game; false if cancelled
        private bool StartNewGame()
        {
            setupCancelled = false;
            SetupPlayers();

            if (setupCancelled)
            {
                return false;
            }

            game = new Game(playerNames.Take(numberOfPlayers));
            ResetBoardForNewDive();

            Label[] scoreLabels = { player1_Score, player2_Score, player3_Score, player4_Score };

            foreach (Label label in scoreLabels)
            {
                label.Text = "0";
            }

            btn_Roll.Enabled = true;
            return true;
        }
        #endregion

        #region END OF DIVE
        private void EndDive()
        {
            string reason = game.EveryoneBack
                ? "Everyone is back on the submarine."
                : "The air ran out.";

            var lines = new List<string>();

            foreach (DiveResult result in game.EndDive())
            {
                if (result.MadeIt)
                {
                    int points = result.Brought.Sum(t => t.Value);
                    lines.Add(result.Player.Name + ": brought back " + result.Brought.Count +
                              " treasure(s), +" + points + " points (total " + result.Player.Score + ")");
                }
                else
                {
                    lines.Add(result.Player.Name + ": did not make it back, lost " + result.Brought.Count + " treasure(s)");
                }
            }

            ShowScores();

            string summary = reason + "\n\n" + string.Join("\n", lines);

            if (game.IsLastDive)
            {
                btn_Roll.Enabled = false;
                MessageBox.Show(summary, "Dive " + game.DiveNumber + " Over");
                ShowWinner();
                return;
            }

            MessageBox.Show(summary, "Dive " + game.DiveNumber + " Over");

            game.StartNextDive();
            ResetBoardForNewDive();

            MessageBox.Show(
                "Dive " + game.DiveNumber + " of " + Game.TotalDives + " begins.\n" +
                game.CurrentPlayer.Name + " goes first.",
                "Next Dive");
        }

        // Announces the winner and lists every player's final score
        private void ShowWinner()
        {
            List<Player> winners = game.Winners();

            string headline = winners.Count == 1
                ? winners[0].Name + " wins the game!"
                : "It's a draw between " + string.Join(" and ", winners.Select(p => p.Name)) + "!";

            // Explains a win between players with the same points
            string tieNote = "";

            if (game.TieBreak() is { } tie)
            {
                tieNote = "Tied on " + winners[0].Score + " points. " + winners[0].Name + " has more " +
                          shapeNames[tie.Level - 1] + " treasures than " + tie.Rival.Name + ".\n\n";
            }

            var lines = new List<string>();
            List<Player> standings = game.Standings();

            for (int i = 0; i < standings.Count; i++)
            {
                Player player = standings[i];
                lines.Add((i + 1) + ". " + player.Name + ": " + player.Score + " points, " +
                          player.Kept.Count + " treasure(s)");
            }

            SaveFinalScores();

            var leaderboard = new TaskDialogButton("Leaderboard");
            var startOver = new TaskDialogButton("Start Over");
            var page = new TaskDialogPage
            {
                Caption = "Game Over",
                Heading = headline,
                Text = tieNote + "Final scores:\n" + string.Join("\n", lines),
                Buttons = { leaderboard, startOver, TaskDialogButton.Close },
                AllowCancel = true
            };

            // The popup comes back after the leaderboard or cancelled player questions
            while (true)
            {
                TaskDialogButton choice = TaskDialog.ShowDialog(this, page);

                if (choice == leaderboard)
                {
                    ShowLeaderboard();
                }
                else if (choice == TaskDialogButton.Close)
                {
                    ExitRequested = true;
                    Close();
                    return;
                }
                else if (choice != startOver || StartNewGame())
                {
                    return;
                }
            }
        }

        private void ShowLeaderboard()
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

        // Saves every player's final score to the database
        private void SaveFinalScores()
        {
            try
            {
                foreach (Player player in game.Players)
                {
                    SavedScores.WriteScore(new SavedScores.UserScore { Name = player.Name, Score = player.Score });
                }
            }
            catch (Exception ex)
            {
                // A database problem should not stop the game from finishing
                MessageBox.Show("The scores could not be saved.\n" + ex.Message, "Save Scores",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Puts the pieces back on the submarine and redraws the shorter line
        private void ResetBoardForNewDive()
        {
            // All four, in case the last game had more players than this one
            for (int i = 0; i < GetPlayerPanels().Length; i++)
            {
                PlacePiece(i, 0);
            }

            for (int i = 0; i < boardTiles.Length; i++)
            {
                boardTiles[i].Visible = i < game.BoardLength;

                if (i < game.BoardLength)
                {
                    ShowTile(i + 1);
                }
            }

            lbl_Oxygen.Text = game.Oxygen.ToString();
        }

        private void ShowScores()
        {
            Label[] labels = { player1_Score, player2_Score, player3_Score, player4_Score };

            for (int i = 0; i < game.Players.Count; i++)
            {
                labels[i].Text = game.Players[i].Score.ToString();
            }
        }
        #endregion

        #region TREASURE HUNT
        private void TreasureHunt()
        {
            Player player = game.CurrentPlayer;
            int position = player.Position;

            // Nothing to pick up or drop on the submarine
            if (position == 0)
            {
                return;
            }

            Treasure? treasure = game.TreasureAt(position);

            if (treasure != null)
            {
                string what = treasure.IsStack
                    ? "stack of " + treasure.Parts.Count + " sunken treasures"
                    : shapeNames[treasure.Level - 1] + " treasure";

                if (Ask($"{player.Name}, pick up this {what}?", "Treasure"))
                {
                    game.PickUpTreasure();
                    ShowTile(position);
                    StandOnTile(position);
                }

                return;
            }

            // On a blank tile: offer to drop one treasure, asking once per shape
            foreach (var group in player.Treasures.GroupBy(t => t.Level).ToList())
            {
                if (Ask($"{player.Name}, drop a {shapeNames[group.Key - 1]} treasure here?", "Treasure"))
                {
                    game.DropTreasure(group.Last());
                    ShowTile(position);
                    StandOnTile(position);
                    return;
                }
            }
        }

        private static bool Ask(string question, string title)
        {
            return MessageBox.Show(
                question,
                title,
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            ) == DialogResult.Yes;
        }

        // Shows the treasure on a tile, or the outline of the one that was there
        private void ShowTile(int position)
        {
            PictureBox tile = boardTiles[position - 1];
            Treasure? treasure = game.TreasureAt(position);

            if (treasure != null)
            {
                tile.Image = ImageFor(treasure);
            }
            else if (tile.Image != null)
            {
                tile.Image = OutlineOf(tile.Image);
            }

            tile.Invalidate(true);
        }
        #endregion

        #region TILE PICTURES
        private Image? ImageFor(Treasure treasure)
        {
            return treasure.IsStack ? StackImage(treasure) : levelImages[treasure.Level - 1];
        }

        // A stack is drawn with the shape of each treasure that was lost
        private Image StackImage(Treasure stack)
        {
            var picture = new Bitmap(200, 200);
            var parts = stack.Parts.OrderBy(t => t.Level).ToList();

            // One fills the tile, two sit side by side, three make a pile
            int size = parts.Count == 1 ? 200 : 100;
            Point[] spots = parts.Count switch
            {
                1 => new[] { new Point(0, 0) },
                2 => new[] { new Point(0, 50), new Point(100, 50) },
                _ => new[] { new Point(50, 0), new Point(0, 100), new Point(100, 100) }
            };

            using Graphics g = Graphics.FromImage(picture);
            g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;

            for (int i = 0; i < parts.Count; i++)
            {
                Image? shape = levelImages[parts[i].Level - 1];

                if (shape != null)
                {
                    g.DrawImage(shape, FitInside(shape, new Rectangle(spots[i], new Size(size, size))));
                }
            }

            return picture;
        }

        // Traces the edge of a picture, leaving the inside see-through
        private static Image OutlineOf(Image image)
        {
            const int Side = 100;
            const int Thickness = 2;

            using var filled = new Bitmap(Side, Side);

            using (Graphics g = Graphics.FromImage(filled))
            {
                g.DrawImage(image, FitInside(image, new Rectangle(0, 0, Side, Side)));
            }

            bool Solid(int x, int y) =>
                x >= 0 && y >= 0 && x < Side && y < Side && filled.GetPixel(x, y).A > 128;

            var outline = new Bitmap(Side, Side);

            for (int x = 0; x < Side; x++)
            {
                for (int y = 0; y < Side; y++)
                {
                    // A solid pixel close to a see-through one is on the edge
                    if (Solid(x, y) &&
                        (!Solid(x - Thickness, y) || !Solid(x + Thickness, y) ||
                         !Solid(x, y - Thickness) || !Solid(x, y + Thickness)))
                    {
                        outline.SetPixel(x, y, Color.MidnightBlue);
                    }
                }
            }

            return outline;
        }

        // The largest area with the picture's proportions, centred in the box
        private static Rectangle FitInside(Image image, Rectangle box)
        {
            float scale = Math.Min((float)box.Width / image.Width, (float)box.Height / image.Height);
            int width = (int)(image.Width * scale);
            int height = (int)(image.Height * scale);

            return new Rectangle(box.X + (box.Width - width) / 2, box.Y + (box.Height - height) / 2, width, height);
        }
        #endregion

        #region PLAYER SETUP
        private void SetupPlayers()
        {
            // Ask how many players will play
            while (true)
            {
                string input = Interaction.InputBox(
                    "How many players will play?\nEnter a number from 2 to 4.",
                    "Deep Sea Adventure",
                    "2"
                );

                if (string.IsNullOrWhiteSpace(input))
                {
                    setupCancelled = true;
                    return;
                }

                if (int.TryParse(input, out numberOfPlayers) &&
                    numberOfPlayers >= 2 &&
                    numberOfPlayers <= 4)
                {
                    break;
                }

                MessageBox.Show(
                    "Please enter a number between 2 and 4.",
                    "Invalid Player Count",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }

            // Ask for each player's username
            for (int i = 0; i < numberOfPlayers; i++)
            {
                while (true)
                {
                    string username = Interaction.InputBox(
                        $"Enter Player {i + 1}'s username (maximum 7 characters):",
                        "Player Username"
                    );

                    if (string.IsNullOrWhiteSpace(username))
                    {
                        setupCancelled = true;
                        return;
                    }

                    username = username.Trim();

                    if (!string.IsNullOrWhiteSpace(username) &&
                        Regex.IsMatch(username, @"^.{1,7}$"))
                    {
                        playerNames[i] = username;
                        break;
                    }

                    MessageBox.Show(
                        "Username cannot be empty and must have a maximum of 7 characters.",
                        "Invalid Username",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                }
            }

            // Display usernames
            lbl_Username1.Text = playerNames[0];
            lbl_Username2.Text = playerNames[1];
            lbl_Username3.Text = numberOfPlayers >= 3 ? playerNames[2] : "";
            lbl_Username4.Text = numberOfPlayers >= 4 ? playerNames[3] : "";

            // Only show score rows and divers for seats that are playing
            player3_Score.Visible = numberOfPlayers >= 3;
            player4_Score.Visible = numberOfPlayers >= 4;
            picture_Player3.Visible = numberOfPlayers >= 3;
            picture_Player4.Visible = numberOfPlayers >= 4;

            // Display player names
            lbl_Player1.Text = playerNames[0];
            lbl_Player2.Text = numberOfPlayers >= 2 ? playerNames[1] : "";
            lbl_Player3.Text = numberOfPlayers >= 3 ? playerNames[2] : "";
            lbl_Player4.Text = numberOfPlayers >= 4 ? playerNames[3] : "";
        }
        #endregion

        #region BOARD SETUP
        private void SetupBoardTiles()
        {
            boardTiles = new PictureBox[]
            {
                triangle_1, triangle_2, triangle_3, triangle_4,
                triangle_5, triangle_6, triangle_7, triangle_8,

                square_1, square_2, square_3, square_4,
                square_5, square_6, square_7, square_8,

                pentagon_1, pentagon_2, pentagon_3, pentagon_4,
                pentagon_5, pentagon_6, pentagon_7, pentagon_8,

                hexagon_1, hexagon_2, hexagon_3, hexagon_4,
                hexagon_5, hexagon_6, hexagon_7, hexagon_8
            };

            // Remember each shape so it can be put back after a drop
            for (int level = 0; level < 4; level++)
            {
                levelImages[level] = boardTiles[level * 8].Image;
            }
        }
        #endregion

        #region PLAYER PANELS
        private Panel[] GetPlayerPanels()
        {
            return new Panel[]
            {
                picture_Player1,
                picture_Player2,
                picture_Player3,
                picture_Player4
            };
        }

        private void MakePlayerPanelsTransparent()
        {
            Panel[] players = GetPlayerPanels();

            foreach (Panel player in players)
            {
                player.BackColor = Color.Transparent;
            }
        }
        #endregion

        #region PLAYER MOVEMENT
        private void MoveCurrentPlayer(int steps)
        {
            int from = game.CurrentPlayer.Position;
            game.MoveCurrentPlayer(steps);

            // A diver who cannot move stays as they are
            if (game.CurrentPlayer.Position != from)
            {
                PlacePiece(game.CurrentPlayerIndex, game.CurrentPlayer.Position);
            }
        }

        // Puts a diver in the water. Position 0 is the submarine
        private void PlacePiece(int index, int position)
        {
            Panel piece = GetPlayerPanels()[index];

            piece.Parent = mainPanel;
            piece.Location = position == 0 ? startSpots[index] : boardTiles[position - 1].Location;

            piece.BringToFront();
        }

        // After a pick up or drop, the diver is drawn inside the tile so it shows
        // through them. A transparent control only shows what its parent draws
        private void StandOnTile(int position)
        {
            Panel piece = GetPlayerPanels()[game.CurrentPlayerIndex];
            piece.Parent = boardTiles[position - 1];
            piece.Location = Point.Empty;
        }
        #endregion
    }
}
