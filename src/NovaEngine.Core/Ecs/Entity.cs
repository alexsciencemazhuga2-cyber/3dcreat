namespace NovaEngine.Core.Ecs;

public readonly struct Entity : IEquatable<Entity>
{
    public Entity(uint id, uint version)
    {
        Id = id;
        Version = version;
    }

    public uint Id { get; }
    public uint Version { get; }
    public bool IsValid => Id != 0 && Version != 0;
    public static Entity Invalid => new(0, 0);

    public static bool operator ==(Entity left, Entity right) => left.Equals(right);
    public static bool operator !=(Entity left, Entity right) => !left.Equals(right);

    public bool Equals(Entity other) => Id == other.Id && Version == other.Version;
    public override bool Equals(object? obj) => obj is Entity other && Equals(other);
    public override int GetHashCode() => HashCode.Combine(Id, Version);
    public override string ToString() => $"Entity({Id}:{Version})";
}
