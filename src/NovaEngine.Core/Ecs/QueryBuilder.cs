namespace NovaEngine.Core.Ecs;

public sealed class QueryBuilder
{
    private readonly World _world;
    private readonly List<Type> _componentTypes = new();

    internal QueryBuilder(World world) => _world = world;

    public QueryBuilder With<T>() where T : notnull
    {
        _componentTypes.Add(typeof(T));
        return this;
    }

    public EntityQuery Build() => new(_world, _componentTypes.ToArray());
}
