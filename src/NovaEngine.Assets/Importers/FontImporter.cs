namespace NovaEngine.Assets.Importers;

public sealed class FontImporter : IAssetLoader
{
    public Type AssetType => typeof(BinaryAsset);

    public object Load(Stream stream)
    {
        using MemoryStream memory = new();
        stream.CopyTo(memory);
        return new BinaryAsset(memory.ToArray());
    }
}
