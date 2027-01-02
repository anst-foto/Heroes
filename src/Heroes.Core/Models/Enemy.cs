namespace Heroes.Core.Models;

/// <summary>Враг — противник героя в бою один на один.</summary>
public sealed class Enemy
{
    /// <summary>Создаёт врага с указанным именем и характеристиками.</summary>
    /// <param name="name">Имя врага для лога и интерфейса.</param>
    /// <param name="stats">Характеристики врага; текущее HP равно максимальному.</param>
    public Enemy(string name, StatBlock stats)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNull(stats);

        Name = name;
        Stats = stats;
        Hp = stats.HpMax;
    }

    /// <summary>Имя врага для лога и интерфейса.</summary>
    public string Name { get; }

    /// <summary>Максимальные характеристики врага.</summary>
    public StatBlock Stats { get; set; }

    /// <summary>Максимальное здоровье врага.</summary>
    public int MaxHp => Stats.HpMax;

    /// <summary>Текущее здоровье.</summary>
    public int Hp { get; set; }
}
