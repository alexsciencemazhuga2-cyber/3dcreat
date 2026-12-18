namespace NovaEngine.Core.Jobs;

public sealed class JobHandle
{
    internal JobHandle(Task task) => InnerTask = task;

    internal Task InnerTask { get; }
    public bool IsCompleted => InnerTask.IsCompleted;

    public void GetResult() => InnerTask.GetAwaiter().GetResult();
}
