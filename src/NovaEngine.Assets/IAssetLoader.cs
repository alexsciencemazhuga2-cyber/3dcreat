namespace NovaEngine.Assets;

public interface IAssetLoader
{
    Type AssetType { get; }
    object Load(Stream stream);
}
