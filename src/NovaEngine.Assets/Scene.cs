using NovaEngine.Core.Math;

namespace NovaEngine.Assets;

public sealed class Scene
{
    public Scene()
    {
    }

    public Scene(string name) => Name = name;

    public string Name { get; set; } = string.Empty;
    public List<SceneNode> Nodes { get; set; } = new();
}

public sealed class SceneNode
{
    public string Name { get; set; } = string.Empty;
    public Vector3 Position { get; set; }
    public float RotationY { get; set; }
    public Vector3 Scale { get; set; } = Vector3.One;
}
