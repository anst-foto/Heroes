namespace Heroes.Core.Models;

/// <summary>Сформированная волна: номер, тип врага, seed выбора, награда опытом и готовый враг.</summary>
/// <param name="Wave">Номер волны.</param>
/// <param name="EnemyTypeId">Тип врага, зафиксированный для волны.</param>
/// <param name="RngSeed">Seed выбора типа врага.</param>
/// <param name="XpReward">Награда опытом за победу над врагом.</param>
/// <param name="Enemy">Готовый враг с масштабированными характеристиками.</param>
public sealed record BattleEncounter(
    int Wave,
    EnemyTypeId EnemyTypeId,
    int RngSeed,
    int XpReward,
    Enemy Enemy);
