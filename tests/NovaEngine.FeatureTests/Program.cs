using NovaEngine.AI;
using NovaEngine.AI.BehaviorTrees;
using NovaEngine.AI.Navigation;
using NovaEngine.Assets;
using NovaEngine.Assets.Importers;
using NovaEngine.Core.Ecs;
using NovaEngine.Core.Math;
using NovaEngine.Core.Time;
using NovaEngine.Input;
using NovaEngine.Runtime;
using Game = NovaEngine.SampleGame.SampleGame;

namespace NovaEngine.FeatureTests;

internal static class Program
{
    private static int Main()
    {
        TestRuntime();
        TestAssets();
        TestInput();
        TestAI();
        TestSampleGame();
        Console.WriteLine("NovaEngine feature tests passed.");
        return 0;
    }

    private static void TestSampleGame()
    {
        Game game = new();
        game.Update(1f);
        float initialRotation = game.RotationDegrees;
        game.SetSteering(1f);
        game.Update(1f);
        Assert(game.RotationDegrees != initialRotation, "SampleGame must respond to steering.");
        game.SetSteering(2f);
        Near(game.Steering, 1f);
    }

    private static void TestRuntime()
    {
        Application application = new(new AppConfig { FixedDeltaTime = 0.1f, MaxFrameTime = 1f });
        FixedCounter fixedCounter = new();
        VariableCounter variableCounter = new();
        application.Pipeline.AddFixedSystem(fixedCounter);
        application.Pipeline.AddSystem(variableCounter);
        application.RunFrame(0.25f);
        Assert(fixedCounter.Count == 2, "Runtime must execute two fixed updates.");
        Assert(variableCounter.Count == 1, "Runtime must execute one variable update.");
        Assert(application.GameLoop.FrameCount == 1, "GameLoop must count frames.");
    }

    private static void TestAssets()
    {
        Scene scene = new("demo");
        scene.Nodes.Add(new SceneNode { Name = "cube", Position = new Vector3(1f, 2f, 3f), RotationY = 45f });
        SceneSerializer serializer = new();
        Scene copy = serializer.Deserialize(serializer.Serialize(scene));
        Assert(copy.Nodes.Count == 1, "SceneSerializer must preserve nodes.");
        Near(copy.Nodes[0].Position.X, 1f);
        Near(copy.Nodes[0].RotationY, 45f);

        string path = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".png");
        try
        {
            byte[] png = { 137, 80, 78, 71, 13, 10, 26, 10, 1, 2, 3 };
            File.WriteAllBytes(path, png);
            AssetManager manager = new();
            manager.RegisterLoader(".png", new PngImporter());
            AssetHandle handle = manager.Load(path);
            BinaryAsset asset = manager.Get<BinaryAsset>(handle);
            Assert(asset.Data.Length == png.Length, "PngImporter must preserve bytes.");
            manager.Unload(handle);
            Assert(!manager.IsLoaded(handle), "AssetManager must unload handles.");
        }
        finally
        {
            File.Delete(path);
        }
    }

    private static void TestInput()
    {
        VirtualButton button = new();
        button.Press();
        Assert(button.WasPressed, "VirtualButton must report press.");
        button.EndFrame();
        Assert(!button.WasPressed, "VirtualButton must clear press after a frame.");
        button.Release();
        Assert(button.WasReleased, "VirtualButton must report release.");

        VirtualJoystick joystick = new(Vector2.Zero, 10f);
        joystick.BeginTouch(1, new Vector2(20f, 0f));
        Near(joystick.Direction.X, 1f);
        joystick.EndTouch(1);
        Assert(joystick.Direction == Vector2.Zero, "VirtualJoystick must reset on release.");

        GestureRecognizer gestures = new();
        int taps = 0;
        gestures.Tapped += _ => taps++;
        gestures.OnTouchDown(new TouchInput(1, Vector2.Zero, Vector2.Zero, true), 0f);
        gestures.OnTouchUp(new TouchInput(1, Vector2.Zero, Vector2.Zero, false), 0.1f);
        Assert(taps == 1, "GestureRecognizer must detect tap.");

        int swipes = 0;
        Vector2 swipeDirection = Vector2.Zero;
        gestures.Swiped += (_, direction) =>
        {
            swipes++;
            swipeDirection = direction;
        };
        gestures.OnTouchDown(new TouchInput(2, Vector2.Zero, Vector2.Zero, true), 0f);
        gestures.OnTouchUp(new TouchInput(2, new Vector2(50f, 0f), Vector2.Zero, false), 0.5f);
        Assert(swipes == 1, "GestureRecognizer must detect swipe.");
        Near(swipeDirection.X, 1f);
    }

    private static void TestAI()
    {
        NavMesh mesh = new(5, 5, 1f, Vector3.Zero);
        NavMeshQuery query = mesh.CreateQuery();
        IReadOnlyList<Vector3> path = query.FindPath(new Vector3(0.5f, 0f, 0.5f), new Vector3(4.5f, 0f, 0.5f));
        Assert(path.Count >= 5, "AStar must find a path across the grid.");
        Near(path[^1].X, 4.5f);

        BTBlackboard blackboard = new();
        int value = 0;
        BTNode tree = new BTSequence(
            new BTLeaf(_ =>
            {
                value = 1;
                return BTStatus.Success;
            }),
            new BTLeaf(board =>
            {
                board.Set("done", true);
                return BTStatus.Success;
            }));
        Assert(tree.Tick(blackboard) == BTStatus.Success, "BTSequence must succeed.");
        Assert(value == 1, "BTLeaf must execute.");
        Assert(blackboard.Get<bool>("done"), "BTBlackboard must store values.");

        StateMachine<string> machine = new();
        int entered = 0;
        machine.AddState("idle", (_, _) => { }, () => entered++);
        machine.AddState("run", (_, _) => { });
        machine.ChangeState("idle");
        machine.ChangeState("run");
        Assert(machine.CurrentState == "run", "StateMachine must change state.");
        Assert(entered == 1, "StateMachine must invoke onEnter.");
    }

    private static void Near(float actual, float expected)
    {
        Assert(MathF.Abs(actual - expected) < 0.0001f, $"Expected {expected}, got {actual}.");
    }

    private static void Assert(bool condition, string message)
    {
        if (!condition)
        {
            throw new InvalidOperationException(message);
        }
    }

    private sealed class FixedCounter : IFixedSystem
    {
        public int Count { get; private set; }
        public void FixedUpdate(float deltaSeconds) => Count++;
    }

    private sealed class VariableCounter : ISystem
    {
        public int Count { get; private set; }
        public void Update(GameTime time) => Count++;
    }
}
