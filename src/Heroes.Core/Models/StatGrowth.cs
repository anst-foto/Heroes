namespace Heroes.Core.Models;

/// <summary>Прирост характеристик за каждый новый уровень.</summary>
public sealed record StatGrowth(
    int HpPerLevel,
    int MpPerLevel,
    int AttackPerLevel,
    int DefensePerLevel,
    int SpeedPerLevel);
