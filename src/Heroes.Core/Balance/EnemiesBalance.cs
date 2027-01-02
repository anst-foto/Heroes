using Heroes.Core.Models;

namespace Heroes.Core.Balance;

/// <summary>Числовые параметры врагов и правил выбора типа врага на волне.</summary>
public sealed class EnemiesBalance
{
    /// <summary>Сколько первых волн подряд появляется только «Скелет» (K).</summary>
    public int FirstKWavesSkeletonOnly { get; init; } = 2;

    /// <summary>Вес выбора типа «Скелет» после первых K волн.</summary>
    public double SkeletonWeight { get; init; } = 1;

    /// <summary>Вес выбора типа «Волк» после первых K волн.</summary>
    public double WolfWeight { get; init; } = 1;

    /// <summary>Вес выбора типа «Голем» после первых K волн.</summary>
    public double GolemWeight { get; init; } = 1;

    /// <summary>Параметры типа врага «Скелет».</summary>
    public EnemyTypeBalance Skeleton { get; init; } = new()
    {
        BaseStats = new StatBlock(16, 0, 6, 2, 4),
        Growth = new EnemyStatGrowth(6, 2, 1, 0),
        BaseXp = 10,
        XpPerWave = 4
    };

    /// <summary>Параметры типа врага «Волк».</summary>
    public EnemyTypeBalance Wolf { get; init; } = new()
    {
        BaseStats = new StatBlock(12, 0, 7, 1, 8),
        Growth = new EnemyStatGrowth(4, 2, 0, 1),
        BaseXp = 12,
        XpPerWave = 4
    };

    /// <summary>Параметры типа врага «Голем».</summary>
    public EnemyTypeBalance Golem { get; init; } = new()
    {
        BaseStats = new StatBlock(28, 0, 8, 4, 2),
        Growth = new EnemyStatGrowth(8, 1, 1, 0),
        BaseXp = 16,
        XpPerWave = 5
    };
}
