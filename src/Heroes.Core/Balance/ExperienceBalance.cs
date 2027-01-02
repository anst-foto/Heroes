namespace Heroes.Core.Balance;

/// <summary>Числовые параметры опыта и порога следующего уровня.</summary>
public sealed class ExperienceBalance
{
    /// <summary>Базовый порог опыта для перехода с 1-го уровня на 2-й (baseXp).</summary>
    public int BaseXp { get; init; } = 25;

    /// <summary>Прирост порога за каждый следующий уровень (stepXp).</summary>
    public int StepXp { get; init; } = 15;
}
