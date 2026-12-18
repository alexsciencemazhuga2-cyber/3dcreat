namespace NovaEngine.Render.Abstractions;

public interface IShaderModule : IDisposable
{
    ShaderStage Stage { get; }
}
