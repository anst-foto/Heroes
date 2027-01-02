namespace Heroes.Core.Randomness;

/// <summary>Детерминированный генератор случайных чисел с заданным seed.</summary>
public sealed class SeededRandom : IRandom
{
    private readonly Random _random;

    /// <summary>Создаёт генератор с заданным начальным значением.</summary>
    /// <param name="seed">Seed для воспроизводимой последовательности чисел.</param>
    public SeededRandom(int seed)
    {
        _random = new Random(seed);
    }

    /// <summary>Возвращает следующее число в диапазоне [0, 1).</summary>
    /// <returns>Случайное число в полуинтервале [0, 1).</returns>
    public double NextDouble()
    {
        return _random.NextDouble();
    }
}
