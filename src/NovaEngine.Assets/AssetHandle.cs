namespace NovaEngine.Assets;

public readonly struct AssetHandle : IEquatable<AssetHandle>
{
    public AssetHandle(string path, Type assetType)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        ArgumentNullException.ThrowIfNull(assetType);
        Path = path;
        AssetType = assetType;
    }

    public string Path { get; }
    public Type AssetType { get; }

    public static bool operator ==(AssetHandle left, AssetHandle right) => left.Equals(right);
    public static bool operator !=(AssetHandle left, AssetHandle right) => !left.Equals(right);

    public bool Equals(AssetHandle other) => StringComparer.OrdinalIgnoreCase.Equals(Path, other.Path) && AssetType == other.AssetType;
    public override bool Equals(object? obj) => obj is AssetHandle other && Equals(other);
    public override int GetHashCode() => HashCode.Combine(StringComparer.OrdinalIgnoreCase.GetHashCode(Path), AssetType);
    public override string ToString() => $"{AssetType.Name}:{Path}";
}
