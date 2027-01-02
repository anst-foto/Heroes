namespace Heroes.Core.Balance;

/// <summary>Числовые параметры навыка класса.</summary>
public sealed class SkillBalance
{
    public int ManaCost { get; init; }

    public double PowerMultiplier { get; init; }

    public double DefenseIgnoreFraction { get; init; }

    public double HealFraction { get; init; }
}
