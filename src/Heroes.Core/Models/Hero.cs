namespace Heroes.Core.Models;

/// <summary>Герой — участник боя и владелец прогресса забега.</summary>
public sealed class Hero
{
    public Hero(HeroClassDefinition heroClass, int manaPotions)
    {
        ArgumentNullException.ThrowIfNull(heroClass);

        if (manaPotions < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(manaPotions),
                manaPotions,
                "Запас зелий маны не может быть отрицательным.");
        }

        Class = heroClass;
        Stats = heroClass.BaseStats;
        Hp = Stats.HpMax;
        Mp = Stats.MpMax;
        ManaPotions = manaPotions;
    }

    /// <summary>Определение класса героя: название, статы и навык.</summary>
    public HeroClassDefinition Class { get; }

    /// <summary>Имя героя для лога и интерфейса — название класса.</summary>
    public string Name => Class.Name;

    /// <summary>Уровень героя; начинается с 1.</summary>
    public int Level { get; set; } = 1;

    /// <summary>Накопленный опыт в пределах текущего уровня.</summary>
    public int Xp { get; set; }

    /// <summary>Сколько опыта нужно для перехода на следующий уровень.</summary>
    public int XpToNext { get; set; }

    /// <summary>Максимальные характеристики героя.</summary>
    public StatBlock Stats { get; set; }

    public int MaxHp => Stats.HpMax;

    public int MaxMp => Stats.MpMax;

    /// <summary>Текущее здоровье.</summary>
    public int Hp { get; set; }

    /// <summary>Текущая мана.</summary>
    public int Mp { get; set; }

    /// <summary>Запас зелий маны.</summary>
    public int ManaPotions { get; set; }

    /// <summary>Классовый навык героя.</summary>
    public SkillDefinition Skill => Class.Skill;
}
