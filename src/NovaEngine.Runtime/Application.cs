namespace NovaEngine.Runtime;

public sealed class Application
{
    public Application(AppConfig config)
    {
        ArgumentNullException.ThrowIfNull(config);
        Config = config.Validate();
        Pipeline = new UpdatePipeline(Config.FixedDeltaTime) { TimeScale = Config.TimeScale };
        SceneManager = new SceneManager();
        GameLoop = new GameLoop(Pipeline);
    }

    public AppConfig Config { get; }
    public UpdatePipeline Pipeline { get; }
    public SceneManager SceneManager { get; }
    public GameLoop GameLoop { get; }

    public void RunFrame(float elapsedSeconds) => GameLoop.RunFrame(MathF.Min(elapsedSeconds, Config.MaxFrameTime));
}
