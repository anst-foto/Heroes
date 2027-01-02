namespace Heroes.Core.Models;

/// <summary>Враг — противник героя в бою один на один.</summary>
public sealed class Enemy
{
    public Enemy(string name, StatBlock stats)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNull(stats);

        Name = name;
        Stats = stats;
        Hp = stats.HpMax;
    }

    public string Name { get; }

    /// <summary>Максимальные характеристики врага.</summary>
    public StatBlock Stats { get; set; }

    public int MaxHp => Stats.HpMax;

    /// <summary>Текущее здоровье.</summary>
    public int Hp { get; set; }
}
