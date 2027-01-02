namespace Heroes.Core.Models;

/// <summary>Запись лога боя: кто, что и с каким результатом сделал.</summary>
public sealed record CombatLogEntry
{
    public required CombatParticipant Actor { get; init; }

    public required CombatAction Action { get; init; }

    public required string Description { get; init; }

    public int Damage { get; init; }

    public int Healing { get; init; }

    public int ManaSpent { get; init; }

    public int ManaRestored { get; init; }

    public int HeroHpAfter { get; init; }

    public int HeroMpAfter { get; init; }

    public int EnemyHpAfter { get; init; }

    public int ManaPotionsAfter { get; init; }
}
