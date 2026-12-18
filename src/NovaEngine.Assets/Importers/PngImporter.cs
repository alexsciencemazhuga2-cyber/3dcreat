namespace NovaEngine.Assets.Importers;

public sealed class PngImporter : IAssetLoader
{
    private static readonly byte[] Signature = { 137, 80, 78, 71, 13, 10, 26, 10 };

    public Type AssetType => typeof(BinaryAsset);

    public object Load(Stream stream)
    {
        using MemoryStream memory = new();
        stream.CopyTo(memory);
        byte[] data = memory.ToArray();
        if (data.Length < Signature.Length || !data.AsSpan(0, Signature.Length).SequenceEqual(Signature))
        {
            throw new InvalidDataException("The stream does not contain a PNG signature.");
        }
        return new BinaryAsset(data);
    }
}
