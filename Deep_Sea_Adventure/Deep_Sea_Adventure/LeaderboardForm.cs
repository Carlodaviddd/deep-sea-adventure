namespace Deep_Sea_Adventure
{
    // Shows the best scores from all saved games
    internal class LeaderboardForm : Form
    {
        private const int PlacesShown = 10;

        public LeaderboardForm(IEnumerable<SavedScores.UserScore> scores)
        {
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(520, 360);
            Text = "Leaderboard";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;

            var list = new ListView
            {
                Dock = DockStyle.Fill,
                View = View.Details,
                FullRowSelect = true,
                HeaderStyle = ColumnHeaderStyle.Nonclickable
            };

            list.Columns.Add("Place", 70);
            list.Columns.Add("Name", 170);
            list.Columns.Add("Score", 80);
            list.Columns.Add("Played", 175);

            int place = 1;

            // Highest score first; equal scores keep the older game on top
            foreach (var score in scores.OrderByDescending(s => s.Score).Take(PlacesShown))
            {
                list.Items.Add(new ListViewItem(new[]
                {
                    place.ToString(), score.Name, score.Score.ToString(), score.Played
                }));
                place++;
            }

            var close = new Button
            {
                Text = "Close",
                Dock = DockStyle.Bottom,
                Height = 40,
                DialogResult = DialogResult.Cancel
            };

            CancelButton = close;
            Controls.Add(list);
            Controls.Add(close);
        }
    }
}
