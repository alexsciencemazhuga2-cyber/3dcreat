namespace NovaEngine.Runtime;

public sealed class GameLoop
{
    private readonly UpdatePipeline _pipeline;

    public GameLoop(UpdatePipeline pipeline)
    {
        ArgumentNullException.ThrowIfNull(pipeline);
        _pipeline = pipeline;
    }

    public long FrameCount { get; private set; }

    public void RunFrame(float elapsedSeconds)
    {
        _pipeline.Advance(elapsedSeconds);
        FrameCount++;
    }
}
