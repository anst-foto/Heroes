namespace Heroes.Core.Balance;

/// <summary>Числовые параметры врагов и правил выбора типа врага на волне.</summary>
public sealed class EnemiesBalance
{
    /// <summary>Сколько первых волн подряд появляется только «Скелет» (K).</summary>
    public int FirstKWavesSkeletonOnly { get; init; }

    public double SkeletonWeight { get; init; }

    public double WolfWeight { get; init; }

    public double GolemWeight { get; init; }

    public EnemyTypeBalance Skeleton { get; init; } = new();

    public EnemyTypeBalance Wolf { get; init; } = new();

    public EnemyTypeBalance Golem { get; init; } = new();
}
