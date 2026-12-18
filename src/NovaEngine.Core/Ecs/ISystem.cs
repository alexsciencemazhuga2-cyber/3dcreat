using NovaEngine.Core.Time;

namespace NovaEngine.Core.Ecs;

public interface ISystem
{
    void Update(GameTime time);
}
