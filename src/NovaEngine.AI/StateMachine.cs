namespace NovaEngine.AI;

public sealed class StateMachine<TState> where TState : notnull
{
    private sealed class State
    {
        public State(Action<StateMachine<TState>, float> update, Action? onEnter, Action? onExit)
        {
            Update = update;
            OnEnter = onEnter;
            OnExit = onExit;
        }

        public Action<StateMachine<TState>, float> Update { get; }
        public Action? OnEnter { get; }
        public Action? OnExit { get; }
    }

    private readonly Dictionary<TState, State> _states = new();
    private State? _current;

    public TState CurrentState { get; private set; } = default!;

    public void AddState(TState name, Action<StateMachine<TState>, float> update, Action? onEnter = null, Action? onExit = null)
    {
        ArgumentNullException.ThrowIfNull(update);
        _states[name] = new State(update, onEnter, onExit);
    }

    public void ChangeState(TState name)
    {
        if (!_states.TryGetValue(name, out State? state))
        {
            throw new KeyNotFoundException($"State '{name}' is not registered.");
        }
        _current?.OnExit?.Invoke();
        _current = state;
        CurrentState = name;
        _current.OnEnter?.Invoke();
    }

    public void Update(float deltaSeconds) => _current?.Update(this, deltaSeconds);
}
