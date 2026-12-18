using NovaEngine.Core.Math;

namespace NovaEngine.AI.Navigation;

public sealed class NavMeshQuery
{
    private readonly NavMesh _mesh;

    internal NavMeshQuery(NavMesh mesh) => _mesh = mesh;

    public IReadOnlyList<Vector3> FindPath(Vector3 start, Vector3 end) => AStar.FindPath(_mesh, start, end);

    public bool IsWalkable(Vector3 position)
    {
        (int x, int y) = _mesh.WorldToCell(position);
        return _mesh.IsWalkable(x, y);
    }
}
