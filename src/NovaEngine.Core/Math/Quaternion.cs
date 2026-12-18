namespace NovaEngine.Core.Math;

public struct Quaternion : IEquatable<Quaternion>
{
    private System.Numerics.Quaternion _value;

    public Quaternion(float x, float y, float z, float w) => _value = new System.Numerics.Quaternion(x, y, z, w);

    internal Quaternion(System.Numerics.Quaternion value) => _value = value;

    public float X { get => _value.X; set => _value.X = value; }
    public float Y { get => _value.Y; set => _value.Y = value; }
    public float Z { get => _value.Z; set => _value.Z = value; }
    public float W { get => _value.W; set => _value.W = value; }

    public static Quaternion Identity => new(System.Numerics.Quaternion.Identity);

    public static Quaternion CreateFromAxisAngle(Vector3 axis, float angle) => new(System.Numerics.Quaternion.CreateFromAxisAngle(axis, angle));
    public static Quaternion CreateFromYawPitchRoll(float yaw, float pitch, float roll) => new(System.Numerics.Quaternion.CreateFromYawPitchRoll(yaw, pitch, roll));
    public static Quaternion CreateFromRotationMatrix(Matrix4x4 matrix) => new(System.Numerics.Quaternion.CreateFromRotationMatrix(matrix));
    public static Quaternion Slerp(Quaternion start, Quaternion end, float amount) => new(System.Numerics.Quaternion.Slerp(start._value, end._value, amount));
    public static Quaternion Lerp(Quaternion start, Quaternion end, float amount) => new(System.Numerics.Quaternion.Lerp(start._value, end._value, amount));
    public static Quaternion Normalize(Quaternion value) => new(System.Numerics.Quaternion.Normalize(value._value));
    public static Quaternion Conjugate(Quaternion value) => new(System.Numerics.Quaternion.Conjugate(value._value));
    public static Quaternion Inverse(Quaternion value) => new(System.Numerics.Quaternion.Inverse(value._value));

    public static Vector3 Transform(Vector3 position, Quaternion rotation) => new(System.Numerics.Vector3.Transform(position, rotation._value));

    public static Quaternion operator *(Quaternion left, Quaternion right) => new(left._value * right._value);
    public static bool operator ==(Quaternion left, Quaternion right) => left.Equals(right);
    public static bool operator !=(Quaternion left, Quaternion right) => !left.Equals(right);

    public static implicit operator System.Numerics.Quaternion(Quaternion value) => value._value;
    public static implicit operator Quaternion(System.Numerics.Quaternion value) => new(value);

    public readonly bool Equals(Quaternion other) => _value.Equals(other._value);
    public override readonly bool Equals(object? obj) => obj is Quaternion other && Equals(other);
    public override readonly int GetHashCode() => _value.GetHashCode();
    public override readonly string ToString() => _value.ToString();
}
