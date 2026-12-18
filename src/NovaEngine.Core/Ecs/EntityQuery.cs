namespace NovaEngine.Core.Ecs;

public sealed class EntityQuery
{
    private readonly World _world;
    private readonly IReadOnlyList<Type> _componentTypes;

    internal EntityQuery(World world, IReadOnlyList<Type> componentTypes)
    {
        _world = world;
        _componentTypes = componentTypes;
    }

    public IEnumerable<Entity> Enumerate()
    {
        foreach (Entity entity in _world.Entities)
        {
            bool matches = true;
            foreach (Type componentType in _componentTypes)
            {
                IComponentStorage? storage = _world.FindStorage(componentType);
                if (storage is null || !storage.Contains(entity))
                {
                    matches = false;
                    break;
                }
            }
            if (matches)
            {
                yield return entity;
            }
        }
    }
}
