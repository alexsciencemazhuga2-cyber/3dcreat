namespace NovaEngine.Core.Math;

public struct Bounds : IEquatable<Bounds>
{
    public Bounds(Vector3 center, Vector3 size)
    {
        Center = center;
        Size = size;
    }

    public Vector3 Center { get; set; }
    public Vector3 Size { get; set; }

    public readonly Vector3 Min => Center - Size * 0.5f;
    public readonly Vector3 Max => Center + Size * 0.5f;
    public readonly Vector3 Extents => Size * 0.5f;

    public readonly bool Contains(Vector3 point)
    {
        Vector3 min = Min;
        Vector3 max = Max;
        return point.X >= min.X && point.X <= max.X && point.Y >= min.Y && point.Y <= max.Y && point.Z >= min.Z && point.Z <= max.Z;
    }

    public readonly bool Intersects(Bounds other)
    {
        Vector3 min = Min;
        Vector3 max = Max;
        Vector3 otherMin = other.Min;
        Vector3 otherMax = other.Max;
        return min.X <= otherMax.X && max.X >= otherMin.X && min.Y <= otherMax.Y && max.Y >= otherMin.Y && min.Z <= otherMax.Z && max.Z >= otherMin.Z;
    }

    public static bool operator ==(Bounds left, Bounds right) => left.Equals(right);
    public static bool operator !=(Bounds left, Bounds right) => !left.Equals(right);

    public readonly bool Equals(Bounds other) => Center.Equals(other.Center) && Size.Equals(other.Size);
    public override readonly bool Equals(object? obj) => obj is Bounds other && Equals(other);
    public override readonly int GetHashCode() => HashCode.Combine(Center, Size);
    public override readonly string ToString() => $"Bounds(Center={Center}, Size={Size})";
}
