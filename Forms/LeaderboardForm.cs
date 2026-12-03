namespace EscapeExe
{
    public partial class LeaderboardForm : GameWindow
    {
        private static readonly Color Gold = Color.FromArgb(255, 215, 0);
        private static readonly Color Silver = Color.FromArgb(200, 205, 215);
        private static readonly Color Bronze = Color.FromArgb(205, 127, 50);

        public LeaderboardForm()
        {
            InitializeComponent();
            Load += LeaderboardForm_Load;
        }

        private void LeaderboardForm_Load(object? sender, EventArgs e)
        {
            StyleGrid();
            AddColumns();
            LoadTopTen();
        }

        private void StyleGrid()
        {
            dgvScores.EnableHeadersVisualStyles = false;
            dgvScores.GridColor = Color.FromArgb(40, 45, 55);
            dgvScores.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvScores.ColumnHeadersHeight = 35;
            dgvScores.RowTemplate.Height = 28;

            dgvScores.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(22, 27, 34);
            dgvScores.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(0, 255, 156);
            dgvScores.ColumnHeadersDefaultCellStyle.Font = new Font("Consolas", 11F, FontStyle.Bold);
            dgvScores.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgvScores.DefaultCellStyle.BackColor = Color.FromArgb(13, 17, 23);
            dgvScores.DefaultCellStyle.ForeColor = Color.FromArgb(200, 200, 200);
            dgvScores.DefaultCellStyle.Font = new Font("Consolas", 11F);
            dgvScores.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 90, 60);
            dgvScores.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvScores.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        }

        private void AddColumns()
        {
            dgvScores.Columns.Clear();
            dgvScores.Columns.Add("colRank", "#");
            dgvScores.Columns.Add("colName", "Player");
            dgvScores.Columns.Add("colScore", "Best Score");
            dgvScores.Columns.Add("colTime", "Time");
            dgvScores.Columns.Add("colResult", "Result");
            dgvScores.Columns.Add("colDate", "Date");

            dgvScores.Columns["colRank"].FillWeight = 50;
            dgvScores.Columns["colName"].FillWeight = 130;
            dgvScores.Columns["colScore"].FillWeight = 80;
            dgvScores.Columns["colTime"].FillWeight = 70;
            dgvScores.Columns["colResult"].FillWeight = 90;
            dgvScores.Columns["colDate"].FillWeight = 90;

            foreach (DataGridViewColumn column in dgvScores.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
            }
        }

        private static string RankText(int rank)
        {
            if (rank == 1)
            {
                return "1st";
            }
            if (rank == 2)
            {
                return "2nd";
            }
            if (rank == 3)
            {
                return "3rd";
            }
            return rank + "th";
        }

        private static Color? MedalColor(int rank)
        {
            if (rank == 1)
            {
                return Gold;
            }
            if (rank == 2)
            {
                return Silver;
            }
            if (rank == 3)
            {
                return Bronze;
            }
            return null;
        }

        private void LoadTopTen()
        {
            List<ScoreEntry> topTen = ScoreManager.GetTopTen();

            if (topTen.Count == 0)
            {
                dgvScores.Visible = false;
                lblEmpty.Visible = true;
                return;
            }

            dgvScores.Visible = true;
            lblEmpty.Visible = false;
            dgvScores.Rows.Clear();

            for (int i = 0; i < topTen.Count; i++)
            {
                ScoreEntry entry = topTen[i];
                int rank = i + 1;
                string result = entry.Escaped ? "Escaped" : "Game Over";

                int row = dgvScores.Rows.Add(
                    RankText(rank),
                    entry.Name,
                    entry.Score,
                    GameSession.FormatTime(entry.TimeTakenSeconds),
                    result,
                    entry.Date.ToString("dd-MMM-yy"));

                DataGridViewRow gridRow = dgvScores.Rows[row];
                Color? medal = MedalColor(rank);

                if (medal.HasValue)
                {
                    Font bold = new Font("Consolas", 11F, FontStyle.Bold);
                    gridRow.Cells["colRank"].Style.ForeColor = medal.Value;
                    gridRow.Cells["colRank"].Style.Font = bold;
                    gridRow.Cells["colName"].Style.ForeColor = medal.Value;
                    gridRow.Cells["colName"].Style.Font = bold;
                    gridRow.Cells["colScore"].Style.ForeColor = medal.Value;
                    gridRow.Cells["colScore"].Style.Font = bold;
                }

                if (entry.Escaped)
                {
                    gridRow.Cells["colResult"].Style.ForeColor = Color.FromArgb(0, 255, 156);
                }
                else
                {
                    gridRow.Cells["colResult"].Style.ForeColor = Color.FromArgb(255, 85, 85);
                }
            }

            dgvScores.ClearSelection();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}