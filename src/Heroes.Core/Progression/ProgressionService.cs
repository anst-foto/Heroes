using Heroes.Core.Balance;
using Heroes.Core.Models;

namespace Heroes.Core.Progression;

/// <summary>Создание героя по классу, опыт, уровни, прирост характеристик и восстановление после победы.</summary>
public sealed class ProgressionService
{
    private readonly BalanceConfig _balance;

    public ProgressionService(BalanceConfig balance)
    {
        ArgumentNullException.ThrowIfNull(balance);
        _balance = balance;
    }

    /// <summary>Создаёт героя 1-го уровня выбранного класса со стартовыми статами и запасом зелий из баланса.</summary>
    public Hero CreateHero(HeroClassId classId)
    {
        HeroClassDefinition heroClass = HeroClassCatalog.All(_balance).Single(c => c.Id == classId);
        Hero hero = new(heroClass, _balance.Potions.StartingStock);
        hero.XpToNext = GetXpToNextLevel(hero.Level);

        return hero;
    }

    /// <summary>
    /// Порог опыта для перехода с уровня <paramref name="level"/> на следующий:
    /// <c>baseXp + stepXp × (level − 1)</c>.
    /// </summary>
    public int GetXpToNextLevel(int level)
    {
        if (level < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(level), level, "Уровень героя начинается с 1.");
        }

        long threshold = _balance.Experience.BaseXp + (long)_balance.Experience.StepXp * (level - 1);

        if (threshold <= 0)
        {
            throw new InvalidOperationException(
                "Порог следующего уровня должен быть положительным: проверьте параметры experience в balance.json.");
        }

        if (threshold > int.MaxValue)
        {
            throw new InvalidOperationException("Порог следующего уровня превышает допустимое значение.");
        }

        return (int)threshold;
    }

    /// <summary>
    /// Начисляет герою опыт и повышает уровни, пока накопленного опыта хватает.
    /// Текущие HP/MP при этом не меняются — полное восстановление происходит после победы.
    /// </summary>
    public LevelUpResult GainExperience(Hero hero, int experience)
    {
        ArgumentNullException.ThrowIfNull(hero);

        if (experience < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(experience), experience, "Опыт не может быть отрицательным.");
        }

        if (hero.XpToNext <= 0)
        {
            throw new InvalidOperationException("У героя не задан положительный порог следующего уровня.");
        }

        hero.Xp = checked(hero.Xp + experience);

        List<LevelUpInfo> levelUps = [];

        while (hero.Xp >= hero.XpToNext)
        {
            hero.Xp -= hero.XpToNext;
            hero.Level++;
            hero.Stats = hero.Stats.AddGrowth(hero.Class.Growth);
            hero.XpToNext = GetXpToNextLevel(hero.Level);
            levelUps.Add(new LevelUpInfo(hero.Level, hero.Stats));
        }

        return new LevelUpResult(hero.Level, hero.Xp, hero.XpToNext, levelUps);
    }

    /// <summary>Восстанавливает HP и MP до максимума и добавляет 1 зелье маны, если лимит не достигнут.</summary>
    public void RestoreAfterVictory(Hero hero)
    {
        ArgumentNullException.ThrowIfNull(hero);

        hero.Hp = hero.MaxHp;
        hero.Mp = hero.MaxMp;

        int maxPotions = Math.Max(0, _balance.Potions.MaxStock);

        if (hero.ManaPotions < maxPotions)
        {
            hero.ManaPotions++;
        }
    }

    /// <summary>Начисляет опыт за победу и восстанавливает героя: HP/MP полностью, +1 зелье маны до лимита.</summary>
    public LevelUpResult ApplyVictory(Hero hero, int experience)
    {
        LevelUpResult result = GainExperience(hero, experience);
        RestoreAfterVictory(hero);

        return result;
    }
}
