namespace Heroes.Core.Models;

/// <summary>Линейный прирост характеристик врага за каждую следующую волну.</summary>
/// <param name="HpPerWave">Прирост максимального HP за волну.</param>
/// <param name="AttackPerWave">Прирост Атаки за волну.</param>
/// <param name="DefensePerWave">Прирост Защиты за волну.</param>
/// <param name="SpeedPerWave">Прирост Скорости за волну.</param>
public sealed record EnemyStatGrowth(
    int HpPerWave,
    int AttackPerWave,
    int DefensePerWave,
    int SpeedPerWave);
