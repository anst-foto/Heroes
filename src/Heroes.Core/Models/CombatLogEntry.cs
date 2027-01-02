namespace Heroes.Core.Models;

/// <summary>Запись лога боя: кто, что и с каким результатом сделал.</summary>
public sealed record CombatLogEntry
{
    /// <summary>Кто выполнил действие.</summary>
    public required CombatParticipant Actor { get; init; }

    /// <summary>Выполненное действие.</summary>
    public required CombatAction Action { get; init; }

    /// <summary>Текстовое описание действия для лога и интерфейса.</summary>
    public required string Description { get; init; }

    /// <summary>Нанесённый урон (0, если действие не наносило урона).</summary>
    public int Damage { get; init; }

    /// <summary>Восстановленное здоровье (0, если лечения не было).</summary>
    public int Healing { get; init; }

    /// <summary>Потраченная мана (0, если мана не тратилась).</summary>
    public int ManaSpent { get; init; }

    /// <summary>Восстановленная мана (0, если мана не восстанавливалась).</summary>
    public int ManaRestored { get; init; }

    /// <summary>HP героя после действия.</summary>
    public int HeroHpAfter { get; init; }

    /// <summary>MP героя после действия.</summary>
    public int HeroMpAfter { get; init; }

    /// <summary>HP врага после действия.</summary>
    public int EnemyHpAfter { get; init; }

    /// <summary>Оставшийся запас зелий маны после действия.</summary>
    public int ManaPotionsAfter { get; init; }
}
