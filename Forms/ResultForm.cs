namespace EscapeExe
{
    public partial class ResultForm : GameWindow
    {
        private const int TotalRooms = 6;

        public ResultForm()
        {
            InitializeComponent();
            Load += ResultForm_Load;
        }

        private void ResultForm_Load(object? sender, EventArgs e)
        {
            GameSession.StopTimer();

            bool escaped = GameSession.RoomsSolved >= TotalRooms;

            if (escaped)
            {
                lblTitle.Text = "ESCAPED!";
                lblTitle.ForeColor = Color.FromArgb(0, 255, 156);
                lblSubtitle.Text = "You cracked every code and escaped the Cyber Vault.";
            }
            else
            {
                lblTitle.Text = "GAME OVER";
                lblTitle.ForeColor = Color.FromArgb(255, 85, 85);
                lblSubtitle.Text = "Time ran out. The vault stays locked.";
            }

            int roomsCleared = Math.Min(GameSession.RoomsSolved, TotalRooms);

            lblPlayer.Text = "Player: " + GameSession.PlayerName;
            lblRooms.Text = "Rooms cleared: " + roomsCleared + " / " + TotalRooms;
            lblTimeTaken.Text = "Time taken: " + GameSession.FormatTime(GameSession.TimeTaken) + "   |   Time left: " + GameSession.FormatTime(GameSession.TimeLeft);
            lblHints.Text = "Hints used: " + GameSession.HintsUsed + " / " + GameSession.MaxHints;

            int score = ScoreManager.CalculateScore();
            ScoreManager.SaveCurrentResult();

            if (ScoreManager.IsNewBest)
            {
                lblScore.Text = "SCORE: " + score + "   ★ NEW BEST!";
                lblScore.ForeColor = Color.FromArgb(255, 215, 0);
            }
            else
            {
                lblScore.Text = "SCORE: " + score;
                lblScore.ForeColor = Color.FromArgb(0, 255, 156);
            }
        }

        private void btnPlayAgain_Click(object sender, EventArgs e)
        {
            StartForm? start = Application.OpenForms.OfType<StartForm>().FirstOrDefault();

            if (start == null)
            {
                start = new StartForm();
            }

            start.Show();
            Hide();
        }

        private void btnLeaderboard_Click(object sender, EventArgs e)
        {
            LeaderboardForm board = new LeaderboardForm();
            board.FormClosed += (s, args) => Show();
            board.Show();
            Hide();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}