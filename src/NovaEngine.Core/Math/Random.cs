namespace NovaEngine.Core.Math;

public sealed class Random
{
    private readonly System.Random _random;

    public Random() : this(Environment.TickCount)
    {
    }

    public Random(int seed) => _random = new System.Random(seed);

    public int Next(int maxValue) => _random.Next(maxValue);
    public int Next(int minValue, int maxValue) => _random.Next(minValue, maxValue);
    public float NextFloat() => (float)_random.NextDouble();
    public float NextFloat(float minValue, float maxValue) => minValue + (maxValue - minValue) * NextFloat();
    public bool NextBool() => _random.Next(2) == 1;
    public Vector2 NextVector2(float minValue, float maxValue) => new(NextFloat(minValue, maxValue), NextFloat(minValue, maxValue));
    public Vector3 NextVector3(float minValue, float maxValue) => new(NextFloat(minValue, maxValue), NextFloat(minValue, maxValue), NextFloat(minValue, maxValue));
}
