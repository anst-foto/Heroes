using Heroes.Core.Balance;

namespace Heroes.Core.Models;

/// <summary>Состояние текущего боя: участники, очерёдность хода, лог и исход.</summary>
public sealed class CombatState
{
    private readonly List<CombatLogEntry> _log = [];

    internal CombatState(Hero hero, Enemy enemy, CombatParticipant firstActor, BalanceConfig balance)
    {
        Hero = hero;
        Enemy = enemy;
        CurrentActor = firstActor;
        Balance = balance;
    }

    /// <summary>Герой — участник боя.</summary>
    public Hero Hero { get; }

    /// <summary>Враг — противник героя.</summary>
    public Enemy Enemy { get; }

    /// <summary>Параметры баланса, используемые в бою.</summary>
    public BalanceConfig Balance { get; }

    /// <summary>Полная история боя в порядке выполнения действий.</summary>
    public IReadOnlyList<CombatLogEntry> Log => _log;

    /// <summary>Чей сейчас ход.</summary>
    public CombatParticipant CurrentActor { get; internal set; }

    /// <summary>Исход боя; <see cref="CombatStatus.InProgress"/>, пока бой идёт.</summary>
    public CombatStatus Status { get; internal set; } = CombatStatus.InProgress;

    /// <summary>Бой завершён победой или поражением героя.</summary>
    public bool IsFinished => Status != CombatStatus.InProgress;

    internal void AddLog(CombatLogEntry entry)
    {
        _log.Add(entry);
    }
}
