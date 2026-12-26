namespace Heroes.Core.Models;

/// <summary>Результат одного действия в бою.</summary>
public sealed record ActionResult(
    IReadOnlyList<CombatLogEntry> Entries,
    bool IsCombatFinished,
    CombatStatus Status);
