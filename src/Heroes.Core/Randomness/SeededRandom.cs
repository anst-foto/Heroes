namespace Heroes.Core.Randomness;

/// <summary>Детерминированный генератор случайных чисел с заданным seed.</summary>
public sealed class SeededRandom : IRandom
{
    private readonly Random _random;

    public SeededRandom(int seed)
    {
        _random = new Random(seed);
    }

    public double NextDouble()
    {
        return _random.NextDouble();
    }
}
