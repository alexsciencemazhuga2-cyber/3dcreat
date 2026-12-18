namespace NovaEngine.Core.Ecs;

internal interface IComponentStorage
{
    bool Contains(Entity entity);
    bool Remove(Entity entity);
}

public sealed class ComponentStorage<T> : IComponentStorage where T : notnull
{
    private Entity[] _entities = new Entity[4];
    private T[] _components = new T[4];
    private readonly Dictionary<Entity, int> _indices = new();
    private int _count;

    public int Count => _count;
    public ReadOnlySpan<Entity> Entities => _entities.AsSpan(0, _count);
    public ReadOnlySpan<T> Components => _components.AsSpan(0, _count);

    public bool Contains(Entity entity) => _indices.ContainsKey(entity);

    public ref T Get(Entity entity) => ref _components[_indices[entity]];

    public void Add(Entity entity, T component)
    {
        if (_indices.ContainsKey(entity))
        {
            throw new InvalidOperationException($"Component {typeof(T).Name} is already attached to {entity}.");
        }
        EnsureCapacity();
        int index = _count;
        _entities[index] = entity;
        _components[index] = component;
        _indices.Add(entity, index);
        _count++;
    }

    public bool Remove(Entity entity)
    {
        if (!_indices.TryGetValue(entity, out int index))
        {
            return false;
        }
        int last = --_count;
        if (index != last)
        {
            _entities[index] = _entities[last];
            _components[index] = _components[last];
            _indices[_entities[index]] = index;
        }
        _entities[last] = default;
        _components[last] = default!;
        _indices.Remove(entity);
        return true;
    }

    public void Clear()
    {
        Array.Clear(_entities, 0, _count);
        Array.Clear(_components, 0, _count);
        _indices.Clear();
        _count = 0;
    }

    private void EnsureCapacity()
    {
        if (_count < _entities.Length)
        {
            return;
        }
        int capacity = _entities.Length * 2;
        Array.Resize(ref _entities, capacity);
        Array.Resize(ref _components, capacity);
    }
}
