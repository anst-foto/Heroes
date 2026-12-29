using Heroes.Core.Balance;
using Heroes.Core.Models;

namespace Heroes.Core.Tests;

public class EnemyTypeCatalogTests
{
    [Fact]
    public void All_ReturnsThreeFixedTypesInOrder()
    {
        BalanceConfig balance = ArenaTestData.CreateBalance();

        IReadOnlyList<EnemyTypeDefinition> types = EnemyTypeCatalog.All(balance);

        Assert.Equal(
            new[] { EnemyTypeId.Skeleton, EnemyTypeId.Wolf, EnemyTypeId.Golem },
            types.Select(t => t.Id));
        Assert.Equal(new[] { "Скелет", "Волк", "Голем" }, types.Select(t => t.Name));
        Assert.Equal(
            new[] { "Сбалансированный", "Быстрый", "Крепкий" },
            types.Select(t => t.Role));
    }

    [Fact]
    public void All_TakesNumericParametersFromBalance()
    {
        BalanceConfig balance = ArenaTestData.CreateBalance();

        EnemyTypeDefinition wolf = EnemyTypeCatalog.Get(balance, EnemyTypeId.Wolf);

        Assert.Equal(new StatBlock(20, 0, 5, 1, 6), wolf.BaseStats);
        Assert.Equal(new EnemyStatGrowth(5, 2, 0, 1), wolf.Growth);
        Assert.Equal(12, wolf.BaseXp);
        Assert.Equal(4, wolf.XpPerWave);
    }
}
