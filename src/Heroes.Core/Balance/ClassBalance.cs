using Heroes.Core.Models;

namespace Heroes.Core.Balance;

/// <summary>Числовые параметры одного класса: стартовые статы, приросты и навык.</summary>
public sealed class ClassBalance
{
    /// <summary>Стартовые характеристики класса.</summary>
    public StatBlock BaseStats { get; init; } = new(0, 0, 0, 0, 0);

    /// <summary>Прирост характеристик за каждый уровень.</summary>
    public StatGrowth Growth { get; init; } = new(0, 0, 0, 0, 0);

    /// <summary>Параметры навыка класса.</summary>
    public SkillBalance Skill { get; init; } = new();
}
