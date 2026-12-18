namespace NovaEngine.Input;

public sealed class VirtualButton
{
    public bool IsPressed { get; private set; }
    public bool WasPressed { get; private set; }
    public bool WasReleased { get; private set; }

    public void Press()
    {
        if (IsPressed)
        {
            return;
        }
        IsPressed = true;
        WasPressed = true;
    }

    public void Release()
    {
        if (!IsPressed)
        {
            return;
        }
        IsPressed = false;
        WasReleased = true;
    }

    public void EndFrame()
    {
        WasPressed = false;
        WasReleased = false;
    }
}
