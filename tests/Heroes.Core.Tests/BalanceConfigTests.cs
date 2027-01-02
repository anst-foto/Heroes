using System.Text.Json;

using Heroes.Core.Balance;
using Heroes.Core.Models;

namespace Heroes.Core.Tests;

public class BalanceConfigTests
{
    [Fact]
    public void Load_MissingFile_ReturnsDefaultConfig()
    {
        string path = Path.Combine(Path.GetTempPath(), $"heroes-missing-{Guid.NewGuid():N}.json");

        BalanceConfig config = BalanceConfig.Load(path);

        Assert.Equal(new StatBlock(40, 8, 9, 6, 5), config.Classes.Warrior.BaseStats);
        Assert.Equal(new StatGrowth(4, 1, 2, 1, 1), config.Classes.Mage.Growth);
        Assert.NotNull(config.Classes.Priest.Skill);
    }

    [Fact]
    public void Defaults_MatchShippedBalanceJson()
    {
        string root = FindRepositoryRoot();
        BalanceConfig fromFile = BalanceConfig.Load(Path.Combine(root, "src", "Heroes.Cli", "balance.json"));
        BalanceConfig defaults = new();
        JsonSerializerOptions options = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

        Assert.Equal(JsonSerializer.Serialize(defaults, options), JsonSerializer.Serialize(fromFile, options));
        Assert.Equal(new StatBlock(32, 22, 11, 3, 6), defaults.Classes.Mage.BaseStats);
        Assert.Equal(0.5, defaults.Classes.Priest.Skill.HealFraction);
        Assert.Equal(8, defaults.Potions.ManaRestore);
        Assert.Equal(25, defaults.Experience.BaseXp);
        Assert.Equal(15, defaults.Experience.StepXp);
        Assert.Equal(8, defaults.Enemies.Golem.Growth.HpPerWave);
    }

    [Fact]
    public void Parse_ReadsClassParametersFromJson()
    {
        const string json = """
                            {
                              "classes": {
                                "warrior": {
                                  "baseStats": { "hpMax": 30, "mpMax": 5, "attack": 6, "defense": 4, "speed": 3 },
                                  "growth": { "hpPerLevel": 5, "mpPerLevel": 1, "attackPerLevel": 2, "defensePerLevel": 1, "speedPerLevel": 1 },
                                  "skill": { "manaCost": 3, "powerMultiplier": 1.5, "defenseIgnoreFraction": 0, "healFraction": 0 }
                                }
                              }
                            }
                            """;

        BalanceConfig config = BalanceConfig.Parse(json);

        Assert.Equal(new StatBlock(30, 5, 6, 4, 3), config.Classes.Warrior.BaseStats);
        Assert.Equal(new StatGrowth(5, 1, 2, 1, 1), config.Classes.Warrior.Growth);
        Assert.Equal(3, config.Classes.Warrior.Skill.ManaCost);
        Assert.Equal(1.5, config.Classes.Warrior.Skill.PowerMultiplier);
        Assert.Equal(new StatBlock(32, 22, 11, 3, 6), config.Classes.Mage.BaseStats);
    }

    [Fact]
    public void Load_ExistingFile_ReadsValues()
    {
        string path = Path.Combine(Path.GetTempPath(), $"heroes-balance-{Guid.NewGuid():N}.json");
        try
        {
            File.WriteAllText(
                path,
                """{ "classes": { "priest": { "skill": { "manaCost": 4, "healFraction": 0.3 } } } }""");

            BalanceConfig config = BalanceConfig.Load(path);

            Assert.Equal(4, config.Classes.Priest.Skill.ManaCost);
            Assert.Equal(0.3, config.Classes.Priest.Skill.HealFraction);
            Assert.Equal(new StatBlock(40, 8, 9, 6, 5), config.Classes.Warrior.BaseStats);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void Parse_ReadsCombatAndPotionParameters()
    {
        const string json = """
                            {
                              "combat": { "attackFactor": 1.2, "defenseFactor": 0.8, "minDamage": 3 },
                              "potions": { "manaRestore": 6, "startingStock": 2, "maxStock": 5 }
                            }
                            """;

        BalanceConfig config = BalanceConfig.Parse(json);

        Assert.Equal(1.2, config.Combat.AttackFactor);
        Assert.Equal(0.8, config.Combat.DefenseFactor);
        Assert.Equal(3, config.Combat.MinDamage);
        Assert.Equal(6, config.Potions.ManaRestore);
        Assert.Equal(2, config.Potions.StartingStock);
        Assert.Equal(5, config.Potions.MaxStock);
    }

    [Fact]
    public void Parse_ReadsExperienceParameters()
    {
        const string json = """
                            {
                              "experience": { "baseXp": 10, "stepXp": 5 }
                            }
                            """;

        BalanceConfig config = BalanceConfig.Parse(json);

        Assert.Equal(10, config.Experience.BaseXp);
        Assert.Equal(5, config.Experience.StepXp);
    }

    [Fact]
    public void Parse_ReadsEnemyParameters()
    {
        const string json = """
                            {
                              "enemies": {
                                "firstKWavesSkeletonOnly": 2,
                                "skeletonWeight": 1,
                                "wolfWeight": 2,
                                "golemWeight": 1,
                                "skeleton": {
                                  "baseStats": { "hpMax": 30, "mpMax": 0, "attack": 6, "defense": 3, "speed": 4 },
                                  "growth": { "hpPerWave": 8, "attackPerWave": 2, "defensePerWave": 1, "speedPerWave": 0 },
                                  "baseXp": 10,
                                  "xpPerWave": 3
                                }
                              }
                            }
                            """;

        BalanceConfig config = BalanceConfig.Parse(json);

        Assert.Equal(2, config.Enemies.FirstKWavesSkeletonOnly);
        Assert.Equal(1, config.Enemies.SkeletonWeight);
        Assert.Equal(2, config.Enemies.WolfWeight);
        Assert.Equal(1, config.Enemies.GolemWeight);
        Assert.Equal(new StatBlock(30, 0, 6, 3, 4), config.Enemies.Skeleton.BaseStats);
        Assert.Equal(new EnemyStatGrowth(8, 2, 1, 0), config.Enemies.Skeleton.Growth);
        Assert.Equal(10, config.Enemies.Skeleton.BaseXp);
        Assert.Equal(3, config.Enemies.Skeleton.XpPerWave);
    }

    [Fact]
    public void Parse_InvalidJson_ThrowsJsonException()
    {
        Assert.ThrowsAny<JsonException>(() => BalanceConfig.Parse("{"));
    }

    private static string FindRepositoryRoot()
    {
        DirectoryInfo? directory = new(AppContext.BaseDirectory);

        while (directory is not null)
        {
            if (File.Exists(Path.Combine(directory.FullName, "Heroes.slnx")))
            {
                return directory.FullName;
            }

            directory = directory.Parent;
        }

        throw new InvalidOperationException("Не найден корень репозитория (Heroes.slnx).");
    }
}
