using System.Text.RegularExpressions;
using Microsoft.VisualBasic;

namespace Deep_Sea_Adventure
{
    public partial class DeepSeaAdventure : Form
    {
        #region FIELDS AND VARIABLES
        private DiceManager diceManager;
        private int lastDiceTotal;

        // Player movement
        private int[] playerPositions = new int[4] { 0, 0, 0, 0 };
        private int currentPlayer = 0;

        // Number of players and usernames
        private int numberOfPlayers;
        private bool setupCancelled = false;
        private string[] playerNames = new string[4];

        // All 32 board tiles in movement order
        private PictureBox[] boardTiles;
        #endregion

        #region CONSTRUCTOR
        public DeepSeaAdventure()
        {
            InitializeComponent();
            var scores = SavedScores.Scores;

            SetupPlayers();

            if (setupCancelled)
            {
                this.Load += (s, e) => this.Close();
                return;
            }

            diceManager = new DiceManager(die_1, die_2);

            SetupBoardTiles();
            MakePlayerPanelsTransparent();
        }
        #endregion

        #region DICE ROLL BUTTON
        private void btn_Roll_Click(object sender, EventArgs e)
        {
            lastDiceTotal = diceManager.RollDice();

            string currentPlayerName = playerNames[currentPlayer];

            MessageBox.Show(
                currentPlayerName + " rolled " + lastDiceTotal + "!",
                "Dice Result"
            );

            // Move the current player
            MoveCurrentPlayer(lastDiceTotal);

            // Switch to the next player
            currentPlayer++;

            if (currentPlayer >= numberOfPlayers)
            {
                currentPlayer = 0;
            }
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
            Panel[] players = GetPlayerPanels();

            int currentPosition = playerPositions[currentPlayer];

            int movementCount = 0;

            while (movementCount < steps)
            {
                currentPosition++;

                // Check if another player occupies this tile
                bool occupied = false;

                for (int i = 0; i < numberOfPlayers; i++)
                {
                    if (i != currentPlayer &&
                        playerPositions[i] == currentPosition)
                    {
                        occupied = true;
                        break;
                    }
                }

                // Occupied tiles do not count as movement
                if (!occupied)
                {
                    movementCount++;
                }

                // Stop at the deepest tile
                if (currentPosition >= 32)
                {
                    currentPosition = 32;
                    break;
                }
            }

            // Save the player's new position
            playerPositions[currentPlayer] = currentPosition;

            // Move the player's panel
            if (currentPosition == 0)
            {
                players[currentPlayer].Location = submarine.Location;
            }
            else
            {
                players[currentPlayer].Location =
                    boardTiles[currentPosition - 1].Location;
            }

            players[currentPlayer].BringToFront();
        }
        #endregion
    }
}
