using Heroes.Core.Balance;
using Heroes.Core.Models;

namespace Heroes.Core.Tests;

public class HeroClassCatalogTests
{
    [Fact]
    public void All_ReturnsThreeFixedClassesInOrder()
    {
        IReadOnlyList<HeroClassDefinition> classes = HeroClassCatalog.All(new BalanceConfig());

        Assert.Equal(
            [HeroClassId.Warrior, HeroClassId.Mage, HeroClassId.Priest],
            classes.Select(c => c.Id));
        Assert.Equal(["Воин", "Маг", "Жрец"], classes.Select(c => c.Name));
        Assert.Equal(
            ["Тяжёлый удар", "Огненный шар", "Исцеление"],
            classes.Select(c => c.Skill.Name));
        Assert.Equal(
            [SkillKind.Damage, SkillKind.Damage, SkillKind.Heal],
            classes.Select(c => c.Skill.Kind));
    }

    [Fact]
    public void All_TakesNumericParametersFromBalance()
    {
        const string json = """
                            {
                              "classes": {
                                "mage": {
                                  "baseStats": { "hpMax": 18, "mpMax": 15, "attack": 4, "defense": 1, "speed": 4 },
                                  "growth": { "hpPerLevel": 2, "mpPerLevel": 3, "attackPerLevel": 1, "defensePerLevel": 0, "speedPerLevel": 1 },
                                  "skill": { "manaCost": 5, "powerMultiplier": 1.7, "defenseIgnoreFraction": 0.25, "healFraction": 0 }
                                }
                              }
                            }
                            """;
        BalanceConfig balance = BalanceConfig.Parse(json);

        HeroClassDefinition mage = HeroClassCatalog.All(balance).Single(c => c.Id == HeroClassId.Mage);

        Assert.Equal(new StatBlock(18, 15, 4, 1, 4), mage.BaseStats);
        Assert.Equal(new StatGrowth(2, 3, 1, 0, 1), mage.Growth);
        Assert.Equal(5, mage.Skill.ManaCost);
        Assert.Equal(1.7, mage.Skill.PowerMultiplier);
        Assert.Equal(0.25, mage.Skill.DefenseIgnoreFraction);
    }

    [Fact]
    public void All_NullBalance_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => HeroClassCatalog.All(null!));
    }
}
