namespace Heroes.Core.Balance;

/// <summary>Числовые параметры зелий маны.</summary>
public sealed class PotionsBalance
{
    /// <summary>Сколько MP восстанавливает одно зелье.</summary>
    public int ManaRestore { get; init; } = 8;

    /// <summary>Стартовый запас зелий при начале забега.</summary>
    public int StartingStock { get; init; } = 2;

    /// <summary>Максимальный запас зелий.</summary>
    public int MaxStock { get; init; } = 3;
}
