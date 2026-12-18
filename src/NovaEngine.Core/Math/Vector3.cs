namespace NovaEngine.Core.Math;

public struct Vector3 : IEquatable<Vector3>
{
    private System.Numerics.Vector3 _value;

    public Vector3(float x, float y, float z) => _value = new System.Numerics.Vector3(x, y, z);

    internal Vector3(System.Numerics.Vector3 value) => _value = value;

    public float X { get => _value.X; set => _value.X = value; }
    public float Y { get => _value.Y; set => _value.Y = value; }
    public float Z { get => _value.Z; set => _value.Z = value; }

    public static Vector3 Zero => new(0f, 0f, 0f);
    public static Vector3 One => new(1f, 1f, 1f);
    public static Vector3 UnitX => new(1f, 0f, 0f);
    public static Vector3 UnitY => new(0f, 1f, 0f);
    public static Vector3 UnitZ => new(0f, 0f, 1f);
    public static Vector3 Forward => new(0f, 0f, -1f);
    public static Vector3 Right => new(1f, 0f, 0f);
    public static Vector3 Up => new(0f, 1f, 0f);

    public float Length() => _value.Length();
    public float LengthSquared() => _value.LengthSquared();
    public Vector3 Normalized() => new(System.Numerics.Vector3.Normalize(_value));

    public static float Dot(Vector3 left, Vector3 right) => System.Numerics.Vector3.Dot(left._value, right._value);
    public static Vector3 Cross(Vector3 left, Vector3 right) => new(System.Numerics.Vector3.Cross(left._value, right._value));
    public static float Distance(Vector3 left, Vector3 right) => System.Numerics.Vector3.Distance(left._value, right._value);
    public static Vector3 Normalize(Vector3 value) => value.Normalized();
    public static Vector3 Lerp(Vector3 left, Vector3 right, float amount) => new(System.Numerics.Vector3.Lerp(left._value, right._value, amount));
    public static Vector3 Min(Vector3 left, Vector3 right) => new(System.Numerics.Vector3.Min(left._value, right._value));
    public static Vector3 Max(Vector3 left, Vector3 right) => new(System.Numerics.Vector3.Max(left._value, right._value));
    public static Vector3 Transform(Vector3 position, Matrix4x4 matrix) => Matrix4x4.Transform(position, matrix);

    public static Vector3 operator +(Vector3 left, Vector3 right) => new(left._value + right._value);
    public static Vector3 operator -(Vector3 left, Vector3 right) => new(left._value - right._value);
    public static Vector3 operator -(Vector3 value) => new(-value._value);
    public static Vector3 operator *(Vector3 left, Vector3 right) => new(left._value * right._value);
    public static Vector3 operator *(Vector3 left, float right) => new(left._value * right);
    public static Vector3 operator *(float left, Vector3 right) => new(left * right._value);
    public static Vector3 operator /(Vector3 left, Vector3 right) => new(left._value / right._value);
    public static Vector3 operator /(Vector3 left, float right) => new(left._value / right);
    public static bool operator ==(Vector3 left, Vector3 right) => left.Equals(right);
    public static bool operator !=(Vector3 left, Vector3 right) => !left.Equals(right);

    public static implicit operator System.Numerics.Vector3(Vector3 value) => value._value;
    public static implicit operator Vector3(System.Numerics.Vector3 value) => new(value);

    public readonly bool Equals(Vector3 other) => _value.Equals(other._value);
    public override readonly bool Equals(object? obj) => obj is Vector3 other && Equals(other);
    public override readonly int GetHashCode() => _value.GetHashCode();
    public override readonly string ToString() => $"({_value.X}, {_value.Y}, {_value.Z})";
}
