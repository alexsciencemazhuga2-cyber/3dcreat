namespace NovaEngine.Render.Abstractions;

public interface ITexture : IDisposable
{
    TextureDescriptor Description { get; }
}
