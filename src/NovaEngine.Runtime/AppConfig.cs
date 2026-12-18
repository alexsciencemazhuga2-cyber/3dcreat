namespace NovaEngine.Runtime;

public sealed class AppConfig
{
    public string Name { get; set; } = "NovaEngine";
    public float FixedDeltaTime { get; set; } = 0.02f;
    public float MaxFrameTime { get; set; } = 0.25f;
    public float TimeScale { get; set; } = 1f;

    public AppConfig Validate()
    {
        if (string.IsNullOrWhiteSpace(Name))
        {
            throw new InvalidOperationException("Application name cannot be empty.");
        }
        if (FixedDeltaTime <= 0f)
        {
            throw new InvalidOperationException("FixedDeltaTime must be positive.");
        }
        if (MaxFrameTime <= 0f)
        {
            throw new InvalidOperationException("MaxFrameTime must be positive.");
        }
        if (TimeScale < 0f)
        {
            throw new InvalidOperationException("TimeScale cannot be negative.");
        }
        return this;
    }
}
