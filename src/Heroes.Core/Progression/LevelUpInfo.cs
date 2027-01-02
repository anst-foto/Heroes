using Heroes.Core.Models;

namespace Heroes.Core.Progression;

/// <summary>Результат одного повышения уровня: новый уровень и характеристики после прироста.</summary>
/// <param name="Level">Новый уровень героя.</param>
/// <param name="Stats">Характеристики героя после прироста.</param>
public sealed record LevelUpInfo(int Level, StatBlock Stats);
