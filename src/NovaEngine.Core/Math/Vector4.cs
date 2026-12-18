namespace NovaEngine.Core.Math;

public struct Vector4 : IEquatable<Vector4>
{
    private System.Numerics.Vector4 _value;

    public Vector4(float x, float y, float z, float w) => _value = new System.Numerics.Vector4(x, y, z, w);

    internal Vector4(System.Numerics.Vector4 value) => _value = value;

    public float X { get => _value.X; set => _value.X = value; }
    public float Y { get => _value.Y; set => _value.Y = value; }
    public float Z { get => _value.Z; set => _value.Z = value; }
    public float W { get => _value.W; set => _value.W = value; }

    public static Vector4 Zero => new(0f, 0f, 0f, 0f);
    public static Vector4 One => new(1f, 1f, 1f, 1f);
    public static Vector4 UnitX => new(1f, 0f, 0f, 0f);
    public static Vector4 UnitY => new(0f, 1f, 0f, 0f);
    public static Vector4 UnitZ => new(0f, 0f, 1f, 0f);
    public static Vector4 UnitW => new(0f, 0f, 0f, 1f);

    public float Length() => _value.Length();
    public float LengthSquared() => _value.LengthSquared();
    public Vector4 Normalized() => new(System.Numerics.Vector4.Normalize(_value));

    public static float Dot(Vector4 left, Vector4 right) => System.Numerics.Vector4.Dot(left._value, right._value);
    public static float Distance(Vector4 left, Vector4 right) => System.Numerics.Vector4.Distance(left._value, right._value);
    public static Vector4 Normalize(Vector4 value) => value.Normalized();
    public static Vector4 Lerp(Vector4 left, Vector4 right, float amount) => new(System.Numerics.Vector4.Lerp(left._value, right._value, amount));
    public static Vector4 Min(Vector4 left, Vector4 right) => new(System.Numerics.Vector4.Min(left._value, right._value));
    public static Vector4 Max(Vector4 left, Vector4 right) => new(System.Numerics.Vector4.Max(left._value, right._value));

    public static Vector4 operator +(Vector4 left, Vector4 right) => new(left._value + right._value);
    public static Vector4 operator -(Vector4 left, Vector4 right) => new(left._value - right._value);
    public static Vector4 operator -(Vector4 value) => new(-value._value);
    public static Vector4 operator *(Vector4 left, Vector4 right) => new(left._value * right._value);
    public static Vector4 operator *(Vector4 left, float right) => new(left._value * right);
    public static Vector4 operator *(float left, Vector4 right) => new(left * right._value);
    public static Vector4 operator /(Vector4 left, Vector4 right) => new(left._value / right._value);
    public static Vector4 operator /(Vector4 left, float right) => new(left._value / right);
    public static bool operator ==(Vector4 left, Vector4 right) => left.Equals(right);
    public static bool operator !=(Vector4 left, Vector4 right) => !left.Equals(right);

    public static implicit operator System.Numerics.Vector4(Vector4 value) => value._value;
    public static implicit operator Vector4(System.Numerics.Vector4 value) => new(value);

    public readonly bool Equals(Vector4 other) => _value.Equals(other._value);
    public override readonly bool Equals(object? obj) => obj is Vector4 other && Equals(other);
    public override readonly int GetHashCode() => _value.GetHashCode();
    public override readonly string ToString() => $"({_value.X}, {_value.Y}, {_value.Z}, {_value.W})";
}
