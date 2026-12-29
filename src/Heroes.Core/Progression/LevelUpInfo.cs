using Heroes.Core.Models;

namespace Heroes.Core.Progression;

/// <summary>Результат одного повышения уровня: новый уровень и характеристики после прироста.</summary>
public sealed record LevelUpInfo(int Level, StatBlock Stats);
