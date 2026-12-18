namespace NovaEngine.Core.Time;

public sealed class GameTime
{
    public TimeSpan Elapsed { get; private set; }
    public float ElapsedSeconds => (float)Elapsed.TotalSeconds;
    public float TimeScale { get; set; } = 1f;

    public void Advance(TimeSpan elapsed)
    {
        if (elapsed < TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(nameof(elapsed));
        }
        double scale = System.Math.Max(0f, TimeScale);
        Elapsed = TimeSpan.FromTicks((long)(elapsed.Ticks * scale));
    }
}
