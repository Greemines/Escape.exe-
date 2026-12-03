namespace EscapeExe
{
    public partial class CaesarCipherForm : GameWindow
    {
        private string answer = "";
        private int shift;

        public CaesarCipherForm()
        {
            InitializeComponent();
            Load += CaesarCipherForm_Load;
            FormClosed += CaesarCipherForm_FormClosed;
            btnHint.Click += btnHint_Click;
        }

        private void CaesarCipherForm_Load(object? sender, EventArgs e)
        {
            answer = PuzzleBank.GetCipherWord();
            shift = PuzzleBank.GetCipherShift();
            lblCipher.Text = PuzzleBank.CaesarEncode(answer, shift);

            if (shift == 1)
            {
                lblClue.Text = "Clue: each letter was shifted forward by 1 place.";
            }
            else
            {
                lblClue.Text = "Clue: each letter was shifted forward by " + shift + " places.";
            }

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
            GameDialog.Show("Move each letter BACK by " + shift + " in the alphabet.\nThe word has " + answer.Length + " letters and starts with \"" + answer.Substring(0, 1) + "\".", "Hint (-50 points)", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            string input = txtAnswer.Text.Trim().ToUpper();

            if (string.IsNullOrEmpty(input))
            {
                lblMessage.Text = "Please type the decoded word first.";
                txtAnswer.Focus();
                return;
            }

            if (!input.All(char.IsLetter))
            {
                lblMessage.Text = "Letters only, please.";
                txtAnswer.SelectAll();
                txtAnswer.Focus();
                return;
            }

            if (input == answer)
            {
                GameSession.RoomsSolved++;
                UpdateDigits();
                int digit = GameSession.Digits[GameSession.RoomsSolved - 1];
                GameDialog.Show("Correct! The cipher is cracked.\nDigit found: " + digit, "Room 3 cleared", MessageBoxButtons.OK, MessageBoxIcon.Information);
                GoTo(new LogicGateSwitchesForm());
            }
            else
            {
                bool penalty = GameSession.RegisterWrongAnswer();
                if (penalty)
                {
                    lblMessage.Text = "Wrong word. 3 wrong answers: -30 seconds!";
                }
                else
                {
                    lblMessage.Text = "Wrong word. Try again.";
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

        private void CaesarCipherForm_FormClosed(object? sender, FormClosedEventArgs e)
        {
            GameSession.TimeChanged -= UpdateTime;
            GameSession.TimeUp -= OnTimeUp;
        }
    }
}