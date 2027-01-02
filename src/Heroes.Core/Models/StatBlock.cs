namespace Heroes.Core.Models;

/// <summary>Боевые характеристики участника боя (героя или врага).</summary>
/// <param name="HpMax">Максимальное здоровье.</param>
/// <param name="MpMax">Максимальная мана.</param>
/// <param name="Attack">Атака.</param>
/// <param name="Defense">Защита.</param>
/// <param name="Speed">Скорость.</param>
public sealed record StatBlock(int HpMax, int MpMax, int Attack, int Defense, int Speed)
{
    /// <summary>Возвращает характеристики, увеличенные на прирост за указанное число уровней.</summary>
    /// <param name="growth">Прирост характеристик за уровень.</param>
    /// <param name="levels">Число уровней (по умолчанию 1).</param>
    /// <returns>Новые характеристики после прироста.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="levels"/> отрицателен.</exception>
    public StatBlock AddGrowth(StatGrowth growth, int levels = 1)
    {
        ArgumentNullException.ThrowIfNull(growth);

        if (levels < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(levels),
                levels,
                "Число уровней не может быть отрицательным.");
        }

        return new StatBlock(
            HpMax + growth.HpPerLevel * levels,
            MpMax + growth.MpPerLevel * levels,
            Attack + growth.AttackPerLevel * levels,
            Defense + growth.DefensePerLevel * levels,
            Speed + growth.SpeedPerLevel * levels);
    }
}
