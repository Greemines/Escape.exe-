namespace EscapeExe
{
    public partial class FinalRoomForm : GameWindow
    {
        private string exitCode = "";

        public FinalRoomForm()
        {
            InitializeComponent();
            Load += FinalRoomForm_Load;
            FormClosed += FinalRoomForm_FormClosed;
        }

        private void FinalRoomForm_Load(object? sender, EventArgs e)
        {
            exitCode = string.Concat(GameSession.ExitCode);
            ShowFoundDigits();
            ShowLockClues();

            GameSession.ResetWrongAnswers();
            lblPlayer.Text = "Player: " + GameSession.PlayerName;
            progressTime.Maximum = GameSession.TotalSeconds;
            UpdateTime();

            GameSession.TimeChanged += UpdateTime;
            GameSession.TimeUp += OnTimeUp;
        }

        private void ShowFoundDigits()
        {
            string text = "";
            for (int i = 0; i < GameSession.Digits.Length; i++)
            {
                if (i < GameSession.RoomsSolved)
                {
                    text += GameSession.Digits[i] + " ";
                }
                else
                {
                    text += "_ ";
                }
            }
            lblCollected.Text = text.Trim();
        }

        private void ShowLockClues()
        {
            List<LockClue> clues = PuzzleBank.BuildLockClues(GameSession.ExitCode);
            string text = "";
            foreach (LockClue clue in clues)
            {
                text += clue.Guess + "  ->  " + clue.Description + "\n";
            }
            lblClues.Text = text.TrimEnd();
        }

        private void UpdateTime()
        {
            lblTime.Text = GameSession.FormatTime(GameSession.TimeLeft);
            progressTime.Value = Math.Clamp(GameSession.TimeLeft, 0, progressTime.Maximum);

            if (GameSession.TimeLeft <= 60)
            {
                lblTime.ForeColor = GameSession.TimeLeft % 2 == 0 ? Color.FromArgb(255, 85, 85) : Color.FromArgb(110, 30, 30);
            }
            else
            {
                lblTime.ForeColor = Color.FromArgb(0, 255, 156);
            }
        }

        private void txtCode_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                CheckCode();
            }
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            CheckCode();
        }

        private void CheckCode()
        {
            string input = txtCode.Text.Trim();

            if (string.IsNullOrEmpty(input))
            {
                lblMessage.Text = "Please type the 5-digit exit code first.";
                txtCode.Focus();
                return;
            }

            if (input.Length != 5 || !input.All(char.IsDigit))
            {
                lblMessage.Text = "The exit code must be exactly 5 digits.";
                txtCode.SelectAll();
                txtCode.Focus();
                return;
            }

            if (!input.OrderBy(c => c).SequenceEqual(exitCode.OrderBy(c => c)))
            {
                lblMessage.Text = "Use only the 5 digits you found, each one once.";
                txtCode.SelectAll();
                txtCode.Focus();
                return;
            }

            if (input == exitCode)
            {
                GameSession.StopTimer();
                GameSession.RoomsSolved++;
                GameDialog.Show("ACCESS GRANTED!\nYou escaped the Cyber Vault!", "Escaped", MessageBoxButtons.OK, MessageBoxIcon.Information);
                GoTo(new ResultForm());
            }
            else
            {
                bool penalty = GameSession.RegisterWrongAnswer();
                if (penalty)
                {
                    lblMessage.Text = "ACCESS DENIED. 3 wrong codes: -30 seconds!";
                }
                else
                {
                    lblMessage.Text = "ACCESS DENIED. Wrong order. Check the clues again.";
                }
                txtCode.SelectAll();
                txtCode.Focus();
            }
        }

        private void OnTimeUp()
        {
            if (!Visible)
            {
                return;
            }
            GoTo(new ResultForm());
        }

        private void GoTo(Form next)
        {
            GameSession.TimeChanged -= UpdateTime;
            GameSession.TimeUp -= OnTimeUp;
            next.FormClosed += (s, args) => Application.Exit();
            next.Show();
            Hide();
        }

        private void FinalRoomForm_FormClosed(object? sender, FormClosedEventArgs e)
        {
            GameSession.TimeChanged -= UpdateTime;
            GameSession.TimeUp -= OnTimeUp;
        }
    }
}