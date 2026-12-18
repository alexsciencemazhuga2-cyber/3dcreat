namespace NovaEngine.Core.Ecs;

public readonly struct Query<T> where T : notnull
{
    private readonly ComponentStorage<T> _storage;

    internal Query(ComponentStorage<T> storage) => _storage = storage;

    public int Count => _storage.Count;
    public ReadOnlySpan<Entity> Entities => _storage.Entities;
    public ref T Get(Entity entity) => ref _storage.Get(entity);
}
