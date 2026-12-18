using System.Text;
using NovaEngine.Core.Ecs;
using NovaEngine.Core.Events;
using NovaEngine.Core.Jobs;
using NovaEngine.Core.Math;
using NovaEngine.Core.Memory;
using NovaEngine.Core.Time;

namespace NovaEngine.Core.SmokeTests;

internal static class Program
{
    private static int Main()
    {
        TestMath();
        TestEcs();
        TestEvents();
        TestObjectPool();
        TestFixedTimestep();
        TestJobs();
        Console.WriteLine("NovaEngine.Core smoke tests passed.");
        return 0;
    }

    private static void TestMath()
    {
        Near(Vector3.Dot(Vector3.UnitX, Vector3.UnitY), 0f);
        Vector3 cross = Vector3.Cross(Vector3.UnitX, Vector3.UnitY);
        Near(cross.Z, 1f);
        Vector3 normalized = Vector3.Normalize(new Vector3(3f, 0f, 4f));
        Near(normalized.X, 0.6f);
        Near(normalized.Z, 0.8f);
        Matrix4x4 translation = Matrix4x4.CreateTranslation(new Vector3(1f, 2f, 3f));
        Vector3 transformed = Matrix4x4.Transform(Vector3.Zero, translation);
        Near(transformed.X, 1f);
        Near(transformed.Y, 2f);
        Near(transformed.Z, 3f);
    }

    private static void TestEcs()
    {
        World world = new();
        Entity entity = world.CreateEntity();
        world.AddComponent(entity, new Position { X = 1f, Y = 2f, Z = 3f });
        world.AddComponent(entity, new Rotation { Value = 10f });
        Assert(world.Query<Position>().Count == 1, "Position query count must be one.");
        int matched = 0;
        foreach (Entity matchedEntity in world.QueryBuilder().With<Position>().With<Rotation>().Build().Enumerate())
        {
            if (matchedEntity == entity)
            {
                matched++;
            }
        }
        Assert(matched == 1, "QueryBuilder must match both components.");
        ref Position position = ref world.GetComponent<Position>(entity);
        position.X = 5f;
        Near(world.GetComponent<Position>(entity).X, 5f);
        Assert(world.RemoveComponent<Rotation>(entity), "Rotation component must be removed.");
        world.DestroyEntity(entity);
        Entity recycled = world.CreateEntity();
        Assert(recycled.Id == entity.Id, "Destroyed entity id must be recycled.");
        Assert(recycled.Version == entity.Version + 1, "Recycled entity version must increase.");
        Assert(!world.HasComponent<Position>(recycled), "Recycled entity must not retain components.");
    }

    private static void TestEvents()
    {
        EventBus bus = new();
        int received = 0;
        using (bus.Subscribe<int>(value => received += value))
        {
            bus.Publish(5);
        }
        bus.Publish(7);
        Assert(received == 5, "EventBus must stop delivery after unsubscribe.");
    }

    private static void TestObjectPool()
    {
        ObjectPool<StringBuilder> pool = new(() => new StringBuilder(), builder => builder.Clear(), 2);
        StringBuilder builder = pool.Rent();
        builder.Append("nova");
        pool.Return(builder);
        Assert(pool.Count == 1, "ObjectPool must retain returned item.");
        Assert(ReferenceEquals(builder, pool.Rent()), "ObjectPool must reuse returned item.");
    }

    private static void TestFixedTimestep()
    {
        FixedTimestep fixedTimestep = new(0.1f);
        int steps = 0;
        fixedTimestep.Advance(0.25f, _ => steps++);
        Assert(steps == 2, "FixedTimestep must execute two fixed steps.");
    }

    private static void TestJobs()
    {
        int sum = 0;
        JobScheduler.ParallelFor(100, value => Interlocked.Add(ref sum, value)).GetResult();
        Assert(sum == 4950, "JobScheduler.ParallelFor must process every index.");
    }

    private static void Near(float actual, float expected)
    {
        Assert(MathF.Abs(actual - expected) < 0.0001f, $"Expected {expected}, got {actual}.");
    }

    private static void Assert(bool condition, string message)
    {
        if (!condition)
        {
            throw new InvalidOperationException(message);
        }
    }

    private struct Position
    {
        public float X;
        public float Y;
        public float Z;
    }

    private struct Rotation
    {
        public float Value;
    }
}
