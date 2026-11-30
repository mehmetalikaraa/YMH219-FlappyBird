using System.Drawing.Drawing2D;

namespace FlappyBird;

internal sealed class MainForm : Form
{
    private readonly System.Windows.Forms.Timer timer = new() { Interval = 16 };
    private Flight flight = new();
    private bool started;
    private bool spaceHeld;

    public MainForm()
    {
        Text = "Gece Postası";
        ClientSize = new Size(Flight.Width, 470);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        DoubleBuffered = true;
        KeyPreview = true;
        timer.Tick += (_, _) => Advance();
        KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                Restart();
                e.SuppressKeyPress = true;
            }
            if (e.KeyCode != Keys.Space || spaceHeld) return;
            spaceHeld = true;
            if (!started) Restart();
            if (!flight.Ended) flight.Lift();
        };
        KeyUp += (_, e) => { if (e.KeyCode == Keys.Space) spaceHeld = false; };
        Deactivate += (_, _) => spaceHeld = false;
        FormClosed += (_, _) => timer.Dispose();
    }

    private void Restart()
    {
        if (started && !flight.Ended) return;
        flight = new Flight();
        started = true;
        timer.Start();
        Invalidate();
    }

    private void Advance()
    {
        flight.Tick();
        if (flight.Ended) timer.Stop();
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Color.FromArgb(16, 27, 60));
        using var moon = new SolidBrush(Color.FromArgb(247, 222, 152));
        using var tower = new SolidBrush(Color.FromArgb(40, 110, 124));
        using var low = new SolidBrush(Color.FromArgb(32, 45, 76));
        using var ink = new Pen(Color.FromArgb(133, 213, 204), 2);
        using var title = new Font("Segoe UI", 30, FontStyle.Bold);
        using var medium = new Font("Segoe UI", 14, FontStyle.Bold);
        using var small = new Font("Segoe UI", 11);
        g.FillEllipse(moon, 615, 47, 76, 76);
        for (int i = 0; i < 26; i++)
            g.FillEllipse(moon, (i * 149 + 18) % 750, (i * 61 + 64) % 380, 2, 2);
        foreach (var gate in flight.Gates)
        {
            g.FillRectangle(tower, gate.Upper);
            g.FillRectangle(tower, gate.Lower);
            g.DrawLine(ink, gate.Upper.Left, gate.Upper.Bottom, gate.Upper.Right, gate.Upper.Bottom);
            g.DrawLine(ink, gate.Lower.Left, gate.Lower.Top, gate.Lower.Right, gate.Lower.Top);
        }
        float y = flight.PilotY + Flight.PilotSize / 2f;
        g.FillPolygon(moon, new PointF[] {new(132, y - 14), new(162, y), new(132, y + 14), new(140, y) });
        g.DrawLine(ink, 140, y, 162, y);
        g.FillRectangle(low, 0, Flight.Ground, Flight.Width, 56);
        g.DrawString($"SKOR  {flight.Score}", medium, Brushes.White, 24, 23);
        g.DrawString("BOŞLUK  Yüksel     •     ENTER  Yeni oyun", small, Brushes.WhiteSmoke, 24, 433);
        if (started && !flight.Ended) return;
        g.FillRectangle(low, 208, 141, 344, 134);
        g.DrawRectangle(ink, 208, 141, 344, 134);
        g.DrawString(started ? "Game Over" : "Gece Postası", title, Brushes.White, 230, 158);
        g.DrawString(started ? $"Skor {flight.Score}   |   Enter ile yeniden başla" :
            "Kâğıt uçağı kulelerin arasından geçir.", small, Brushes.WhiteSmoke, 232, 230);
    }
}

