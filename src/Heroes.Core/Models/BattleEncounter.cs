namespace Heroes.Core.Models;

/// <summary>Сформированная волна: номер, тип врага, seed выбора, награда опытом и готовый враг.</summary>
public sealed record BattleEncounter(
    int Wave,
    EnemyTypeId EnemyTypeId,
    int RngSeed,
    int XpReward,
    Enemy Enemy);
