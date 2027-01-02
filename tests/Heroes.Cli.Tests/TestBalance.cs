using Heroes.Core.Balance;
using Heroes.Core.Models;

namespace Heroes.Cli.Tests;

internal static class TestBalance
{
    public static BalanceConfig Create()
    {
        return new BalanceConfig
        {
            Classes = new ClassesBalance
            {
                Warrior = new ClassBalance
                {
                    BaseStats = new StatBlock(40, 8, 10, 4, 5),
                    Growth = new StatGrowth(5, 1, 2, 1, 1),
                    Skill = new SkillBalance { ManaCost = 2, PowerMultiplier = 1.5 }
                },
                Mage = new ClassBalance
                {
                    BaseStats = new StatBlock(25, 20, 8, 2, 6),
                    Growth = new StatGrowth(2, 3, 1, 0, 1),
                    Skill = new SkillBalance { ManaCost = 3, PowerMultiplier = 1.75, DefenseIgnoreFraction = 0.25 }
                },
                Priest = new ClassBalance
                {
                    BaseStats = new StatBlock(30, 18, 5, 3, 4),
                    Growth = new StatGrowth(3, 2, 1, 1, 1),
                    Skill = new SkillBalance { ManaCost = 4, HealFraction = 0.3 }
                }
            },
            Potions = new PotionsBalance
            {
                ManaRestore = 6,
                StartingStock = 2,
                MaxStock = 3
            }
        };
    }
}
