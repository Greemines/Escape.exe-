namespace EscapeExe
{
    public class CreditsForm : Form
    {
        public CreditsForm()
        {
            Text = "Credits";
            ClientSize = new Size(560, 380);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Color.FromArgb(11, 16, 32);
            KeyPreview = true;
            KeyDown += (s, e) => { if (e.KeyCode == Keys.Escape) Close(); };

            var title = new Label
            {
                Text = GameInfo.Title,
                Font = new Font("Consolas", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(45, 212, 191),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 70
            };

            var lines = new List<string>
            {
                "> credits --show",
                "",
                GameInfo.Team
            };
            lines.AddRange(GameInfo.Members);
            lines.Add("");
            lines.Add(GameInfo.Course);
            lines.Add(GameInfo.University);
            lines.Add("");
            lines.Add(GameInfo.Repository);
            lines.Add("version " + GameInfo.Version);

            var body = new Label
            {
                Text = string.Join(Environment.NewLine, lines),
                Font = new Font("Consolas", 11),
                ForeColor = Color.FromArgb(57, 255, 20),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Fill
            };

            var close = new Button
            {
                Text = "CLOSE",
                Font = new Font("Consolas", 11, FontStyle.Bold),
                ForeColor = Color.FromArgb(45, 212, 191),
                BackColor = Color.FromArgb(20, 28, 52),
                FlatStyle = FlatStyle.Flat,
                Dock = DockStyle.Bottom,
                Height = 45,
                Cursor = Cursors.Hand
            };
            close.FlatAppearance.BorderColor = Color.FromArgb(45, 212, 191);
            close.Click += (s, e) => Close();

            Controls.Add(body);
            Controls.Add(close);
            Controls.Add(title);
        }
    }
}