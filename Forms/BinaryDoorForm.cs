namespace EscapeExe
{
    public partial class BinaryDoorForm : GameWindow
    {
        private int answer;

        public BinaryDoorForm()
        {
            InitializeComponent();
            Load += BinaryDoorForm_Load;
            FormClosed += BinaryDoorForm_FormClosed;
            btnHint.Click += btnHint_Click;
        }

        private void BinaryDoorForm_Load(object? sender, EventArgs e)
        {
            answer = PuzzleBank.GenerateBinaryNumber();
            lblBinary.Text = PuzzleBank.ToFourBitBinary(answer);

            GameSession.ResetWrongAnswers();
            lblPlayer.Text = "Player: " + GameSession.PlayerName;
            progressTime.Maximum = GameSession.TotalSeconds;
            UpdateTime();
            UpdateDigits();
            UpdateHintButton();

            GameSession.TimeChanged += UpdateTime;
            GameSession.TimeUp += OnTimeUp;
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

        private void UpdateDigits()
        {
            string text = "Found:";
            for (int i = 0; i < GameSession.Digits.Length; i++)
            {
                if (i < GameSession.RoomsSolved)
                {
                    text += " " + GameSession.Digits[i];
                }
                else
                {
                    text += " _";
                }
            }
            lblDigits.Text = text;
        }

        private void UpdateHintButton()
        {
            btnHint.Text = "HINT (" + GameSession.HintsLeft + ")";
            btnHint.Enabled = GameSession.HintsLeft > 0;
        }

        private void btnHint_Click(object? sender, EventArgs e)
        {
            if (!GameSession.TryUseHint())
            {
                lblMessage.Text = "No hints left.";
                UpdateHintButton();
                return;
            }

            UpdateHintButton();
            string evenOdd = answer % 2 == 0 ? "EVEN" : "ODD";
            GameDialog.Show("From left to right the places are worth 8, 4, 2, 1.\nAdd the values where the door shows a 1.\nThe answer is an " + evenOdd + " number.", "Hint (-50 points)", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void txtAnswer_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                CheckAnswer();
            }
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            CheckAnswer();
        }

        private void CheckAnswer()
        {
            string input = txtAnswer.Text.Trim();

            if (string.IsNullOrEmpty(input))
            {
                lblMessage.Text = "Please type a number first.";
                txtAnswer.Focus();
                return;
            }

            if (!int.TryParse(input, out int number))
            {
                lblMessage.Text = "Numbers only, please.";
                txtAnswer.SelectAll();
                txtAnswer.Focus();
                return;
            }

            if (number == answer)
            {
                GameSession.RoomsSolved++;
                UpdateDigits();
                int digit = GameSession.Digits[GameSession.RoomsSolved - 1];
                GameDialog.Show("Correct! The door unlocks.\nDigit found: " + digit, "Room 1 cleared", MessageBoxButtons.OK, MessageBoxIcon.Information);
                GoTo(new MissingKeywordForm());
            }
            else
            {
                bool penalty = GameSession.RegisterWrongAnswer();
                if (penalty)
                {
                    lblMessage.Text = "Wrong number. 3 wrong answers: -30 seconds!";
                }
                else
                {
                    lblMessage.Text = "Wrong number. Try again.";
                }
                txtAnswer.SelectAll();
                txtAnswer.Focus();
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

        private void BinaryDoorForm_FormClosed(object? sender, FormClosedEventArgs e)
        {
            GameSession.TimeChanged -= UpdateTime;
            GameSession.TimeUp -= OnTimeUp;
        }
    }
}