namespace Deep_Sea_Adventure
{
    partial class MainMenuForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lbl_Title = new Label();
            btn_Play = new Button();
            btn_HowToPlay = new Button();
            btn_Leaderboard = new Button();
            btn_Exit = new Button();
            pic_Submarine = new PictureBox();
            pic_Diver1 = new PictureBox();
            pic_Diver2 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pic_Submarine).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pic_Diver1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pic_Diver2).BeginInit();
            SuspendLayout();
            // 
            // lbl_Title
            // 
            lbl_Title.BackColor = Color.Transparent;
            lbl_Title.Font = new Font("Segoe UI", 36F, FontStyle.Bold);
            lbl_Title.ForeColor = Color.White;
            lbl_Title.Location = new Point(0, 40);
            lbl_Title.Name = "lbl_Title";
            lbl_Title.Size = new Size(900, 100);
            lbl_Title.TabIndex = 4;
            lbl_Title.Text = "Deep Sea Adventure";
            lbl_Title.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btn_Play
            // 
            btn_Play.BackColor = Color.FromArgb(255, 196, 37);
            btn_Play.Cursor = Cursors.Hand;
            btn_Play.FlatStyle = FlatStyle.Flat;
            btn_Play.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btn_Play.ForeColor = Color.FromArgb(10, 40, 70);
            btn_Play.Location = new Point(320, 190);
            btn_Play.Name = "btn_Play";
            btn_Play.Size = new Size(260, 58);
            btn_Play.TabIndex = 0;
            btn_Play.Text = "Play";
            btn_Play.UseVisualStyleBackColor = false;
            btn_Play.Click += btn_Play_Click;
            // 
            // btn_HowToPlay
            // 
            btn_HowToPlay.BackColor = Color.FromArgb(255, 196, 37);
            btn_HowToPlay.Cursor = Cursors.Hand;
            btn_HowToPlay.FlatStyle = FlatStyle.Flat;
            btn_HowToPlay.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btn_HowToPlay.ForeColor = Color.FromArgb(10, 40, 70);
            btn_HowToPlay.Location = new Point(320, 265);
            btn_HowToPlay.Name = "btn_HowToPlay";
            btn_HowToPlay.Size = new Size(260, 58);
            btn_HowToPlay.TabIndex = 1;
            btn_HowToPlay.Text = "How to Play";
            btn_HowToPlay.UseVisualStyleBackColor = false;
            btn_HowToPlay.Click += btn_HowToPlay_Click;
            // 
            // btn_Leaderboard
            // 
            btn_Leaderboard.BackColor = Color.FromArgb(255, 196, 37);
            btn_Leaderboard.Cursor = Cursors.Hand;
            btn_Leaderboard.FlatStyle = FlatStyle.Flat;
            btn_Leaderboard.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btn_Leaderboard.ForeColor = Color.FromArgb(10, 40, 70);
            btn_Leaderboard.Location = new Point(320, 340);
            btn_Leaderboard.Name = "btn_Leaderboard";
            btn_Leaderboard.Size = new Size(260, 58);
            btn_Leaderboard.TabIndex = 2;
            btn_Leaderboard.Text = "Leaderboard";
            btn_Leaderboard.UseVisualStyleBackColor = false;
            btn_Leaderboard.Click += btn_Leaderboard_Click;
            // 
            // btn_Exit
            // 
            btn_Exit.BackColor = Color.FromArgb(255, 196, 37);
            btn_Exit.Cursor = Cursors.Hand;
            btn_Exit.FlatStyle = FlatStyle.Flat;
            btn_Exit.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btn_Exit.ForeColor = Color.FromArgb(10, 40, 70);
            btn_Exit.Location = new Point(320, 415);
            btn_Exit.Name = "btn_Exit";
            btn_Exit.Size = new Size(260, 58);
            btn_Exit.TabIndex = 3;
            btn_Exit.Text = "Exit";
            btn_Exit.UseVisualStyleBackColor = false;
            btn_Exit.Click += btn_Exit_Click;
            // 
            // pic_Submarine
            // 
            pic_Submarine.BackColor = Color.Transparent;
            pic_Submarine.Location = new Point(30, 230);
            pic_Submarine.Name = "pic_Submarine";
            pic_Submarine.Size = new Size(240, 180);
            pic_Submarine.SizeMode = PictureBoxSizeMode.Zoom;
            pic_Submarine.TabStop = false;
            // 
            // pic_Diver1
            // 
            pic_Diver1.BackColor = Color.Transparent;
            pic_Diver1.Location = new Point(625, 240);
            pic_Diver1.Name = "pic_Diver1";
            pic_Diver1.Size = new Size(100, 280);
            pic_Diver1.SizeMode = PictureBoxSizeMode.Zoom;
            pic_Diver1.TabStop = false;
            // 
            // pic_Diver2
            // 
            pic_Diver2.BackColor = Color.Transparent;
            pic_Diver2.Location = new Point(745, 200);
            pic_Diver2.Name = "pic_Diver2";
            pic_Diver2.Size = new Size(100, 280);
            pic_Diver2.SizeMode = PictureBoxSizeMode.Zoom;
            pic_Diver2.TabStop = false;
            // 
            // MainMenuForm
            // 
            AcceptButton = btn_Play;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(900, 560);
            Controls.Add(btn_Play);
            Controls.Add(btn_HowToPlay);
            Controls.Add(btn_Leaderboard);
            Controls.Add(btn_Exit);
            Controls.Add(lbl_Title);
            Controls.Add(pic_Submarine);
            Controls.Add(pic_Diver1);
            Controls.Add(pic_Diver2);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "MainMenuForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Deep Sea Adventure";
            ((System.ComponentModel.ISupportInitialize)pic_Submarine).EndInit();
            ((System.ComponentModel.ISupportInitialize)pic_Diver1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pic_Diver2).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label lbl_Title;
        private Button btn_Play;
        private Button btn_HowToPlay;
        private Button btn_Leaderboard;
        private Button btn_Exit;
        private PictureBox pic_Submarine;
        private PictureBox pic_Diver1;
        private PictureBox pic_Diver2;
    }
}
