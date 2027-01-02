namespace Heroes.Core.Models;

/// <summary>Состояние боя с точки зрения героя.</summary>
public enum CombatStatus
{
    /// <summary>Бой продолжается.</summary>
    InProgress,

    /// <summary>Герой победил.</summary>
    Victory,

    /// <summary>Герой потерпел поражение.</summary>
    Defeat,
}
