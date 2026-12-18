namespace NovaEngine.Render.Abstractions;

public interface ICommandBuffer : IDisposable
{
    void BindPipeline(IPipeline pipeline);
    void SetVertexBuffer(IBuffer buffer);
    void SetIndexBuffer(IBuffer buffer);
    void Draw(int vertexCount, int instanceCount = 1, int firstVertex = 0);
    void DrawIndexed(int indexCount, int instanceCount = 1, int firstIndex = 0, int vertexOffset = 0);
    void End();
}
