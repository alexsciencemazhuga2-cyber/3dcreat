using NovaEngine.Core.Math;

namespace NovaEngine.Input;

public sealed class InputSystem
{
    private readonly Dictionary<string, VirtualButton> _buttons = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, VirtualJoystick> _joysticks = new(StringComparer.OrdinalIgnoreCase);

    public VirtualButton CreateButton(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        VirtualButton button = new();
        _buttons[name] = button;
        return button;
    }

    public VirtualJoystick CreateJoystick(string name, Vector2 center, float radius)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        VirtualJoystick joystick = new(center, radius);
        _joysticks[name] = joystick;
        return joystick;
    }

    public VirtualButton GetButton(string action) => _buttons[action];
    public VirtualJoystick GetJoystick(string action) => _joysticks[action];

    public bool IsPressed(string action) => _buttons.TryGetValue(action, out VirtualButton? button) && button.IsPressed;
    public bool WasPressed(string action) => _buttons.TryGetValue(action, out VirtualButton? button) && button.WasPressed;
    public Vector2 GetAxis(string action) => _joysticks.TryGetValue(action, out VirtualJoystick? joystick) ? joystick.Direction : Vector2.Zero;

    public void RebindButton(string action, VirtualButton button)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(action);
        ArgumentNullException.ThrowIfNull(button);
        _buttons[action] = button;
    }

    public void RebindJoystick(string action, VirtualJoystick joystick)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(action);
        ArgumentNullException.ThrowIfNull(joystick);
        _joysticks[action] = joystick;
    }

    public void EndFrame()
    {
        foreach (VirtualButton button in _buttons.Values)
        {
            button.EndFrame();
        }
    }
}
