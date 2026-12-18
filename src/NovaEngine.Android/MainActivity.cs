using Android.App;
using Android.Content.PM;
using Android.OS;

namespace NovaEngine.Android;

[Activity(Name = "com.nova.engine.MainActivity", Label = "NovaEngine", MainLauncher = true, LaunchMode = LaunchMode.SingleTask, ConfigurationChanges = ConfigChanges.Orientation | ConfigChanges.ScreenSize | ConfigChanges.KeyboardHidden)]
public sealed class MainActivity : Activity
{
    private GameSurfaceView? _gameView;

    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);
        _gameView = new GameSurfaceView(this);
        SetContentView(_gameView);
    }

    protected override void OnResume()
    {
        base.OnResume();
        _gameView?.Resume();
    }

    protected override void OnPause()
    {
        _gameView?.Pause();
        base.OnPause();
    }

    protected override void OnDestroy()
    {
        _gameView?.Pause();
        _gameView?.Dispose();
        _gameView = null;
        base.OnDestroy();
    }
}
