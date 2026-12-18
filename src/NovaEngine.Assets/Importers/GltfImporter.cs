using System.Text.Json;

namespace NovaEngine.Assets.Importers;

public sealed class GltfImporter : IAssetLoader
{
    public Type AssetType => typeof(TextAsset);

    public object Load(Stream stream)
    {
        using StreamReader reader = new(stream);
        string json = reader.ReadToEnd();
        using JsonDocument document = JsonDocument.Parse(json);
        if (document.RootElement.ValueKind != JsonValueKind.Object)
        {
            throw new InvalidDataException("The glTF root must be a JSON object.");
        }
        return new TextAsset(json);
    }
}
