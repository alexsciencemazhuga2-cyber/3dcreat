namespace NovaEngine.Core.Ecs;

public sealed class World
{
    private readonly Dictionary<Type, IComponentStorage> _storages = new();
    private readonly HashSet<Entity> _alive = new();
    private readonly Dictionary<uint, uint> _versions = new();
    private readonly Queue<uint> _recycledIds = new();
    private uint _nextId = 1;

    public IEnumerable<Entity> Entities => _alive;

    public Entity CreateEntity()
    {
        uint id = _recycledIds.Count > 0 ? _recycledIds.Dequeue() : _nextId++;
        uint version = _versions.TryGetValue(id, out uint existingVersion) ? existingVersion + 1 : 1;
        _versions[id] = version;
        Entity entity = new(id, version);
        _alive.Add(entity);
        return entity;
    }

    public void DestroyEntity(Entity entity)
    {
        EnsureAlive(entity);
        foreach (IComponentStorage storage in _storages.Values)
        {
            storage.Remove(entity);
        }
        _alive.Remove(entity);
        _recycledIds.Enqueue(entity.Id);
    }

    public ref T AddComponent<T>(Entity entity, T component) where T : notnull
    {
        EnsureAlive(entity);
        ComponentStorage<T> storage = GetOrCreateStorage<T>();
        storage.Add(entity, component);
        return ref storage.Get(entity);
    }

    public ref T GetComponent<T>(Entity entity) where T : notnull
    {
        EnsureAlive(entity);
        return ref GetOrCreateStorage<T>().Get(entity);
    }

    public bool RemoveComponent<T>(Entity entity) where T : notnull
    {
        EnsureAlive(entity);
        return GetOrCreateStorage<T>().Remove(entity);
    }

    public bool HasComponent<T>(Entity entity) where T : notnull
    {
        EnsureAlive(entity);
        return GetOrCreateStorage<T>().Contains(entity);
    }

    public Query<T> Query<T>() where T : notnull => new(GetOrCreateStorage<T>());

    public QueryBuilder QueryBuilder() => new(this);

    internal IComponentStorage? FindStorage(Type componentType) => _storages.TryGetValue(componentType, out IComponentStorage? storage) ? storage : null;

    private ComponentStorage<T> GetOrCreateStorage<T>() where T : notnull
    {
        Type componentType = typeof(T);
        if (!_storages.TryGetValue(componentType, out IComponentStorage? storage))
        {
            ComponentStorage<T> created = new();
            _storages.Add(componentType, created);
            return created;
        }
        return (ComponentStorage<T>)storage;
    }

    private void EnsureAlive(Entity entity)
    {
        if (!_alive.Contains(entity))
        {
            throw new InvalidOperationException($"Entity {entity} is not alive.");
        }
    }
}
