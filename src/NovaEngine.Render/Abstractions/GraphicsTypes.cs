namespace NovaEngine.Render.Abstractions;

[Flags]
public enum BufferUsage
{
    None = 0,
    Vertex = 1,
    Index = 2,
    Uniform = 4,
    Storage = 8,
    Readback = 16
}

public enum TextureFormat
{
    Unknown,
    R8G8B8A8Unorm,
    B8G8R8A8Unorm,
    R16G16B16A16Float,
    R32G32B32A32Float,
    Depth32Float
}

public enum ShaderStage
{
    Vertex,
    Fragment,
    Compute
}

public enum LoadOp
{
    Load,
    Clear,
    DontCare
}

public enum StoreOp
{
    Store,
    DontCare
}

public readonly struct BufferDescriptor
{
    public BufferDescriptor(nint size, BufferUsage usage)
    {
        Size = size;
        Usage = usage;
    }

    public nint Size { get; }
    public BufferUsage Usage { get; }
}

public readonly struct TextureDescriptor
{
    public TextureDescriptor(int width, int height, TextureFormat format)
    {
        Width = width;
        Height = height;
        Format = format;
    }

    public int Width { get; }
    public int Height { get; }
    public TextureFormat Format { get; }
}
