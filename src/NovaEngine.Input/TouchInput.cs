using NovaEngine.Core.Math;

namespace NovaEngine.Input;

public readonly struct TouchInput
{
    public TouchInput(int id, Vector2 position, Vector2 delta, bool isDown)
    {
        Id = id;
        Position = position;
        Delta = delta;
        IsDown = isDown;
    }

    public int Id { get; }
    public Vector2 Position { get; }
    public Vector2 Delta { get; }
    public bool IsDown { get; }
}
