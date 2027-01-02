using Heroes.Core.Models;

namespace Heroes.Core.Balance;

/// <summary>Числовые параметры одного типа врага: базовые статы, прирост за волну и опыт.</summary>
public sealed class EnemyTypeBalance
{
    /// <summary>Базовые характеристики врага на 1-й волне.</summary>
    public StatBlock BaseStats { get; init; } = new(0, 0, 0, 0, 0);

    /// <summary>Линейный прирост характеристик за каждую следующую волну.</summary>
    public EnemyStatGrowth Growth { get; init; } = new(0, 0, 0, 0);

    /// <summary>Базовое количество опыта за врага на 1-й волне.</summary>
    public int BaseXp { get; init; }

    /// <summary>Прирост опыта за врага с каждой следующей волной.</summary>
    public int XpPerWave { get; init; }
}
