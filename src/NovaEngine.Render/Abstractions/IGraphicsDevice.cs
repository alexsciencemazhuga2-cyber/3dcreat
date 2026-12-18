namespace NovaEngine.Render.Abstractions;

public interface IGraphicsDevice : IDisposable
{
    IBuffer CreateBuffer(BufferDescriptor descriptor);
    ITexture CreateTexture(TextureDescriptor descriptor);
    IShaderModule CreateShader(ShaderStage stage, byte[] bytecode);
    IPipeline CreatePipeline(IShaderModule vertexShader, IShaderModule fragmentShader);
    IPipeline CreateComputePipeline(IShaderModule computeShader);
    ICommandBuffer CreateCommandBuffer();
    ISwapchain CreateSwapchain(nint windowHandle, int width, int height);
    void WaitIdle();
}
