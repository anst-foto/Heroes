using Heroes.Core.Models;

namespace Heroes.Core.Balance;

/// <summary>Числовые параметры одного типа врага: базовые статы, прирост за волну и опыт.</summary>
public sealed class EnemyTypeBalance
{
    public StatBlock BaseStats { get; init; } = new(0, 0, 0, 0, 0);

    public EnemyStatGrowth Growth { get; init; } = new(0, 0, 0, 0);

    public int BaseXp { get; init; }

    public int XpPerWave { get; init; }
}
