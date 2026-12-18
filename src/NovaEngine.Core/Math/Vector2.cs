namespace NovaEngine.Core.Math;

public struct Vector2 : IEquatable<Vector2>
{
    private System.Numerics.Vector2 _value;

    public Vector2(float x, float y) => _value = new System.Numerics.Vector2(x, y);

    internal Vector2(System.Numerics.Vector2 value) => _value = value;

    public float X { get => _value.X; set => _value.X = value; }
    public float Y { get => _value.Y; set => _value.Y = value; }

    public static Vector2 Zero => new(0f, 0f);
    public static Vector2 One => new(1f, 1f);
    public static Vector2 UnitX => new(1f, 0f);
    public static Vector2 UnitY => new(0f, 1f);

    public float Length() => _value.Length();
    public float LengthSquared() => _value.LengthSquared();
    public Vector2 Normalized() => new(System.Numerics.Vector2.Normalize(_value));

    public static float Dot(Vector2 left, Vector2 right) => System.Numerics.Vector2.Dot(left._value, right._value);
    public static float Distance(Vector2 left, Vector2 right) => System.Numerics.Vector2.Distance(left._value, right._value);
    public static Vector2 Normalize(Vector2 value) => value.Normalized();
    public static Vector2 Lerp(Vector2 left, Vector2 right, float amount) => new(System.Numerics.Vector2.Lerp(left._value, right._value, amount));
    public static Vector2 Min(Vector2 left, Vector2 right) => new(System.Numerics.Vector2.Min(left._value, right._value));
    public static Vector2 Max(Vector2 left, Vector2 right) => new(System.Numerics.Vector2.Max(left._value, right._value));

    public static Vector2 operator +(Vector2 left, Vector2 right) => new(left._value + right._value);
    public static Vector2 operator -(Vector2 left, Vector2 right) => new(left._value - right._value);
    public static Vector2 operator -(Vector2 value) => new(-value._value);
    public static Vector2 operator *(Vector2 left, Vector2 right) => new(left._value * right._value);
    public static Vector2 operator *(Vector2 left, float right) => new(left._value * right);
    public static Vector2 operator *(float left, Vector2 right) => new(left * right._value);
    public static Vector2 operator /(Vector2 left, Vector2 right) => new(left._value / right._value);
    public static Vector2 operator /(Vector2 left, float right) => new(left._value / right);
    public static bool operator ==(Vector2 left, Vector2 right) => left.Equals(right);
    public static bool operator !=(Vector2 left, Vector2 right) => !left.Equals(right);

    public static implicit operator System.Numerics.Vector2(Vector2 value) => value._value;
    public static implicit operator Vector2(System.Numerics.Vector2 value) => new(value);

    public readonly bool Equals(Vector2 other) => _value.Equals(other._value);
    public override readonly bool Equals(object? obj) => obj is Vector2 other && Equals(other);
    public override readonly int GetHashCode() => _value.GetHashCode();
    public override readonly string ToString() => $"({_value.X}, {_value.Y})";
}
