using NovaEngine.Assets;

namespace NovaEngine.Runtime;

public sealed class SceneManager
{
    private readonly Dictionary<string, Scene> _scenes = new(StringComparer.OrdinalIgnoreCase);
    private readonly SceneSerializer _serializer = new();

    public Scene? ActiveScene { get; private set; }
    public IReadOnlyCollection<Scene> Scenes => _scenes.Values;
    public event Action<Scene>? SceneChanged;

    public void Register(Scene scene)
    {
        ArgumentNullException.ThrowIfNull(scene);
        if (string.IsNullOrWhiteSpace(scene.Name))
        {
            throw new InvalidOperationException("Scene name cannot be empty.");
        }
        _scenes[scene.Name] = scene;
    }

    public Scene Load(string name)
    {
        if (!_scenes.TryGetValue(name, out Scene? scene))
        {
            throw new KeyNotFoundException($"Scene '{name}' is not registered.");
        }
        return scene;
    }

    public Scene LoadFromJson(string name, string json)
    {
        Scene scene = _serializer.Deserialize(json);
        if (string.IsNullOrWhiteSpace(scene.Name))
        {
            scene.Name = name;
        }
        Register(scene);
        return scene;
    }

    public void SetActive(string name)
    {
        Scene scene = Load(name);
        ActiveScene = scene;
        SceneChanged?.Invoke(scene);
    }

    public bool Unload(string name)
    {
        if (ActiveScene is not null && StringComparer.OrdinalIgnoreCase.Equals(ActiveScene.Name, name))
        {
            ActiveScene = null;
        }
        return _scenes.Remove(name);
    }
}
