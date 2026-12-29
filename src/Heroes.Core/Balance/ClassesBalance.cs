namespace Heroes.Core.Balance;

/// <summary>Числовые параметры трёх классов героя.</summary>
public sealed class ClassesBalance
{
    public ClassBalance Warrior { get; init; } = new();

    public ClassBalance Mage { get; init; } = new();

    public ClassBalance Priest { get; init; } = new();
}
