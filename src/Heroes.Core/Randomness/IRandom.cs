namespace Heroes.Core.Randomness;

/// <summary>Источник случайности для выбора типа врага; допускает детерминированную реализацию.</summary>
public interface IRandom
{
    /// <summary>Возвращает число в диапазоне [0, 1).</summary>
    /// <returns>Случайное число в полуинтервале [0, 1).</returns>
    double NextDouble();
}
