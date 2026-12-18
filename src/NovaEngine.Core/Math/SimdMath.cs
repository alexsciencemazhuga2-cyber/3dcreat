namespace NovaEngine.Core.Math;

public static class SimdMath
{
    public static float Dot(Vector3 left, Vector3 right) => System.Numerics.Vector3.Dot(left, right);
    public static Vector3 Cross(Vector3 left, Vector3 right) => System.Numerics.Vector3.Cross(left, right);
    public static Vector3 Normalize(Vector3 value) => System.Numerics.Vector3.Normalize(value);

    public static void Normalize(Span<Vector3> values)
    {
        for (int index = 0; index < values.Length; index++)
        {
            values[index] = Normalize(values[index]);
        }
    }

    public static void Transform(Span<Vector3> source, Span<Vector3> destination, Matrix4x4 matrix)
    {
        if (source.Length > destination.Length)
        {
            throw new ArgumentException("Destination span is shorter than source span.", nameof(destination));
        }
        for (int index = 0; index < source.Length; index++)
        {
            destination[index] = Matrix4x4.Transform(source[index], matrix);
        }
    }
}
