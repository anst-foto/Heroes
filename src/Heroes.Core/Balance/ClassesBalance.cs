using Heroes.Core.Models;

namespace Heroes.Core.Balance;

/// <summary>Числовые параметры трёх классов героя.</summary>
public sealed class ClassesBalance
{
    /// <summary>Параметры класса «Воин».</summary>
    public ClassBalance Warrior { get; init; } = new()
    {
        BaseStats = new StatBlock(40, 8, 9, 6, 5),
        Growth = new StatGrowth(6, 1, 2, 1, 1),
        Skill = new SkillBalance
        {
            ManaCost = 2,
            PowerMultiplier = 1.5,
            DefenseIgnoreFraction = 0,
            HealFraction = 0
        }
    };

    /// <summary>Параметры класса «Маг».</summary>
    public ClassBalance Mage { get; init; } = new()
    {
        BaseStats = new StatBlock(32, 22, 11, 3, 6),
        Growth = new StatGrowth(4, 1, 2, 1, 1),
        Skill = new SkillBalance
        {
            ManaCost = 5,
            PowerMultiplier = 1.75,
            DefenseIgnoreFraction = 0.35,
            HealFraction = 0
        }
    };

    /// <summary>Параметры класса «Жрец».</summary>
    public ClassBalance Priest { get; init; } = new()
    {
        BaseStats = new StatBlock(34, 20, 8, 4, 4),
        Growth = new StatGrowth(5, 2, 2, 1, 1),
        Skill = new SkillBalance
        {
            ManaCost = 3,
            PowerMultiplier = 0,
            DefenseIgnoreFraction = 0,
            HealFraction = 0.5
        }
    };
}
