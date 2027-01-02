namespace Heroes.Core.Models;

/// <summary>Прирост характеристик за каждый новый уровень.</summary>
/// <param name="HpPerLevel">Прирост максимального HP за уровень.</param>
/// <param name="MpPerLevel">Прирост максимальной маны за уровень.</param>
/// <param name="AttackPerLevel">Прирост Атаки за уровень.</param>
/// <param name="DefensePerLevel">Прирост Защиты за уровень.</param>
/// <param name="SpeedPerLevel">Прирост Скорости за уровень.</param>
public sealed record StatGrowth(
    int HpPerLevel,
    int MpPerLevel,
    int AttackPerLevel,
    int DefensePerLevel,
    int SpeedPerLevel);
