namespace NovaEngine.Core.Math;

public struct Color : IEquatable<Color>
{
    public Color(float r, float g, float b, float a = 1f)
    {
        R = r;
        G = g;
        B = b;
        A = a;
    }

    public float R { get; set; }
    public float G { get; set; }
    public float B { get; set; }
    public float A { get; set; }

    public static Color Transparent => new(0f, 0f, 0f, 0f);
    public static Color Black => new(0f, 0f, 0f, 1f);
    public static Color White => new(1f, 1f, 1f, 1f);
    public static Color Red => new(1f, 0f, 0f, 1f);
    public static Color Green => new(0f, 1f, 0f, 1f);
    public static Color Blue => new(0f, 0f, 1f, 1f);

    public readonly System.Numerics.Vector4 ToVector4() => new(R, G, B, A);

    public static Color FromUint(uint value) => new Color(
        ((value >> 24) & 0xFF) / 255f,
        ((value >> 16) & 0xFF) / 255f,
        ((value >> 8) & 0xFF) / 255f,
        (value & 0xFF) / 255f);

    public readonly uint ToUint()
    {
        uint r = (uint)(Mathf.Clamp01(R) * 255f);
        uint g = (uint)(Mathf.Clamp01(G) * 255f);
        uint b = (uint)(Mathf.Clamp01(B) * 255f);
        uint a = (uint)(Mathf.Clamp01(A) * 255f);
        return (r << 24) | (g << 16) | (b << 8) | a;
    }

    public static Color operator +(Color left, Color right) => new(left.R + right.R, left.G + right.G, left.B + right.B, left.A + right.A);
    public static Color operator -(Color left, Color right) => new(left.R - right.R, left.G - right.G, left.B - right.B, left.A - right.A);
    public static Color operator *(Color left, float right) => new(left.R * right, left.G * right, left.B * right, left.A * right);
    public static bool operator ==(Color left, Color right) => left.Equals(right);
    public static bool operator !=(Color left, Color right) => !left.Equals(right);

    public readonly bool Equals(Color other) => R.Equals(other.R) && G.Equals(other.G) && B.Equals(other.B) && A.Equals(other.A);
    public override readonly bool Equals(object? obj) => obj is Color other && Equals(other);
    public override readonly int GetHashCode() => HashCode.Combine(R, G, B, A);
    public override readonly string ToString() => $"RGBA({R}, {G}, {B}, {A})";
}
