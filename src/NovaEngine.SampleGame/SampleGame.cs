using NovaEngine.Core.Ecs;
using NovaEngine.Core.Math;
using NovaEngine.Core.Time;

namespace NovaEngine.SampleGame;

public sealed class SampleGame
{
    private readonly World _world = new();
    private readonly Entity _cube;
    private readonly RotationSystem _rotationSystem;
    private readonly GameTime _time = new();

    public SampleGame()
    {
        _cube = _world.CreateEntity();
        _world.AddComponent(_cube, new Transform(Vector3.Zero, 0f, Vector3.One));
        _rotationSystem = new RotationSystem(_world, 45f);
    }

    public float RotationDegrees => _world.GetComponent<Transform>(_cube).RotationY;
    public int Width { get; private set; } = 1;
    public int Height { get; private set; } = 1;

    public void Resize(int width, int height)
    {
        if (width <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(width));
        }
        if (height <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(height));
        }
        Width = width;
        Height = height;
    }

    public void Update(float elapsedSeconds)
    {
        _time.Advance(TimeSpan.FromSeconds(MathF.Max(0f, elapsedSeconds)));
        _rotationSystem.Update(_time);
    }
}
