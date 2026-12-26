namespace Heroes.Core.Models;

/// <summary>Боевые характеристики участника боя (героя или врага).</summary>
public sealed record StatBlock(int HpMax, int MpMax, int Attack, int Defense, int Speed);
