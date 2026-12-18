using NovaEngine.Core.Time;

namespace NovaEngine.Core.Ecs;

public abstract class SystemBase : ISystem
{
    public abstract void Update(GameTime time);
}
