namespace EscapeExe
{
    partial class StartForm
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
            components = new System.ComponentModel.Container();
            lblTitle = new Label();
            lblSubtitle = new Label();
            lblTerminal = new Label();
            lblName = new Label();
            txtName = new TextBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            btnPlay = new Button();
            btnLeaderboard = new Button();
            btnExit = new Button();
            bootTimer = new System.Windows.Forms.Timer(components);
            SuspendLayout();

            lblTitle.Font = new Font("Consolas", 36F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(0, 255, 156);
            lblTitle.Location = new Point(0, 25);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(800, 70);
            lblTitle.Text = "Escape.exe";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;

            lblSubtitle.Font = new Font("Consolas", 10F);
            lblSubtitle.ForeColor = Color.FromArgb(200, 200, 200);
            lblSubtitle.Location = new Point(0, 95);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(800, 25);
            lblSubtitle.Text = "Trapped inside a locked cyber vault. Crack the codes, beat the clock, find the exit.";
            lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;

            lblTerminal.BackColor = Color.FromArgb(22, 27, 34);
            lblTerminal.BorderStyle = BorderStyle.FixedSingle;
            lblTerminal.Font = new Font("Consolas", 10F);
            lblTerminal.ForeColor = Color.FromArgb(0, 255, 156);
            lblTerminal.Location = new Point(150, 132);
            lblTerminal.Name = "lblTerminal";
            lblTerminal.Padding = new Padding(10, 8, 10, 8);
            lblTerminal.Size = new Size(500, 118);
            lblTerminal.TextAlign = ContentAlignment.TopLeft;

            lblName.AutoSize = true;
            lblName.Font = new Font("Consolas", 12F);
            lblName.ForeColor = Color.FromArgb(0, 255, 156);
            lblName.Location = new Point(250, 265);
            lblName.Name = "lblName";
            lblName.Text = "> enter player name:";

            txtName.BackColor = Color.FromArgb(22, 27, 34);
            txtName.BorderStyle = BorderStyle.FixedSingle;
            txtName.Font = new Font("Consolas", 14F);
            txtName.ForeColor = Color.FromArgb(0, 255, 156);
            txtName.Location = new Point(250, 292);
            txtName.MaxLength = 20;
            txtName.Name = "txtName";
            txtName.Size = new Size(300, 30);
            txtName.TabIndex = 0;

            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Consolas", 12F);
            lblEmail.ForeColor = Color.FromArgb(0, 255, 156);
            lblEmail.Location = new Point(250, 335);
            lblEmail.Name = "lblEmail";
            lblEmail.Text = "> enter email:";

            txtEmail.BackColor = Color.FromArgb(22, 27, 34);
            txtEmail.BorderStyle = BorderStyle.FixedSingle;
            txtEmail.Font = new Font("Consolas", 14F);
            txtEmail.ForeColor = Color.FromArgb(0, 255, 156);
            txtEmail.Location = new Point(250, 362);
            txtEmail.MaxLength = 60;
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(300, 30);
            txtEmail.TabIndex = 1;

            btnPlay.BackColor = Color.FromArgb(22, 27, 34);
            btnPlay.FlatAppearance.BorderColor = Color.FromArgb(0, 255, 156);
            btnPlay.FlatStyle = FlatStyle.Flat;
            btnPlay.Font = new Font("Consolas", 12F, FontStyle.Bold);
            btnPlay.ForeColor = Color.FromArgb(0, 255, 156);
            btnPlay.Location = new Point(310, 415);
            btnPlay.Name = "btnPlay";
            btnPlay.Size = new Size(180, 45);
            btnPlay.TabIndex = 2;
            btnPlay.Text = "PLAY";
            btnPlay.UseVisualStyleBackColor = false;
            btnPlay.Click += btnPlay_Click;

            btnLeaderboard.BackColor = Color.FromArgb(22, 27, 34);
            btnLeaderboard.FlatAppearance.BorderColor = Color.FromArgb(0, 255, 156);
            btnLeaderboard.FlatStyle = FlatStyle.Flat;
            btnLeaderboard.Font = new Font("Consolas", 12F, FontStyle.Bold);
            btnLeaderboard.ForeColor = Color.FromArgb(0, 255, 156);
            btnLeaderboard.Location = new Point(310, 470);
            btnLeaderboard.Name = "btnLeaderboard";
            btnLeaderboard.Size = new Size(180, 45);
            btnLeaderboard.TabIndex = 3;
            btnLeaderboard.Text = "LEADERBOARD";
            btnLeaderboard.UseVisualStyleBackColor = false;
            btnLeaderboard.Click += btnLeaderboard_Click;

            btnExit.BackColor = Color.FromArgb(22, 27, 34);
            btnExit.FlatAppearance.BorderColor = Color.FromArgb(0, 255, 156);
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.Font = new Font("Consolas", 12F, FontStyle.Bold);
            btnExit.ForeColor = Color.FromArgb(0, 255, 156);
            btnExit.Location = new Point(310, 525);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(180, 45);
            btnExit.TabIndex = 4;
            btnExit.Text = "EXIT";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;

            bootTimer.Interval = 20;
            bootTimer.Tick += bootTimer_Tick;

            AcceptButton = btnPlay;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(13, 17, 23);
            ClientSize = new Size(800, 595);
            Controls.Add(lblTitle);
            Controls.Add(lblSubtitle);
            Controls.Add(lblTerminal);
            Controls.Add(lblName);
            Controls.Add(txtName);
            Controls.Add(lblEmail);
            Controls.Add(txtEmail);
            Controls.Add(btnPlay);
            Controls.Add(btnLeaderboard);
            Controls.Add(btnExit);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "StartForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Escape.exe - The Cyber Vault";
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTitle;
        private Label lblSubtitle;
        private Label lblTerminal;
        private Label lblName;
        private TextBox txtName;
        private Label lblEmail;
        private TextBox txtEmail;
        private Button btnPlay;
        private Button btnLeaderboard;
        private Button btnExit;
        private System.Windows.Forms.Timer bootTimer;
    }
}