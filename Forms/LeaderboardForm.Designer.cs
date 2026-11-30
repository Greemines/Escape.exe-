namespace EscapeExe
{
    partial class LeaderboardForm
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
            dgvScores = new DataGridView();
            lblEmpty = new Label();
            btnBack = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvScores).BeginInit();
            SuspendLayout();

            lblTitle.Font = new Font("Consolas", 24F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(0, 255, 156);
            lblTitle.Location = new Point(0, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(800, 45);
            lblTitle.Text = "LEADERBOARD - TOP 10";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;

            lblSubtitle.Font = new Font("Consolas", 10F);
            lblSubtitle.ForeColor = Color.FromArgb(200, 200, 200);
            lblSubtitle.Location = new Point(0, 65);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(800, 20);
            lblSubtitle.Text = "Ranked by score. Ties are broken by the faster time.";
            lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;

            dgvScores.AllowUserToAddRows = false;
            dgvScores.AllowUserToDeleteRows = false;
            dgvScores.AllowUserToResizeRows = false;
            dgvScores.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvScores.BackgroundColor = Color.FromArgb(13, 17, 23);
            dgvScores.BorderStyle = BorderStyle.None;
            dgvScores.Location = new Point(40, 100);
            dgvScores.MultiSelect = false;
            dgvScores.Name = "dgvScores";
            dgvScores.ReadOnly = true;
            dgvScores.RowHeadersVisible = false;
            dgvScores.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvScores.Size = new Size(720, 280);
            dgvScores.TabIndex = 0;

            lblEmpty.Font = new Font("Consolas", 12F, FontStyle.Italic);
            lblEmpty.ForeColor = Color.FromArgb(255, 170, 60);
            lblEmpty.Location = new Point(0, 220);
            lblEmpty.Name = "lblEmpty";
            lblEmpty.Size = new Size(800, 30);
            lblEmpty.Text = "No scores yet. Play a game to get on the board!";
            lblEmpty.TextAlign = ContentAlignment.MiddleCenter;
            lblEmpty.Visible = false;

            btnBack.BackColor = Color.FromArgb(22, 27, 34);
            btnBack.FlatAppearance.BorderColor = Color.FromArgb(0, 255, 156);
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Consolas", 12F, FontStyle.Bold);
            btnBack.ForeColor = Color.FromArgb(0, 255, 156);
            btnBack.Location = new Point(310, 395);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(180, 45);
            btnBack.TabIndex = 1;
            btnBack.Text = "BACK";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(13, 17, 23);
            ClientSize = new Size(800, 460);
            Controls.Add(lblTitle);
            Controls.Add(lblSubtitle);
            Controls.Add(lblEmpty);
            Controls.Add(dgvScores);
            Controls.Add(btnBack);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "LeaderboardForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Escape.exe - Leaderboard";
            ((System.ComponentModel.ISupportInitialize)dgvScores).EndInit();
            ResumeLayout(false);
        }

        private Label lblTitle;
        private Label lblSubtitle;
        private DataGridView dgvScores;
        private Label lblEmpty;
        private Button btnBack;
    }
}