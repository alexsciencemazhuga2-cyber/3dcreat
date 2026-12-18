using System.Collections.Concurrent;

namespace NovaEngine.Core.Events;

public sealed class EventBus
{
    private readonly ConcurrentDictionary<Type, List<Delegate>> _handlers = new();

    public IDisposable Subscribe<T>(Action<T> handler)
    {
        ArgumentNullException.ThrowIfNull(handler);
        List<Delegate> handlers = _handlers.GetOrAdd(typeof(T), _ => new List<Delegate>());
        lock (handlers)
        {
            handlers.Add(handler);
        }
        return new Subscription(() =>
        {
            lock (handlers)
            {
                handlers.Remove(handler);
            }
        });
    }

    public void Publish<T>(T eventArgs)
    {
        if (!_handlers.TryGetValue(typeof(T), out List<Delegate>? handlers))
        {
            return;
        }
        Delegate[] snapshot;
        lock (handlers)
        {
            snapshot = handlers.ToArray();
        }
        foreach (Delegate handler in snapshot)
        {
            ((Action<T>)handler)(eventArgs);
        }
    }

    private sealed class Subscription : IDisposable
    {
        private Action? _unsubscribe;

        public Subscription(Action unsubscribe) => _unsubscribe = unsubscribe;

        public void Dispose() => Interlocked.Exchange(ref _unsubscribe, null)?.Invoke();
    }
}
