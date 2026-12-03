namespace EscapeExe;

public class GameWindow : Form
{
    private static readonly string[] Stops = { "R1", "R2", "R3", "R4", "R5", "EXIT" };
    private static readonly Color Done = Color.FromArgb(0, 255, 156);
    private static readonly Color Current = Color.FromArgb(255, 170, 60);
    private static readonly Color Locked = Color.FromArgb(90, 95, 105);

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);

        if (IsRoom())
        {
            AddProgressMap();
        }
    }

    private bool IsRoom()
    {
        return this is BinaryDoorForm
            || this is MissingKeywordForm
            || this is CaesarCipherForm
            || this is LogicGateSwitchesForm
            || this is AlgorithmTraceForm
            || this is FinalRoomForm;
    }

    private void AddProgressMap()
    {
        Control? progress = Controls["progressTime"];
        if (progress == null)
        {
            return;
        }

        FlowLayoutPanel map = new FlowLayoutPanel();
        map.AutoSize = true;
        map.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        map.WrapContents = false;
        map.BackColor = BackColor;
        map.Margin = new Padding(0);
        map.Padding = new Padding(0);

        int current = Math.Min(GameSession.RoomsSolved, Stops.Length - 1);

        for (int i = 0; i < Stops.Length; i++)
        {
            Label stop = new Label();
            stop.AutoSize = true;
            stop.Margin = new Padding(0);
            stop.Font = new Font("Consolas", 9F, FontStyle.Bold);

            if (i < current)
            {
                stop.Text = Stops[i];
                stop.ForeColor = Done;
            }
            else if (i == current)
            {
                stop.Text = "[" + Stops[i] + "]";
                stop.ForeColor = Current;
            }
            else
            {
                stop.Text = Stops[i];
                stop.ForeColor = Locked;
            }

            map.Controls.Add(stop);

            if (i < Stops.Length - 1)
            {
                Label arrow = new Label();
                arrow.AutoSize = true;
                arrow.Margin = new Padding(0);
                arrow.Font = new Font("Consolas", 9F, FontStyle.Bold);
                arrow.ForeColor = Locked;
                arrow.Text = " > ";
                map.Controls.Add(arrow);
            }
        }

        Controls.Add(map);

        Size size = map.PreferredSize;
        int x = progress.Right - size.Width;
        int y = progress.Top - size.Height - 6;
        map.Location = new Point(x, y);
        map.BringToFront();
    }
}