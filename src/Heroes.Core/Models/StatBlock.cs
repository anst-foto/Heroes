namespace Heroes.Core.Models;

/// <summary>Боевые характеристики участника боя (героя или врага).</summary>
public sealed record StatBlock(int HpMax, int MpMax, int Attack, int Defense, int Speed)
{
    /// <summary>Возвращает характеристики, увеличенные на прирост за указанное число уровней.</summary>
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
