using Heroes.Core.Balance;
using Heroes.Core.Models;

namespace Heroes.Core.Tests;

internal static class ArenaTestData
{
    public static BalanceConfig CreateBalance(
        int firstKWavesSkeletonOnly = 2,
        double skeletonWeight = 1,
        double wolfWeight = 2,
        double golemWeight = 1)
    {
        return new BalanceConfig
        {
            Enemies = new EnemiesBalance
            {
                FirstKWavesSkeletonOnly = firstKWavesSkeletonOnly,
                SkeletonWeight = skeletonWeight,
                WolfWeight = wolfWeight,
                GolemWeight = golemWeight,
                Skeleton = new EnemyTypeBalance
                {
                    BaseStats = new StatBlock(30, 0, 6, 3, 4),
                    Growth = new EnemyStatGrowth(8, 2, 1, 0),
                    BaseXp = 10,
                    XpPerWave = 3
                },
                Wolf = new EnemyTypeBalance
                {
                    BaseStats = new StatBlock(20, 0, 5, 1, 6),
                    Growth = new EnemyStatGrowth(5, 2, 0, 1),
                    BaseXp = 12,
                    XpPerWave = 4
                },
                Golem = new EnemyTypeBalance
                {
                    BaseStats = new StatBlock(40, 0, 7, 5, 2),
                    Growth = new EnemyStatGrowth(12, 3, 2, 0),
                    BaseXp = 15,
                    XpPerWave = 5
                }
            }
        };
    }
}
