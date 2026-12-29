namespace Heroes.Core.Models;

/// <summary>Описание типа врага: идентификатор, название, роль, базовые статы, прирост за волну и опыт.</summary>
public sealed record EnemyTypeDefinition(
    EnemyTypeId Id,
    string Name,
    string Role,
    string Description,
    StatBlock BaseStats,
    EnemyStatGrowth Growth,
    int BaseXp,
    int XpPerWave);
