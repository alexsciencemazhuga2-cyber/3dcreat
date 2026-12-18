namespace NovaEngine.Core.Math;

public static class Mathf
{
    public const float Pi = MathF.PI;
    public const float TwoPi = Pi * 2f;
    public const float Deg2Rad = Pi / 180f;
    public const float Rad2Deg = 180f / Pi;
    public const float Epsilon = 0.00001f;

    public static float Clamp(float value, float min, float max) => System.Math.Clamp(value, min, max);
    public static int Clamp(int value, int min, int max) => System.Math.Clamp(value, min, max);
    public static float Clamp01(float value) => System.Math.Clamp(value, 0f, 1f);
    public static float Lerp(float start, float end, float amount) => start + (end - start) * amount;
    public static float LerpClamped(float start, float end, float amount) => Lerp(start, end, Clamp01(amount));
    public static float InverseLerp(float start, float end, float value) => start.Equals(end) ? 0f : Clamp01((value - start) / (end - start));
    public static float SmoothStep(float value)
    {
        float t = Clamp01(value);
        return t * t * (3f - 2f * t);
    }
    public static float Repeat(float value, float length)
    {
        if (length <= 0f)
        {
            throw new ArgumentOutOfRangeException(nameof(length));
        }
        return value - MathF.Floor(value / length) * length;
    }
    public static float PingPong(float value, float length)
    {
        float repeated = Repeat(value, length * 2f);
        return length - MathF.Abs(repeated - length);
    }
    public static float MoveTowards(float current, float target, float maxDelta)
    {
        if (MathF.Abs(target - current) <= maxDelta)
        {
            return target;
        }
        return current + MathF.Sign(target - current) * maxDelta;
    }
    public static float Sign(float value) => value < 0f ? -1f : value > 0f ? 1f : 0f;
    public static bool IsNearlyEqual(float left, float right, float epsilon = Epsilon) => MathF.Abs(left - right) <= epsilon;
    public static int FloorToInt(float value) => (int)MathF.Floor(value);
    public static int CeilingToInt(float value) => (int)MathF.Ceiling(value);
    public static int RoundToInt(float value) => (int)MathF.Round(value);
    public static float DegreesToRadians(float degrees) => degrees * Deg2Rad;
    public static float RadiansToDegrees(float radians) => radians * Rad2Deg;
}
