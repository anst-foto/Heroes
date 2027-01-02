using Heroes.Core.Arena;
using Heroes.Core.Balance;
using Heroes.Core.Models;
using Heroes.Core.Randomness;

namespace Heroes.Core.Tests;

public class ArenaServiceTests
{
    [Fact]
    public void ChooseEnemyType_FirstKWaves_ReturnsSkeletonWithoutUsingRandom()
    {
        BalanceConfig balance = ArenaTestData.CreateBalance(firstKWavesSkeletonOnly: 2);
        ArenaService arena = new(balance);
        StubRandom random = new(0.5);

        Assert.Equal(EnemyTypeId.Skeleton, arena.ChooseEnemyType(1, random));
        Assert.Equal(EnemyTypeId.Skeleton, arena.ChooseEnemyType(2, random));
        Assert.Equal(0, random.Calls);
    }

    [Theory]
    [InlineData(0.00, EnemyTypeId.Skeleton)]
    [InlineData(0.24, EnemyTypeId.Skeleton)]
    [InlineData(0.25, EnemyTypeId.Wolf)]
    [InlineData(0.50, EnemyTypeId.Wolf)]
    [InlineData(0.74, EnemyTypeId.Wolf)]
    [InlineData(0.75, EnemyTypeId.Golem)]
    [InlineData(0.99, EnemyTypeId.Golem)]
    public void ChooseEnemyType_AfterK_UsesWeights(double roll, EnemyTypeId expected)
    {
        BalanceConfig balance = ArenaTestData.CreateBalance(firstKWavesSkeletonOnly: 2);
        ArenaService arena = new(balance);

        EnemyTypeId actual = arena.ChooseEnemyType(3, new StubRandom(roll));

        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData(0.0)]
    [InlineData(0.5)]
    [InlineData(0.99)]
    public void ChooseEnemyType_SkipsTypesWithZeroWeight(double roll)
    {
        BalanceConfig balance = ArenaTestData.CreateBalance(
            firstKWavesSkeletonOnly: 0,
            skeletonWeight: 0,
            wolfWeight: 1,
            golemWeight: 0);
        ArenaService arena = new(balance);

        Assert.Equal(EnemyTypeId.Wolf, arena.ChooseEnemyType(1, new StubRandom(roll)));
    }

    [Fact]
    public void ChooseEnemyType_WithNonPositiveTotalWeight_Throws()
    {
        BalanceConfig balance = ArenaTestData.CreateBalance(
            firstKWavesSkeletonOnly: 0,
            skeletonWeight: 0,
            wolfWeight: 0,
            golemWeight: 0);
        ArenaService arena = new(balance);

        Assert.Throws<InvalidOperationException>(() => arena.ChooseEnemyType(1, new StubRandom(0.5)));
    }

    [Fact]
    public void ChooseEnemyType_WithNegativeWeight_Throws()
    {
        BalanceConfig balance = ArenaTestData.CreateBalance(
            firstKWavesSkeletonOnly: 0,
            skeletonWeight: -1,
            wolfWeight: 1,
            golemWeight: 0);
        ArenaService arena = new(balance);

        Assert.Throws<InvalidOperationException>(() => arena.ChooseEnemyType(1, new StubRandom(0.5)));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-3)]
    public void InvalidWave_Throws(int wave)
    {
        BalanceConfig balance = ArenaTestData.CreateBalance();
        ArenaService arena = new(balance);

        Assert.Throws<ArgumentOutOfRangeException>(() => arena.ChooseEnemyType(wave, new StubRandom(0.5)));
        Assert.Throws<ArgumentOutOfRangeException>(() => arena.GetScaledStats(EnemyTypeId.Skeleton, wave));
        Assert.Throws<ArgumentOutOfRangeException>(() => arena.GetXpReward(EnemyTypeId.Skeleton, wave));
        Assert.Throws<ArgumentOutOfRangeException>(() => arena.CreateEncounter(wave, seed: 1));
    }

    [Theory]
    [InlineData(EnemyTypeId.Skeleton, 1, 30, 6, 3, 4)]
    [InlineData(EnemyTypeId.Skeleton, 3, 46, 10, 5, 4)]
    [InlineData(EnemyTypeId.Wolf, 2, 25, 7, 1, 7)]
    [InlineData(EnemyTypeId.Golem, 4, 76, 16, 11, 2)]
    public void GetScaledStats_UsesLinearPerStatScaling(
        EnemyTypeId typeId,
        int wave,
        int expectedHp,
        int expectedAttack,
        int expectedDefense,
        int expectedSpeed)
    {
        BalanceConfig balance = ArenaTestData.CreateBalance();
        ArenaService arena = new(balance);

        StatBlock stats = arena.GetScaledStats(typeId, wave);

        Assert.Equal(new StatBlock(expectedHp, 0, expectedAttack, expectedDefense, expectedSpeed), stats);
    }

    [Theory]
    [InlineData(EnemyTypeId.Skeleton, 1, 10)]
    [InlineData(EnemyTypeId.Skeleton, 3, 16)]
    [InlineData(EnemyTypeId.Wolf, 2, 16)]
    [InlineData(EnemyTypeId.Golem, 4, 30)]
    public void GetXpReward_UsesLinearFormula(EnemyTypeId typeId, int wave, int expectedXp)
    {
        BalanceConfig balance = ArenaTestData.CreateBalance();
        ArenaService arena = new(balance);

        Assert.Equal(expectedXp, arena.GetXpReward(typeId, wave));
    }

    [Fact]
    public void CreateEncounter_BuildsScaledEnemyWithRewardAndSeed()
    {
        BalanceConfig balance = ArenaTestData.CreateBalance(firstKWavesSkeletonOnly: 2);
        ArenaService arena = new(balance);

        BattleEncounter encounter = arena.CreateEncounter(wave: 3, seed: 42);

        EnemyTypeId expectedType = arena.ChooseEnemyType(3, new SeededRandom(42));
        Assert.Equal(3, encounter.Wave);
        Assert.Equal(42, encounter.RngSeed);
        Assert.Equal(expectedType, encounter.EnemyTypeId);
        Assert.Equal(arena.GetScaledStats(expectedType, 3), encounter.Enemy.Stats);
        Assert.Equal(arena.GetXpReward(expectedType, 3), encounter.XpReward);
        Assert.Equal(encounter.Enemy.MaxHp, encounter.Enemy.Hp);
        Assert.False(string.IsNullOrWhiteSpace(encounter.Enemy.Name));
    }

    [Fact]
    public void CreateEncounter_WithSameSeed_IsDeterministic()
    {
        BalanceConfig balance = ArenaTestData.CreateBalance(firstKWavesSkeletonOnly: 2);
        ArenaService arena = new(balance);

        BattleEncounter first = arena.CreateEncounter(wave: 5, seed: 1234);
        BattleEncounter second = arena.CreateEncounter(wave: 5, seed: 1234);

        Assert.Equal(first.EnemyTypeId, second.EnemyTypeId);
        Assert.Equal(first.XpReward, second.XpReward);
        Assert.Equal(first.Enemy.Name, second.Enemy.Name);
        Assert.Equal(first.Enemy.Stats, second.Enemy.Stats);
        Assert.Equal(first.Enemy.Hp, second.Enemy.Hp);
    }

    [Fact]
    public void CreateEncounter_FirstKWaves_AlwaysSkeleton()
    {
        BalanceConfig balance = ArenaTestData.CreateBalance(firstKWavesSkeletonOnly: 2);
        ArenaService arena = new(balance);

        BattleEncounter encounter = arena.CreateEncounter(wave: 2, seed: 999);

        Assert.Equal(EnemyTypeId.Skeleton, encounter.EnemyTypeId);
        Assert.Equal("Скелет", encounter.Enemy.Name);
        Assert.Equal(new StatBlock(38, 0, 8, 4, 4), encounter.Enemy.Stats);
        Assert.Equal(13, encounter.XpReward);
    }

    private sealed class StubRandom : IRandom
    {
        private readonly double _value;

        public StubRandom(double value)
        {
            _value = value;
        }

        public int Calls { get; private set; }

        public double NextDouble()
        {
            Calls++;
            return _value;
        }
    }
}
