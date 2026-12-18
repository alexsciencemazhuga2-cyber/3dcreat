namespace NovaEngine.Assets;

public sealed class TextAsset
{
    public TextAsset(string content) => Content = content;

    public string Content { get; }
}
