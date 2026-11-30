namespace FlappyBird;

internal sealed class Flight
{
    public const int Width = 760, Ground = 414, PilotX = 132, PilotSize = 30;
    private const int Spacing = 234;
    public Gate[] Gates { get; } = [new(490, 211), new(724, 176), new(958, 238)];
    public float PilotY { get; private set; } = 190;
    public float Velocity { get; private set; }
    public int Score { get; private set; }
    public bool Ended { get; private set; }
    public float Speed => Math.Min(6.2f, 3.5f + Score * 0.15f);

    public void Lift() => Velocity = -6.4f;

    public void Tick()
    {
        if (Ended) return;
        Velocity += 0.34f;
        PilotY = Math.Max(0, PilotY + Velocity);
        if (PilotY == 0) Velocity = 0;
        var pilot = new RectangleF(PilotX, PilotY, PilotSize, PilotSize);
        foreach (var gate in Gates)
        {
            gate.X -= Speed;
            if (pilot.IntersectsWith(gate.Upper) || pilot.IntersectsWith(gate.Lower))
            {
                Ended = true;
                return;
            }
            if (!gate.Counted && gate.X + Gate.Width < PilotX)
            {
                gate.Counted = true;
                Score++;
            }
            if (gate.X + Gate.Width < 0)
            {
                gate.X = Gates.Max(g => g.X) + Spacing;
                gate.Center = Random.Shared.Next(145, 270);
                gate.Counted = false;
            }
        }
        Ended = PilotY + PilotSize >= Ground;
    }
}

internal sealed class Gate(float x, int center)
{
    public const int Width = 62, HalfGap = 77;
    public float X { get; set; } = x;
    public int Center { get; set; } = center;
    public bool Counted { get; set; }
    public RectangleF Upper => new(X, 0, Width, Center - HalfGap);
    public RectangleF Lower => new(X, Center + HalfGap, Width, Flight.Ground - Center - HalfGap);
}
