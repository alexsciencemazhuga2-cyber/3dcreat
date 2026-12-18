using NovaEngine.Core.Ecs;
using NovaEngine.Core.Math;
using NovaEngine.Runtime;

namespace NovaEngine.SampleGame;

public sealed class SampleGame
{
    private readonly World _world = new();
    private readonly Entity _cube;
    private readonly RotationSystem _rotationSystem;
    private readonly Application _application = new(new AppConfig());

    public SampleGame()
    {
        _cube = _world.CreateEntity();
        _world.AddComponent(_cube, new Transform(Vector3.Zero, 0f, Vector3.One));
        _rotationSystem = new RotationSystem(_world, 45f);
        _application.Pipeline.AddSystem(_rotationSystem);
    }

    public float RotationDegrees => _world.GetComponent<Transform>(_cube).RotationY;
    public float Steering { get; private set; }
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

    public void SetSteering(float steering) => Steering = System.Math.Clamp(steering, -1f, 1f);

    public void Update(float elapsedSeconds)
    {
        _rotationSystem.DegreesPerSecond = 45f + Steering * 90f;
        _application.RunFrame(elapsedSeconds);
    }
}
