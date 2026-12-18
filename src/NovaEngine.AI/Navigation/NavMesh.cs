using NovaEngine.Core.Math;

namespace NovaEngine.AI.Navigation;

public sealed class NavMesh
{
    private readonly bool[,] _walkable;

    public NavMesh(int width, int height, float cellSize, Vector3 origin)
    {
        if (width <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(width));
        }
        if (height <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(height));
        }
        if (cellSize <= 0f)
        {
            throw new ArgumentOutOfRangeException(nameof(cellSize));
        }
        Width = width;
        Height = height;
        CellSize = cellSize;
        Origin = origin;
        _walkable = new bool[width, height];
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                _walkable[x, y] = true;
            }
        }
    }

    public int Width { get; }
    public int Height { get; }
    public float CellSize { get; }
    public Vector3 Origin { get; }

    public bool IsInside(int x, int y) => x >= 0 && x < Width && y >= 0 && y < Height;
    public bool IsWalkable(int x, int y) => IsInside(x, y) && _walkable[x, y];

    public void SetWalkable(int x, int y, bool value)
    {
        if (!IsInside(x, y))
        {
            throw new ArgumentOutOfRangeException(nameof(x), "Cell is outside the navmesh.");
        }
        _walkable[x, y] = value;
    }

    public Vector3 GetWorldPosition(int x, int y)
    {
        if (!IsInside(x, y))
        {
            throw new ArgumentOutOfRangeException(nameof(x), "Cell is outside the navmesh.");
        }
        return new Vector3(Origin.X + (x + 0.5f) * CellSize, Origin.Y, Origin.Z + (y + 0.5f) * CellSize);
    }

    public (int X, int Y) WorldToCell(Vector3 position) => (
        (int)MathF.Floor((position.X - Origin.X) / CellSize),
        (int)MathF.Floor((position.Z - Origin.Z) / CellSize));

    public NavMeshQuery CreateQuery() => new(this);
}
