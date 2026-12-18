using NovaEngine.Core.Math;

namespace NovaEngine.SampleGame;

public struct Transform
{
    public Transform(Vector3 position, float rotationY, Vector3 scale)
    {
        Position = position;
        RotationY = rotationY;
        Scale = scale;
    }

    public Vector3 Position;
    public float RotationY;
    public Vector3 Scale;
}
