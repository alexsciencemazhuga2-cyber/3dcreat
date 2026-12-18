using NovaEngine.Core.Ecs;
using NovaEngine.Core.Time;

namespace NovaEngine.Runtime;

public sealed class UpdatePipeline
{
    private readonly List<ISystem> _systems = new();
    private readonly List<IFixedSystem> _fixedSystems = new();
    private readonly FixedTimestep _fixedTimestep;

    public UpdatePipeline(float fixedDeltaTime) => _fixedTimestep = new FixedTimestep(fixedDeltaTime);

    public GameTime Time { get; } = new();
    public float TimeScale { get => Time.TimeScale; set => Time.TimeScale = value; }
    public IReadOnlyList<ISystem> Systems => _systems;
    public IReadOnlyList<IFixedSystem> FixedSystems => _fixedSystems;

    public void AddSystem(ISystem system)
    {
        ArgumentNullException.ThrowIfNull(system);
        _systems.Add(system);
    }

    public bool RemoveSystem(ISystem system) => _systems.Remove(system);

    public void AddFixedSystem(IFixedSystem system)
    {
        ArgumentNullException.ThrowIfNull(system);
        _fixedSystems.Add(system);
    }

    public bool RemoveFixedSystem(IFixedSystem system) => _fixedSystems.Remove(system);

    public void Advance(float elapsedSeconds)
    {
        if (elapsedSeconds < 0f)
        {
            throw new ArgumentOutOfRangeException(nameof(elapsedSeconds));
        }
        Time.Advance(TimeSpan.FromSeconds(elapsedSeconds));
        float scaledElapsed = Time.ElapsedSeconds;
        _fixedTimestep.Advance(scaledElapsed, delta =>
        {
            foreach (IFixedSystem system in _fixedSystems)
            {
                system.FixedUpdate(delta);
            }
        });
        foreach (ISystem system in _systems)
        {
            system.Update(Time);
        }
    }
}
