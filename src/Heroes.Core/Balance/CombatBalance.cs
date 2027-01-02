namespace Heroes.Core.Balance;

/// <summary>Числовые параметры формул боя.</summary>
public sealed class CombatBalance
{
    /// <summary>Коэффициент силы атаки (k_атаки).</summary>
    public double AttackFactor { get; init; } = 1.0;

    /// <summary>Коэффициент влияния Защиты (k_защиты).</summary>
    public double DefenseFactor { get; init; } = 0.5;

    /// <summary>Минимальный урон любого удара, в том числе навыка.</summary>
    public int MinDamage { get; init; } = 2;
}
