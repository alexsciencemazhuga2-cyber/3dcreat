namespace NovaEngine.Assets.Importers;

public sealed class ShaderImporter : IAssetLoader
{
    public Type AssetType => typeof(TextAsset);

    public object Load(Stream stream)
    {
        using StreamReader reader = new(stream);
        string source = reader.ReadToEnd();
        if (string.IsNullOrWhiteSpace(source))
        {
            throw new InvalidDataException("The shader source is empty.");
        }
        return new TextAsset(source);
    }
}
