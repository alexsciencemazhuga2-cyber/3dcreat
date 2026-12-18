namespace NovaEngine.Render.Abstractions;

public interface ISwapchain : IDisposable
{
    int Width { get; }
    int Height { get; }

    ITexture AcquireNextTexture();
    void Present(ITexture texture);
}
