namespace Heroes.Core.Models;

/// <summary>Действие в бою. Для врага доступна только базовая атака.</summary>
public enum CombatAction
{
    /// <summary>Базовая атака.</summary>
    Attack,

    /// <summary>Классовый навык героя.</summary>
    Skill,

    /// <summary>Использование зелья маны.</summary>
    ManaPotion,
}
