using Heroes.Core.Balance;
using Heroes.Core.Models;

namespace Heroes.Cli.Tests;

internal static class TestBalance
{
    public static BalanceConfig Create()
    {
        return CreateWithSkeleton(new StatBlock(15, 0, 4, 2, 3));
    }

    public static BalanceConfig CreateWithSkeleton(
        StatBlock skeletonStats,
        EnemyStatGrowth? skeletonGrowth = null,
        int skeletonBaseXp = 10,
        int skeletonXpPerWave = 5,
        int startingStock = 2,
        int maxStock = 3,
        int battleLogLines = 4)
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
            Combat = new CombatBalance
            {
                AttackFactor = 1.0,
                DefenseFactor = 1.0,
                MinDamage = 2
            },
            Potions = new PotionsBalance
            {
                ManaRestore = 6,
                StartingStock = startingStock,
                MaxStock = maxStock
            },
            Experience = new ExperienceBalance
            {
                BaseXp = 10,
                StepXp = 5
            },
            Enemies = new EnemiesBalance
            {
                FirstKWavesSkeletonOnly = 2,
                SkeletonWeight = 1,
                WolfWeight = 1,
                GolemWeight = 1,
                Skeleton = new EnemyTypeBalance
                {
                    BaseStats = skeletonStats,
                    Growth = skeletonGrowth ?? new EnemyStatGrowth(0, 0, 0, 0),
                    BaseXp = skeletonBaseXp,
                    XpPerWave = skeletonXpPerWave
                },
                Wolf = new EnemyTypeBalance
                {
                    BaseStats = new StatBlock(10, 0, 6, 1, 10),
                    Growth = new EnemyStatGrowth(0, 0, 0, 0),
                    BaseXp = 12,
                    XpPerWave = 4
                },
                Golem = new EnemyTypeBalance
                {
                    BaseStats = new StatBlock(30, 0, 8, 5, 1),
                    Growth = new EnemyStatGrowth(0, 0, 0, 0),
                    BaseXp = 15,
                    XpPerWave = 5
                }
            },
            Ui = new UiBalance
            {
                BattleLogLines = battleLogLines
            }
        };
    }
}
