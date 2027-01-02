using Heroes.Core.Balance;
using Heroes.Core.Models;
using Heroes.Core.Progression;

namespace Heroes.Core.Tests;

public class ProgressionServiceTests
{
    [Fact]
    public void CreateHero_AllClasses_UseBaseStatsStartingStockAndSkill()
    {
        BalanceConfig balance = ProgressionTestData.CreateBalance(startingStock: 2);
        ProgressionService service = new(balance);

        Hero warrior = service.CreateHero(HeroClassId.Warrior);
        Hero mage = service.CreateHero(HeroClassId.Mage);
        Hero priest = service.CreateHero(HeroClassId.Priest);

        Assert.Equal("Воин", warrior.Name);
        Assert.Equal("Тяжёлый удар", warrior.Skill.Name);
        Assert.Equal(new StatBlock(40, 8, 10, 4, 5), warrior.Stats);
        Assert.Equal(40, warrior.Hp);
        Assert.Equal(8, warrior.Mp);
        Assert.Equal(2, warrior.ManaPotions);
        Assert.Equal(1, warrior.Level);
        Assert.Equal(0, warrior.Xp);
        Assert.Equal(10, warrior.XpToNext);

        Assert.Equal(new StatBlock(25, 20, 8, 2, 6), mage.Stats);
        Assert.Equal("Огненный шар", mage.Skill.Name);
        Assert.Equal(25, mage.Hp);
        Assert.Equal(20, mage.Mp);
        Assert.Equal(2, mage.ManaPotions);
        Assert.Equal(10, mage.XpToNext);

        Assert.Equal(new StatBlock(30, 18, 5, 3, 4), priest.Stats);
        Assert.Equal("Исцеление", priest.Skill.Name);
        Assert.Equal(SkillKind.Heal, priest.Skill.Kind);
        Assert.Equal(30, priest.Hp);
        Assert.Equal(18, priest.Mp);
        Assert.Equal(1, priest.Level);
        Assert.Equal(0, priest.Xp);
        Assert.Equal(10, priest.XpToNext);
    }

    [Fact]
    public void GetXpToNextLevel_UsesLinearFormula()
    {
        ProgressionService service = new(ProgressionTestData.CreateBalance(baseXp: 10, stepXp: 5));

        Assert.Equal(10, service.GetXpToNextLevel(1));
        Assert.Equal(15, service.GetXpToNextLevel(2));
        Assert.Equal(20, service.GetXpToNextLevel(3));
        Assert.Equal(60, service.GetXpToNextLevel(11));
    }

    [Fact]
    public void GetXpToNextLevel_WithZeroStepXp_StaysConstant()
    {
        ProgressionService service = new(ProgressionTestData.CreateBalance(baseXp: 10, stepXp: 0));

        Assert.Equal(10, service.GetXpToNextLevel(1));
        Assert.Equal(10, service.GetXpToNextLevel(5));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void GetXpToNextLevel_InvalidLevel_Throws(int level)
    {
        ProgressionService service = new(ProgressionTestData.CreateBalance());

        Assert.Throws<ArgumentOutOfRangeException>(() => service.GetXpToNextLevel(level));
    }

    [Fact]
    public void GetXpToNextLevel_NonPositiveThreshold_Throws()
    {
        ProgressionService zeroService = new(ProgressionTestData.CreateBalance(baseXp: 0, stepXp: 0));
        ProgressionService decreasingService = new(ProgressionTestData.CreateBalance(baseXp: 5, stepXp: -5));

        Assert.Throws<InvalidOperationException>(() => zeroService.GetXpToNextLevel(1));
        Assert.Throws<InvalidOperationException>(() => decreasingService.GetXpToNextLevel(2));
    }

    [Fact]
    public void GainExperience_BelowThreshold_AddsXpWithoutLevelUp()
    {
        ProgressionService service = new(ProgressionTestData.CreateBalance(baseXp: 10, stepXp: 5));
        Hero hero = service.CreateHero(HeroClassId.Warrior);
        StatBlock statsBefore = hero.Stats;

        LevelUpResult result = service.GainExperience(hero, 4);

        Assert.Equal(1, hero.Level);
        Assert.Equal(4, hero.Xp);
        Assert.Equal(10, hero.XpToNext);
        Assert.Equal(statsBefore, hero.Stats);
        Assert.Equal(0, result.LevelsGained);
        Assert.Empty(result.LevelUps);
        Assert.Equal(1, result.Level);
        Assert.Equal(4, result.Xp);
        Assert.Equal(10, result.XpToNext);
        Assert.Equal(40, hero.Hp);
        Assert.Equal(8, hero.Mp);
    }

    [Fact]
    public void GainExperience_ReachesThreshold_LevelsUpAndAppliesGrowth()
    {
        ProgressionService service = new(ProgressionTestData.CreateBalance(baseXp: 10, stepXp: 5));
        Hero hero = service.CreateHero(HeroClassId.Warrior);

        LevelUpResult result = service.GainExperience(hero, 10);

        StatBlock expectedStats = new StatBlock(45, 9, 12, 5, 6);
        Assert.Equal(2, hero.Level);
        Assert.Equal(0, hero.Xp);
        Assert.Equal(15, hero.XpToNext);
        Assert.Equal(expectedStats, hero.Stats);
        Assert.Equal(45, hero.MaxHp);
        Assert.Equal(9, hero.MaxMp);
        Assert.Equal(40, hero.Hp);
        Assert.Equal(8, hero.Mp);
        Assert.Equal(1, result.LevelsGained);
        LevelUpInfo levelUp = Assert.Single(result.LevelUps);
        Assert.Equal(2, levelUp.Level);
        Assert.Equal(expectedStats, levelUp.Stats);
    }

    [Fact]
    public void GainExperience_MultipleLevelUps_CarriesOverflowAndAppliesGrowthEachTime()
    {
        ProgressionService service = new(ProgressionTestData.CreateBalance(baseXp: 10, stepXp: 5));
        Hero hero = service.CreateHero(HeroClassId.Warrior);

        LevelUpResult result = service.GainExperience(hero, 50);

        Assert.Equal(4, hero.Level);
        Assert.Equal(5, hero.Xp);
        Assert.Equal(25, hero.XpToNext);
        Assert.Equal(3, result.LevelsGained);
        Assert.Equal(new[] { 2, 3, 4 }, result.LevelUps.Select(u => u.Level));
        Assert.Equal(new StatBlock(45, 9, 12, 5, 6), result.LevelUps[0].Stats);
        Assert.Equal(new StatBlock(50, 10, 14, 6, 7), result.LevelUps[1].Stats);
        Assert.Equal(new StatBlock(55, 11, 16, 7, 8), result.LevelUps[2].Stats);
        Assert.Equal(new StatBlock(55, 11, 16, 7, 8), hero.Stats);
        Assert.Equal(40, hero.Hp);
    }

    [Fact]
    public void GainExperience_AccumulatesAcrossCalls()
    {
        ProgressionService service = new(ProgressionTestData.CreateBalance(baseXp: 10, stepXp: 5));
        Hero hero = service.CreateHero(HeroClassId.Warrior);

        service.GainExperience(hero, 6);
        LevelUpResult result = service.GainExperience(hero, 6);

        Assert.Equal(2, hero.Level);
        Assert.Equal(2, hero.Xp);
        Assert.Equal(15, hero.XpToNext);
        Assert.Equal(new StatBlock(45, 9, 12, 5, 6), hero.Stats);
        Assert.Equal(1, result.LevelsGained);
    }

    [Fact]
    public void GainExperience_ThrowsForNegativeExperience_AndDoesNotChangeHero()
    {
        ProgressionService service = new(ProgressionTestData.CreateBalance());
        Hero hero = service.CreateHero(HeroClassId.Warrior);

        Assert.Throws<ArgumentOutOfRangeException>(() => service.GainExperience(hero, -1));

        Assert.Equal(1, hero.Level);
        Assert.Equal(0, hero.Xp);
        Assert.Equal(new StatBlock(40, 8, 10, 4, 5), hero.Stats);
    }

    [Fact]
    public void GainExperience_WithoutPositiveThreshold_Throws()
    {
        BalanceConfig balance = ProgressionTestData.CreateBalance();
        ProgressionService service = new(balance);
        HeroClassDefinition warriorClass = HeroClassCatalog.All(balance).Single(c => c.Id == HeroClassId.Warrior);
        Hero hero = new(warriorClass, 0);

        Assert.Throws<InvalidOperationException>(() => service.GainExperience(hero, 5));

        Assert.Equal(0, hero.Xp);
        Assert.Equal(1, hero.Level);
    }

    [Fact]
    public void ApplyVictory_LevelsUpRestoresFullHpMpAndAddsPotion()
    {
        ProgressionService service = new(ProgressionTestData.CreateBalance(baseXp: 10, stepXp: 5, maxStock: 3));
        Hero hero = service.CreateHero(HeroClassId.Warrior);
        hero.Hp = 12;
        hero.Mp = 2;
        hero.ManaPotions = 2;

        LevelUpResult result = service.ApplyVictory(hero, 10);

        Assert.Equal(2, result.Level);
        Assert.Equal(1, result.LevelsGained);
        Assert.Equal(45, hero.MaxHp);
        Assert.Equal(9, hero.MaxMp);
        Assert.Equal(45, hero.Hp);
        Assert.Equal(9, hero.Mp);
        Assert.Equal(3, hero.ManaPotions);
    }

    [Fact]
    public void ApplyVictory_DoesNotExceedPotionLimit()
    {
        ProgressionService service = new(ProgressionTestData.CreateBalance(maxStock: 3));
        Hero hero = service.CreateHero(HeroClassId.Warrior);
        hero.Hp = 1;
        hero.Mp = 0;
        hero.ManaPotions = 3;

        service.ApplyVictory(hero, 0);

        Assert.Equal(1, hero.Level);
        Assert.Equal(40, hero.Hp);
        Assert.Equal(8, hero.Mp);
        Assert.Equal(3, hero.ManaPotions);
    }

    [Fact]
    public void RestoreAfterVictory_RestoresHpMpAndIncrementsPotion()
    {
        ProgressionService service = new(ProgressionTestData.CreateBalance(maxStock: 3));
        Hero hero = service.CreateHero(HeroClassId.Warrior);
        hero.Hp = 5;
        hero.Mp = 1;
        hero.ManaPotions = 1;

        service.RestoreAfterVictory(hero);

        Assert.Equal(40, hero.Hp);
        Assert.Equal(8, hero.Mp);
        Assert.Equal(2, hero.ManaPotions);
    }

    [Fact]
    public void StatBlock_AddGrowth_AddsGrowthPerLevel()
    {
        StatBlock stats = new(40, 8, 10, 4, 5);
        StatGrowth growth = new(5, 1, 2, 1, 1);

        Assert.Equal(new StatBlock(45, 9, 12, 5, 6), stats.AddGrowth(growth));
        Assert.Equal(new StatBlock(55, 11, 16, 7, 8), stats.AddGrowth(growth, 3));
        Assert.Equal(stats, stats.AddGrowth(growth, 0));
    }

    [Fact]
    public void StatBlock_AddGrowth_NegativeLevels_Throws()
    {
        StatBlock stats = new(40, 8, 10, 4, 5);
        StatGrowth growth = new(5, 1, 2, 1, 1);

        Assert.Throws<ArgumentOutOfRangeException>(() => stats.AddGrowth(growth, -1));
    }
}
