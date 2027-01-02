namespace Heroes.Core.Progression;

/// <summary>Итог начисления опыта герою.</summary>
public sealed record LevelUpResult(
    int Level,
    int Xp,
    int XpToNext,
    IReadOnlyList<LevelUpInfo> LevelUps)
{
    public int LevelsGained => LevelUps.Count;
}
