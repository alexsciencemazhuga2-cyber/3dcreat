namespace NovaEngine.Assets;

public sealed class BinaryAsset
{
    public BinaryAsset(byte[] data) => Data = data;

    public byte[] Data { get; }
}
