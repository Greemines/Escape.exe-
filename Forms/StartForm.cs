using System.Text.RegularExpressions;

namespace EscapeExe
{
    public partial class StartForm : GameWindow
    {
        private int bootIndex;

        public StartForm()
        {
            InitializeComponent();
            VisibleChanged += StartForm_VisibleChanged;
        }

        private string BootText
        {
            get
            {
                return "> escape.exe --start\n" +
                       "[system] door status ......... LOCKED\n" +
                       "[system] rooms to clear ...... 5 + final\n" +
                       "[system] time limit .......... " + GameSession.FormatTime(GameSession.TotalSeconds) + "\n" +
                       "[system] awaiting player ..... READY";
            }
        }

        private void StartForm_VisibleChanged(object? sender, EventArgs e)
        {
            if (Visible)
            {
                StartBootAnimation();
            }
            else
            {
                bootTimer.Stop();
            }
        }

        private void StartBootAnimation()
        {
            bootIndex = 0;
            lblTerminal.Text = "";
            bootTimer.Start();
        }

        private void bootTimer_Tick(object? sender, EventArgs e)
        {
            string text = BootText;
            bootIndex += 2;

            if (bootIndex >= text.Length)
            {
                lblTerminal.Text = text;
                bootTimer.Stop();
                txtName.Focus();
                return;
            }

            lblTerminal.Text = text.Substring(0, bootIndex) + "█";
        }

        private static bool IsValidEmail(string email)
        {
            return Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[A-Za-z]{2,}$");
        }

        private void btnPlay_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string email = txtEmail.Text.Trim();

            if (string.IsNullOrEmpty(name))
            {
                GameDialog.Show("Please enter your name to start.", "Name required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return;
            }

            if (string.IsNullOrEmpty(email))
            {
                GameDialog.Show("Please enter your email.\nIt keeps your best score on the leaderboard.", "Email required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return;
            }

            if (!IsValidEmail(email))
            {
                GameDialog.Show("That doesn't look like a valid email.\nExample: ali@gmail.com", "Invalid email", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.SelectAll();
                txtEmail.Focus();
                return;
            }

            bootTimer.Stop();
            GameSession.StartNewGame(name, email.ToLower());

            BinaryDoorForm room1 = new BinaryDoorForm();
            room1.FormClosed += (s, args) => Application.Exit();
            room1.Show();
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