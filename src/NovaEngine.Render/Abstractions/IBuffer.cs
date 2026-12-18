namespace NovaEngine.Render.Abstractions;

public interface IBuffer : IDisposable
{
    BufferDescriptor Description { get; }
}
