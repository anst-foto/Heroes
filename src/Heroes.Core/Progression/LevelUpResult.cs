namespace Heroes.Core.Progression;

/// <summary>Итог начисления опыта герою.</summary>
/// <param name="Level">Текущий уровень героя после начисления опыта.</param>
/// <param name="Xp">Остаток опыта в пределах текущего уровня.</param>
/// <param name="XpToNext">Порог опыта для перехода на следующий уровень.</param>
/// <param name="LevelUps">Последовательность повышений уровня.</param>
public sealed record LevelUpResult(
    int Level,
    int Xp,
    int XpToNext,
    IReadOnlyList<LevelUpInfo> LevelUps)
{
    /// <summary>Сколько уровней получено за начисление опыта.</summary>
    public int LevelsGained => LevelUps.Count;
}
