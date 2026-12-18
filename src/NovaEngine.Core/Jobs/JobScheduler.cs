namespace NovaEngine.Core.Jobs;

public static class JobScheduler
{
    public static JobHandle Run(Action action)
    {
        ArgumentNullException.ThrowIfNull(action);
        return new JobHandle(Task.Run(action));
    }

    public static JobHandle ParallelFor(int count, Action<int> action)
    {
        if (count < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(count));
        }
        ArgumentNullException.ThrowIfNull(action);
        return new JobHandle(Task.Run(() => Parallel.For(0, count, action)));
    }

    public static JobHandle WhenAll(params JobHandle[] handles)
    {
        ArgumentNullException.ThrowIfNull(handles);
        return new JobHandle(Task.WhenAll(handles.Select(handle => handle.InnerTask)));
    }
}
