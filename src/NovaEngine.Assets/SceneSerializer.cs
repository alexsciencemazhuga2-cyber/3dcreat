using System.Text.Json;

namespace NovaEngine.Assets;

public sealed class SceneSerializer
{
    private readonly JsonSerializerOptions _options = new() { WriteIndented = true };

    public string Serialize(Scene scene)
    {
        ArgumentNullException.ThrowIfNull(scene);
        return JsonSerializer.Serialize(scene, _options);
    }

    public Scene Deserialize(string json)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(json);
        return JsonSerializer.Deserialize<Scene>(json, _options) ?? throw new InvalidDataException("The scene JSON produced no scene.");
    }

    public void Save(Scene scene, string path) => File.WriteAllText(path, Serialize(scene));

    public Scene Load(string path) => Deserialize(File.ReadAllText(path));
}
