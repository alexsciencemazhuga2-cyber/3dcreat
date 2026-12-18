namespace NovaEngine.Core.Logging;

public sealed class Logger
{
    private readonly List<ILogSink> _sinks = new();

    public Logger(params ILogSink[] sinks)
    {
        ArgumentNullException.ThrowIfNull(sinks);
        _sinks.AddRange(sinks);
    }

    public void AddSink(ILogSink sink)
    {
        ArgumentNullException.ThrowIfNull(sink);
        _sinks.Add(sink);
    }

    public void Log(LogLevel level, string message, Exception? exception = null)
    {
        ArgumentNullException.ThrowIfNull(message);
        foreach (ILogSink sink in _sinks)
        {
            sink.Write(level, message, exception);
        }
    }
}
