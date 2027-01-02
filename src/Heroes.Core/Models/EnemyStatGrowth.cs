namespace Heroes.Core.Models;

/// <summary>Линейный прирост характеристик врага за каждую следующую волну.</summary>
public sealed record EnemyStatGrowth(
    int HpPerWave,
    int AttackPerWave,
    int DefensePerWave,
    int SpeedPerWave);
