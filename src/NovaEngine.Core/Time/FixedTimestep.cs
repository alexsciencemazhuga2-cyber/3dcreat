namespace NovaEngine.Core.Time;

public sealed class FixedTimestep
{
    private readonly float _stepSeconds;
    private float _accumulator;

    public FixedTimestep(float stepSeconds)
    {
        if (stepSeconds <= 0f)
        {
            throw new ArgumentOutOfRangeException(nameof(stepSeconds));
        }
        _stepSeconds = stepSeconds;
    }

    public float Accumulator => _accumulator;
    public float Alpha => _accumulator / _stepSeconds;

    public void Advance(float elapsedSeconds, Action<float> update)
    {
        if (elapsedSeconds < 0f)
        {
            throw new ArgumentOutOfRangeException(nameof(elapsedSeconds));
        }
        ArgumentNullException.ThrowIfNull(update);
        _accumulator += elapsedSeconds;
        while (_accumulator >= _stepSeconds)
        {
            update(_stepSeconds);
            _accumulator -= _stepSeconds;
        }
    }

    public void Reset() => _accumulator = 0f;
}
