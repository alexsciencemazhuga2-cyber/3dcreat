namespace NovaEngine.Core.Logging;

public sealed class ConsoleLogSink : ILogSink
{
    private readonly object _sync = new();

    public void Write(LogLevel level, string message, Exception? exception)
    {
        lock (_sync)
        {
            Console.WriteLine($"[{DateTimeOffset.UtcNow:O}] [{level}] {message}");
            if (exception is not null)
            {
                Console.WriteLine(exception);
            }
        }
    }
}
