namespace Heroes.Core.Models;

/// <summary>Определение навыка класса: название, тип эффекта и числовые параметры.</summary>
public sealed record SkillDefinition(
    string Name,
    SkillKind Kind,
    int ManaCost,
    double PowerMultiplier,
    double DefenseIgnoreFraction,
    double HealFraction);
