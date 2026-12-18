using NovaEngine.Core.Ecs;
using NovaEngine.Core.Math;
using NovaEngine.Core.Time;

namespace NovaEngine.SampleGame;

public sealed class RotationSystem : SystemBase
{
    private readonly World _world;

    public RotationSystem(World world, float degreesPerSecond)
    {
        _world = world;
        DegreesPerSecond = degreesPerSecond;
    }

    public float DegreesPerSecond { get; set; }

    public override void Update(GameTime time)
    {
        Query<Transform> query = _world.Query<Transform>();
        foreach (Entity entity in query.Entities)
        {
            ref Transform transform = ref query.Get(entity);
            transform.RotationY = Mathf.Repeat(transform.RotationY + DegreesPerSecond * time.ElapsedSeconds, 360f);
        }
    }
}
