namespace Deep_Sea_Adventure
{
    // Explains the rules as this game plays them
    internal class HowToPlayForm : Form
    {
        private const string Rules =
@"GOAL
Bring the most valuable treasure back to the submarine over 3 dives. 2 to 4 players take turns on the same computer.

YOUR TURN
1. Oxygen goes down by 1 for each treasure you are carrying. Everyone shares the same 25.
2. Choose whether to turn back toward the submarine. Once you turn back, you cannot go deeper again during that dive.
3. Roll two dice, each from 1 to 3. Each treasure you carry takes 1 off your move.
4. On a treasure, you may pick it up. On an empty space, you may drop one of yours.

MOVING
Occupied tiles are jumped over and are not counted. Two divers can never share a tile. If there is no free tile further on, you stop and lose the rest of your roll.

END OF A DIVE
A dive ends when everyone is back, or after the turn on which the oxygen runs out.
- Divers who made it back score their treasure.
- Divers who did not make it back lose their treasure. It sinks to the end of the line in stacks of up to 3.
- Empty spaces are removed, so the line gets shorter.

WHO STARTS THE NEXT DIVE
The last diver to get back. If nobody got back, the diver who was first back the last time anyone made it. If nobody has made it yet, the same player starts again.

TREASURE VALUES
Triangle: 0 to 3
Square: 4 to 7
Pentagon: 8 to 11
Hexagon: 12 to 15
Points are only shown once the treasure is back on the submarine.

WINNING
The highest score after 3 dives wins. On a tie, the player with more hexagon treasures wins, then pentagon, square and triangle. If all of those match, it is a draw.";

        public HowToPlayForm()
        {
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(640, 520);
            Text = "How to Play";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;

            var text = new RichTextBox
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                BorderStyle = BorderStyle.None,
                BackColor = Color.White,
                Font = new Font("Segoe UI", 11F),
                Text = Rules
            };

            var close = new Button
            {
                Text = "Close",
                Dock = DockStyle.Bottom,
                Height = 40,
                DialogResult = DialogResult.Cancel
            };

            CancelButton = close;
            Controls.Add(text);
            Controls.Add(close);
        }
    }
}
