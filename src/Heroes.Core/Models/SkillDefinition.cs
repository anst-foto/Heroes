namespace Heroes.Core.Models;

/// <summary>Определение навыка класса: название, тип эффекта и числовые параметры.</summary>
/// <param name="Name">Название навыка.</param>
/// <param name="Kind">Тип эффекта навыка.</param>
/// <param name="ManaCost">Стоимость навыка в MP.</param>
/// <param name="PowerMultiplier">Множитель силы атаки для навыка урона.</param>
/// <param name="DefenseIgnoreFraction">Доля игнорируемой Защиты цели (от 0 до 1).</param>
/// <param name="HealFraction">Доля максимального HP, восстанавливаемая навыком лечения.</param>
public sealed record SkillDefinition(
    string Name,
    SkillKind Kind,
    int ManaCost,
    double PowerMultiplier,
    double DefenseIgnoreFraction,
    double HealFraction);
