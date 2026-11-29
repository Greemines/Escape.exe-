namespace EscapeExe
{
    partial class ResultForm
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

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblSubtitle = new Label();
            lblPlayer = new Label();
            lblRooms = new Label();
            lblTimeTaken = new Label();
            lblHints = new Label();
            lblScore = new Label();
            btnPlayAgain = new Button();
            btnLeaderboard = new Button();
            btnExit = new Button();
            SuspendLayout();

            lblTitle.Font = new Font("Consolas", 36F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(0, 255, 156);
            lblTitle.Location = new Point(0, 30);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(800, 70);
            lblTitle.Text = "RESULT";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;

            lblSubtitle.Font = new Font("Consolas", 11F);
            lblSubtitle.ForeColor = Color.FromArgb(200, 200, 200);
            lblSubtitle.Location = new Point(0, 100);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(800, 25);
            lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;

            lblPlayer.Font = new Font("Consolas", 12F);
            lblPlayer.ForeColor = Color.FromArgb(200, 200, 200);
            lblPlayer.Location = new Point(0, 150);
            lblPlayer.Name = "lblPlayer";
            lblPlayer.Size = new Size(800, 25);
            lblPlayer.TextAlign = ContentAlignment.MiddleCenter;

            lblRooms.Font = new Font("Consolas", 12F);
            lblRooms.ForeColor = Color.FromArgb(200, 200, 200);
            lblRooms.Location = new Point(0, 180);
            lblRooms.Name = "lblRooms";
            lblRooms.Size = new Size(800, 25);
            lblRooms.TextAlign = ContentAlignment.MiddleCenter;

            lblTimeTaken.Font = new Font("Consolas", 12F);
            lblTimeTaken.ForeColor = Color.FromArgb(200, 200, 200);
            lblTimeTaken.Location = new Point(0, 210);
            lblTimeTaken.Name = "lblTimeTaken";
            lblTimeTaken.Size = new Size(800, 25);
            lblTimeTaken.TextAlign = ContentAlignment.MiddleCenter;

            lblHints.Font = new Font("Consolas", 12F);
            lblHints.ForeColor = Color.FromArgb(200, 200, 200);
            lblHints.Location = new Point(0, 240);
            lblHints.Name = "lblHints";
            lblHints.Size = new Size(800, 25);
            lblHints.TextAlign = ContentAlignment.MiddleCenter;

            lblScore.Font = new Font("Consolas", 22F, FontStyle.Bold);
            lblScore.ForeColor = Color.FromArgb(0, 255, 156);
            lblScore.Location = new Point(0, 280);
            lblScore.Name = "lblScore";
            lblScore.Size = new Size(800, 45);
            lblScore.Text = "SCORE: 0";
            lblScore.TextAlign = ContentAlignment.MiddleCenter;

            btnPlayAgain.BackColor = Color.FromArgb(22, 27, 34);
            btnPlayAgain.FlatAppearance.BorderColor = Color.FromArgb(0, 255, 156);
            btnPlayAgain.FlatStyle = FlatStyle.Flat;
            btnPlayAgain.Font = new Font("Consolas", 12F, FontStyle.Bold);
            btnPlayAgain.ForeColor = Color.FromArgb(0, 255, 156);
            btnPlayAgain.Location = new Point(115, 360);
            btnPlayAgain.Name = "btnPlayAgain";
            btnPlayAgain.Size = new Size(180, 45);
            btnPlayAgain.TabIndex = 0;
            btnPlayAgain.Text = "PLAY AGAIN";
            btnPlayAgain.UseVisualStyleBackColor = false;
            btnPlayAgain.Click += btnPlayAgain_Click;

            btnLeaderboard.BackColor = Color.FromArgb(22, 27, 34);
            btnLeaderboard.FlatAppearance.BorderColor = Color.FromArgb(0, 255, 156);
            btnLeaderboard.FlatStyle = FlatStyle.Flat;
            btnLeaderboard.Font = new Font("Consolas", 12F, FontStyle.Bold);
            btnLeaderboard.ForeColor = Color.FromArgb(0, 255, 156);
            btnLeaderboard.Location = new Point(310, 360);
            btnLeaderboard.Name = "btnLeaderboard";
            btnLeaderboard.Size = new Size(180, 45);
            btnLeaderboard.TabIndex = 1;
            btnLeaderboard.Text = "LEADERBOARD";
            btnLeaderboard.UseVisualStyleBackColor = false;
            btnLeaderboard.Click += btnLeaderboard_Click;

            btnExit.BackColor = Color.FromArgb(22, 27, 34);
            btnExit.FlatAppearance.BorderColor = Color.FromArgb(0, 255, 156);
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.Font = new Font("Consolas", 12F, FontStyle.Bold);
            btnExit.ForeColor = Color.FromArgb(0, 255, 156);
            btnExit.Location = new Point(505, 360);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(180, 45);
            btnExit.TabIndex = 2;
            btnExit.Text = "EXIT";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(13, 17, 23);
            ClientSize = new Size(800, 460);
            Controls.Add(lblTitle);
            Controls.Add(lblSubtitle);
            Controls.Add(lblPlayer);
            Controls.Add(lblRooms);
            Controls.Add(lblTimeTaken);
            Controls.Add(lblHints);
            Controls.Add(lblScore);
            Controls.Add(btnPlayAgain);
            Controls.Add(btnLeaderboard);
            Controls.Add(btnExit);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "ResultForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Escape.exe - Result";
            ResumeLayout(false);
        }

        private Label lblTitle;
        private Label lblSubtitle;
        private Label lblPlayer;
        private Label lblRooms;
        private Label lblTimeTaken;
        private Label lblHints;
        private Label lblScore;
        private Button btnPlayAgain;
        private Button btnLeaderboard;
        private Button btnExit;
    }
}