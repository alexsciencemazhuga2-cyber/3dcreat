using NovaEngine.Core.Math;

namespace NovaEngine.AI.Navigation;

public static class AStar
{
    public static IReadOnlyList<Vector3> FindPath(NavMesh mesh, Vector3 start, Vector3 end)
    {
        ArgumentNullException.ThrowIfNull(mesh);
        (int startX, int startY) = mesh.WorldToCell(start);
        (int goalX, int goalY) = mesh.WorldToCell(end);
        if (!mesh.IsWalkable(startX, startY))
        {
            throw new InvalidOperationException("The start cell is not walkable.");
        }
        if (!mesh.IsWalkable(goalX, goalY))
        {
            throw new InvalidOperationException("The goal cell is not walkable.");
        }

        int count = mesh.Width * mesh.Height;
        int startIndex = Index(mesh, startX, startY);
        int goalIndex = Index(mesh, goalX, goalY);
        float[] gScore = new float[count];
        Array.Fill(gScore, float.PositiveInfinity);
        int[] cameFrom = new int[count];
        Array.Fill(cameFrom, -1);
        bool[] closed = new bool[count];
        PriorityQueue<int, float> open = new();

        gScore[startIndex] = 0f;
        open.Enqueue(startIndex, Heuristic(startX, startY, goalX, goalY));
        while (open.TryDequeue(out int current, out _))
        {
            if (closed[current])
            {
                continue;
            }
            if (current == goalIndex)
            {
                break;
            }
            closed[current] = true;
            (int x, int y) = FromIndex(mesh, current);
            foreach ((int nextX, int nextY) in Neighbors(x, y))
            {
                if (!mesh.IsWalkable(nextX, nextY))
                {
                    continue;
                }
                bool diagonal = nextX != x && nextY != y;
                if (diagonal && (!mesh.IsWalkable(nextX, y) || !mesh.IsWalkable(x, nextY)))
                {
                    continue;
                }
                int nextIndex = Index(mesh, nextX, nextY);
                if (closed[nextIndex])
                {
                    continue;
                }
                float tentative = gScore[current] + (diagonal ? MathF.Sqrt(2f) : 1f);
                if (tentative >= gScore[nextIndex])
                {
                    continue;
                }
                cameFrom[nextIndex] = current;
                gScore[nextIndex] = tentative;
                open.Enqueue(nextIndex, tentative + Heuristic(nextX, nextY, goalX, goalY));
            }
        }

        if (goalIndex != startIndex && cameFrom[goalIndex] < 0)
        {
            return Array.Empty<Vector3>();
        }
        List<int> indices = new();
        int cursor = goalIndex;
        while (cursor >= 0)
        {
            indices.Add(cursor);
            if (cursor == startIndex)
            {
                break;
            }
            cursor = cameFrom[cursor];
        }
        if (indices[^1] != startIndex)
        {
            return Array.Empty<Vector3>();
        }
        indices.Reverse();
        List<Vector3> path = new();
        foreach (int index in indices)
        {
            (int x, int y) = FromIndex(mesh, index);
            path.Add(mesh.GetWorldPosition(x, y));
        }
        return path;
    }

    private static IEnumerable<(int X, int Y)> Neighbors(int x, int y)
    {
        for (int offsetY = -1; offsetY <= 1; offsetY++)
        {
            for (int offsetX = -1; offsetX <= 1; offsetX++)
            {
                if (offsetX == 0 && offsetY == 0)
                {
                    continue;
                }
                yield return (x + offsetX, y + offsetY);
            }
        }
    }

    private static float Heuristic(int x, int y, int goalX, int goalY)
    {
        int dx = Math.Abs(x - goalX);
        int dy = Math.Abs(y - goalY);
        return dx + dy + (MathF.Sqrt(2f) - 2f) * Math.Min(dx, dy);
    }

    private static int Index(NavMesh mesh, int x, int y) => y * mesh.Width + x;

    private static (int X, int Y) FromIndex(NavMesh mesh, int index) => (index % mesh.Width, index / mesh.Width);
}
