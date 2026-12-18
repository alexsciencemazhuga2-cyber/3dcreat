namespace NovaEngine.Core.Logging;

public sealed class FileLogSink : ILogSink
{
    private readonly string _path;
    private readonly object _sync = new();

    public FileLogSink(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        _path = path;
        string? directory = Path.GetDirectoryName(Path.GetFullPath(path));
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }
    }

    public void Write(LogLevel level, string message, Exception? exception)
    {
        string line = $"[{DateTimeOffset.UtcNow:O}] [{level}] {message}";
        if (exception is not null)
        {
            line += Environment.NewLine + exception;
        }
        lock (_sync)
        {
            File.AppendAllText(_path, line + Environment.NewLine);
        }
    }
}
