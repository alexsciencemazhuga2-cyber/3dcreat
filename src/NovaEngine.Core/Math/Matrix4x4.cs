namespace NovaEngine.Core.Math;

public struct Matrix4x4 : IEquatable<Matrix4x4>
{
    private System.Numerics.Matrix4x4 _value;

    public Matrix4x4(System.Numerics.Matrix4x4 value) => _value = value;

    public float M11 { get => _value.M11; set => _value.M11 = value; }
    public float M12 { get => _value.M12; set => _value.M12 = value; }
    public float M13 { get => _value.M13; set => _value.M13 = value; }
    public float M14 { get => _value.M14; set => _value.M14 = value; }
    public float M21 { get => _value.M21; set => _value.M21 = value; }
    public float M22 { get => _value.M22; set => _value.M22 = value; }
    public float M23 { get => _value.M23; set => _value.M23 = value; }
    public float M24 { get => _value.M24; set => _value.M24 = value; }
    public float M31 { get => _value.M31; set => _value.M31 = value; }
    public float M32 { get => _value.M32; set => _value.M32 = value; }
    public float M33 { get => _value.M33; set => _value.M33 = value; }
    public float M34 { get => _value.M34; set => _value.M34 = value; }
    public float M41 { get => _value.M41; set => _value.M41 = value; }
    public float M42 { get => _value.M42; set => _value.M42 = value; }
    public float M43 { get => _value.M43; set => _value.M43 = value; }
    public float M44 { get => _value.M44; set => _value.M44 = value; }

    public static Matrix4x4 Identity => new(System.Numerics.Matrix4x4.Identity);
    public static Matrix4x4 Zero => new(new System.Numerics.Matrix4x4(0f, 0f, 0f, 0f, 0f, 0f, 0f, 0f, 0f, 0f, 0f, 0f, 0f, 0f, 0f, 0f));

    public static Matrix4x4 CreateTranslation(Vector3 position) => new(System.Numerics.Matrix4x4.CreateTranslation(position));
    public static Matrix4x4 CreateScale(Vector3 scales) => new(System.Numerics.Matrix4x4.CreateScale(scales));
    public static Matrix4x4 CreateRotationX(float radians) => new(System.Numerics.Matrix4x4.CreateRotationX(radians));
    public static Matrix4x4 CreateRotationY(float radians) => new(System.Numerics.Matrix4x4.CreateRotationY(radians));
    public static Matrix4x4 CreateRotationZ(float radians) => new(System.Numerics.Matrix4x4.CreateRotationZ(radians));
    public static Matrix4x4 CreateFromQuaternion(Quaternion rotation) => new(System.Numerics.Matrix4x4.CreateFromQuaternion(rotation));
    public static Matrix4x4 CreateLookAt(Vector3 cameraPosition, Vector3 cameraTarget, Vector3 upVector) => new(System.Numerics.Matrix4x4.CreateLookAt(cameraPosition, cameraTarget, upVector));
    public static Matrix4x4 CreatePerspectiveFieldOfView(float fieldOfView, float aspectRatio, float nearPlaneDistance, float farPlaneDistance) => new(System.Numerics.Matrix4x4.CreatePerspectiveFieldOfView(fieldOfView, aspectRatio, nearPlaneDistance, farPlaneDistance));
    public static Matrix4x4 CreateOrthographic(float width, float height, float zNearPlane, float zFarPlane) => new(System.Numerics.Matrix4x4.CreateOrthographic(width, height, zNearPlane, zFarPlane));
    public static Matrix4x4 Transpose(Matrix4x4 matrix) => new(System.Numerics.Matrix4x4.Transpose(matrix._value));

    public static bool Invert(Matrix4x4 matrix, out Matrix4x4 result)
    {
        bool inverted = System.Numerics.Matrix4x4.Invert(matrix._value, out System.Numerics.Matrix4x4 value);
        result = new Matrix4x4(value);
        return inverted;
    }

    public static Vector3 Transform(Vector3 position, Matrix4x4 matrix) => new(System.Numerics.Vector3.Transform(position, matrix._value));
    public static Vector4 Transform(Vector4 vector, Matrix4x4 matrix) => new(System.Numerics.Vector4.Transform(vector, matrix._value));

    public static Matrix4x4 operator *(Matrix4x4 left, Matrix4x4 right) => new(left._value * right._value);
    public static bool operator ==(Matrix4x4 left, Matrix4x4 right) => left.Equals(right);
    public static bool operator !=(Matrix4x4 left, Matrix4x4 right) => !left.Equals(right);

    public static implicit operator System.Numerics.Matrix4x4(Matrix4x4 value) => value._value;
    public static implicit operator Matrix4x4(System.Numerics.Matrix4x4 value) => new(value);

    public readonly bool Equals(Matrix4x4 other) => _value.Equals(other._value);
    public override readonly bool Equals(object? obj) => obj is Matrix4x4 other && Equals(other);
    public override readonly int GetHashCode() => _value.GetHashCode();
    public override readonly string ToString() => _value.ToString();
}
