using Heroes.Core.Balance;
using Heroes.Core.Models;

namespace Heroes.Core.Tests;

internal static class ProgressionTestData
{
    public static BalanceConfig CreateBalance(
        int baseXp = 10,
        int stepXp = 5,
        int startingStock = 2,
        int maxStock = 3,
        int manaRestore = 6)
    {
        return new BalanceConfig
        {
            Classes = new ClassesBalance
            {
                Warrior = CreateClass(
                    new StatBlock(40, 8, 10, 4, 5),
                    new StatGrowth(5, 1, 2, 1, 1),
                    new SkillBalance { ManaCost = 2, PowerMultiplier = 1.5 }),
                Mage = CreateClass(
                    new StatBlock(25, 20, 8, 2, 6),
                    new StatGrowth(2, 3, 1, 0, 1),
                    new SkillBalance { ManaCost = 3, PowerMultiplier = 1.75, DefenseIgnoreFraction = 0.25 }),
                Priest = CreateClass(
                    new StatBlock(30, 18, 5, 3, 4),
                    new StatGrowth(3, 2, 1, 1, 1),
                    new SkillBalance { ManaCost = 4, HealFraction = 0.3 })
            },
            Combat = new CombatBalance
            {
                AttackFactor = 1.0,
                DefenseFactor = 1.0,
                MinDamage = 2
            },
            Potions = new PotionsBalance
            {
                ManaRestore = manaRestore,
                StartingStock = startingStock,
                MaxStock = maxStock
            },
            Experience = new ExperienceBalance
            {
                BaseXp = baseXp,
                StepXp = stepXp
            }
        };
    }

    private static ClassBalance CreateClass(StatBlock baseStats, StatGrowth growth, SkillBalance skill)
    {
        return new ClassBalance
        {
            BaseStats = baseStats,
            Growth = growth,
            Skill = skill
        };
    }
}
