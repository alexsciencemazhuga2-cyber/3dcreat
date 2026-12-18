using System.Diagnostics;
using Android.Content;
using Android.Graphics;
using Android.Views;
using Game = NovaEngine.SampleGame.SampleGame;

namespace NovaEngine.Android;

public sealed class GameSurfaceView : View
{
    private readonly Game _game = new();
    private readonly Paint _paint = new() { AntiAlias = true, Color = new Color(80, 200, 255) };
    private readonly Stopwatch _stopwatch = new();
    private Thread? _thread;
    private volatile bool _running;

    public GameSurfaceView(Context context) : base(context)
    {
        SetWillNotDraw(false);
        Focusable = true;
    }

    public void Resume()
    {
        if (_running)
        {
            return;
        }
        _running = true;
        _stopwatch.Restart();
        _thread = new Thread(RunLoop) { IsBackground = true, Name = "NovaEngine.GameLoop" };
        _thread.Start();
    }

    public void Pause()
    {
        _running = false;
        _thread?.Join(1000);
        _thread = null;
        _stopwatch.Reset();
    }

    private void RunLoop()
    {
        while (_running)
        {
            float elapsed = (float)_stopwatch.Elapsed.TotalSeconds;
            _stopwatch.Restart();
            _game.Update(elapsed);
            PostInvalidate();
            Thread.Sleep(16);
        }
    }

    protected override void OnSizeChanged(int width, int height, int oldWidth, int oldHeight)
    {
        base.OnSizeChanged(width, height, oldWidth, oldHeight);
        if (width > 0 && height > 0)
        {
            _game.Resize(width, height);
        }
    }

    protected override void OnDraw(Canvas? canvas)
    {
        base.OnDraw(canvas);
        if (canvas is null)
        {
            return;
        }
        canvas.DrawColor(new Color(18, 18, 24));
        float size = MathF.Min(Width, Height) * 0.35f;
        canvas.Save();
        canvas.Translate(Width * 0.5f, Height * 0.5f);
        canvas.Rotate(_game.RotationDegrees);
        canvas.DrawRect(new RectF(-size * 0.5f, -size * 0.5f, size * 0.5f, size * 0.5f), _paint);
        canvas.Restore();
    }

    protected override void OnDetachedFromWindow()
    {
        Pause();
        _paint.Dispose();
        base.OnDetachedFromWindow();
    }
}
