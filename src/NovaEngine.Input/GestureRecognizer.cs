using NovaEngine.Core.Math;

namespace NovaEngine.Input;

public sealed class GestureRecognizer
{
    private readonly Dictionary<int, TouchInput> _touches = new();
    private Vector2 _downPosition;
    private float _downTime;
    private bool _singleTouchCandidate;
    private float _initialPinchDistance;

    public event Action<TouchInput>? Tapped;
    public event Action<TouchInput, Vector2>? Swiped;
    public event Action<float>? Pinched;

    public void OnTouchDown(TouchInput touch, float timestamp)
    {
        _touches[touch.Id] = touch;
        if (_touches.Count == 1)
        {
            _downPosition = touch.Position;
            _downTime = timestamp;
            _singleTouchCandidate = true;
        }
        else
        {
            _singleTouchCandidate = false;
            _initialPinchDistance = CurrentPinchDistance();
        }
    }

    public void OnTouchMove(TouchInput touch, float timestamp)
    {
        if (!_touches.ContainsKey(touch.Id))
        {
            return;
        }
        _touches[touch.Id] = touch;
        if (_touches.Count == 2)
        {
            float distance = CurrentPinchDistance();
            if (_initialPinchDistance > 0f && distance > 0f)
            {
                Pinched?.Invoke(distance / _initialPinchDistance);
            }
        }
    }

    public void OnTouchUp(TouchInput touch, float timestamp)
    {
        if (!_touches.Remove(touch.Id))
        {
            return;
        }
        if (_touches.Count == 0 && _singleTouchCandidate)
        {
            Vector2 delta = touch.Position - _downPosition;
            if (timestamp - _downTime <= 0.25f && delta.LengthSquared() <= 100f)
            {
                Tapped?.Invoke(touch);
            }
            else if (delta.Length() >= 30f)
            {
                Swiped?.Invoke(touch, delta.Normalized());
            }
            _singleTouchCandidate = false;
        }
        if (_touches.Count < 2)
        {
            _initialPinchDistance = 0f;
        }
    }

    private float CurrentPinchDistance()
    {
        if (_touches.Count < 2)
        {
            return 0f;
        }
        using IEnumerator<TouchInput> enumerator = _touches.Values.GetEnumerator();
        enumerator.MoveNext();
        TouchInput first = enumerator.Current;
        enumerator.MoveNext();
        TouchInput second = enumerator.Current;
        return Vector2.Distance(first.Position, second.Position);
    }
}
