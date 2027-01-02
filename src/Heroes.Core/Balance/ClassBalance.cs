using Heroes.Core.Models;

namespace Heroes.Core.Balance;

/// <summary>Числовые параметры одного класса: стартовые статы, приросты и навык.</summary>
public sealed class ClassBalance
{
    public StatBlock BaseStats { get; init; } = new(0, 0, 0, 0, 0);

    public StatGrowth Growth { get; init; } = new(0, 0, 0, 0, 0);

    public SkillBalance Skill { get; init; } = new();
}
