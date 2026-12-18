namespace NovaEngine.Core.Logging;

public interface ILogSink
{
    void Write(LogLevel level, string message, Exception? exception);
}
