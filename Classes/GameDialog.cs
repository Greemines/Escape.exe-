namespace EscapeExe;

public static class GameDialog
{
    private static readonly Color Background = Color.FromArgb(13, 17, 23);
    private static readonly Color Panel = Color.FromArgb(22, 27, 34);
    private static readonly Color Green = Color.FromArgb(0, 255, 156);
    private static readonly Color Orange = Color.FromArgb(255, 170, 60);
    private static readonly Color Red = Color.FromArgb(255, 85, 85);

    public static DialogResult Show(string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon)
    {
        Color accent = GetAccent(caption, icon);
        PlaySound(caption, icon);

        using Form dialog = new Form();
        dialog.FormBorderStyle = FormBorderStyle.None;
        dialog.StartPosition = FormStartPosition.CenterParent;
        dialog.BackColor = accent;
        dialog.ClientSize = new Size(480, 250);
        dialog.ShowInTaskbar = false;
        dialog.Padding = new Padding(2);

        Panel inner = new Panel();
        inner.Dock = DockStyle.Fill;
        inner.BackColor = Background;
        dialog.Controls.Add(inner);

        Label lblTitle = new Label();
        lblTitle.Text = caption.ToUpper();
        lblTitle.Font = new Font("Consolas", 18F, FontStyle.Bold);
        lblTitle.ForeColor = accent;
        lblTitle.Location = new Point(20, 20);
        lblTitle.Size = new Size(436, 40);
        lblTitle.TextAlign = ContentAlignment.MiddleCenter;

        Label lblText = new Label();
        lblText.Text = text;
        lblText.Font = new Font("Consolas", 11F);
        lblText.ForeColor = Color.FromArgb(220, 220, 220);
        lblText.Location = new Point(20, 70);
        lblText.Size = new Size(436, 100);
        lblText.TextAlign = ContentAlignment.MiddleCenter;

        Button btnOk = new Button();
        btnOk.Text = "OK";
        btnOk.Font = new Font("Consolas", 12F, FontStyle.Bold);
        btnOk.ForeColor = accent;
        btnOk.BackColor = Panel;
        btnOk.FlatStyle = FlatStyle.Flat;
        btnOk.FlatAppearance.BorderColor = accent;
        btnOk.Size = new Size(140, 40);
        btnOk.Location = new Point(168, 185);
        btnOk.DialogResult = DialogResult.OK;

        inner.Controls.Add(lblTitle);
        inner.Controls.Add(lblText);
        inner.Controls.Add(btnOk);
        dialog.AcceptButton = btnOk;
        dialog.CancelButton = btnOk;

        Form? owner = Form.ActiveForm;
        if (owner != null)
        {
            return dialog.ShowDialog(owner);
        }

        dialog.StartPosition = FormStartPosition.CenterScreen;
        return dialog.ShowDialog();
    }

    private static Color GetAccent(string caption, MessageBoxIcon icon)
    {
        if (caption.StartsWith("Hint"))
        {
            return Orange;
        }
        if (icon == MessageBoxIcon.Warning)
        {
            return Orange;
        }
        if (icon == MessageBoxIcon.Error)
        {
            return Red;
        }
        return Green;
    }

    private static void PlaySound(string caption, MessageBoxIcon icon)
    {
        if (caption == "Escaped")
        {
            GameSounds.Escape();
        }
        else if (caption.StartsWith("Hint"))
        {
            GameSounds.Hint();
        }
        else if (icon == MessageBoxIcon.Warning)
        {
            GameSounds.Wrong();
        }
        else if (icon == MessageBoxIcon.Error)
        {
            GameSounds.GameOver();
        }
        else
        {
            GameSounds.Correct();
        }
    }
}