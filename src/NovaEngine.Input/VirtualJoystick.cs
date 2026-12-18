using NovaEngine.Core.Math;

namespace NovaEngine.Input;

public sealed class VirtualJoystick
{
    private readonly Vector2 _center;
    private readonly float _radius;
    private int? _touchId;

    public VirtualJoystick(Vector2 center, float radius)
    {
        if (radius <= 0f)
        {
            throw new ArgumentOutOfRangeException(nameof(radius));
        }
        _center = center;
        _radius = radius;
    }

    public Vector2 Direction { get; private set; }
    public float Magnitude => Direction.Length();
    public bool Active => _touchId.HasValue;
    public int? TouchId => _touchId;

    public void BeginTouch(int touchId, Vector2 position)
    {
        if (_touchId.HasValue)
        {
            return;
        }
        _touchId = touchId;
        UpdateDirection(position);
    }

    public void MoveTouch(int touchId, Vector2 position)
    {
        if (_touchId == touchId)
        {
            UpdateDirection(position);
        }
    }

    public void EndTouch(int touchId)
    {
        if (_touchId == touchId)
        {
            _touchId = null;
            Direction = Vector2.Zero;
        }
    }

    public void SetDirection(Vector2 direction)
    {
        if (direction.LengthSquared() > 1f)
        {
            direction = direction.Normalized();
        }
        Direction = direction;
    }

    private void UpdateDirection(Vector2 position)
    {
        Vector2 delta = position - _center;
        if (delta.LengthSquared() > _radius * _radius)
        {
            delta = delta.Normalized() * _radius;
        }
        Direction = delta / _radius;
    }
}
