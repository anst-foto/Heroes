namespace Heroes.Core.Balance;

/// <summary>Параметры интерфейса: число строк лога боя.</summary>
public sealed class UiBalance
{
    /// <summary>Сколько последних записей лога боя показывать на экране (N).</summary>
    public int BattleLogLines { get; init; } = 4;
}
