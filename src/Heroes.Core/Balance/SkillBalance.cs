namespace Heroes.Core.Balance;

/// <summary>Числовые параметры навыка класса.</summary>
public sealed class SkillBalance
{
    /// <summary>Стоимость навыка в MP.</summary>
    public int ManaCost { get; init; }

    /// <summary>Множитель силы атаки для навыка урона.</summary>
    public double PowerMultiplier { get; init; }

    /// <summary>Доля игнорируемой Защиты цели (от 0 до 1).</summary>
    public double DefenseIgnoreFraction { get; init; }

    /// <summary>Доля максимального HP, восстанавливаемая навыком лечения.</summary>
    public double HealFraction { get; init; }
}
