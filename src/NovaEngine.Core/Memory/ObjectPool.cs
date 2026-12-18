namespace NovaEngine.Core.Memory;

public sealed class ObjectPool<T> where T : class
{
    private readonly Stack<T> _items = new();
    private readonly Func<T> _factory;
    private readonly Action<T>? _reset;
    private readonly int _capacity;
    private readonly object _sync = new();

    public ObjectPool(Func<T> factory, Action<T>? reset = null, int capacity = 32)
    {
        ArgumentNullException.ThrowIfNull(factory);
        if (capacity < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(capacity));
        }
        _factory = factory;
        _reset = reset;
        _capacity = capacity;
    }

    public int Count
    {
        get
        {
            lock (_sync)
            {
                return _items.Count;
            }
        }
    }

    public T Rent()
    {
        lock (_sync)
        {
            if (_items.Count > 0)
            {
                return _items.Pop();
            }
        }
        return _factory();
    }

    public void Return(T item)
    {
        ArgumentNullException.ThrowIfNull(item);
        _reset?.Invoke(item);
        lock (_sync)
        {
            if (_items.Count < _capacity)
            {
                _items.Push(item);
            }
        }
    }
}
