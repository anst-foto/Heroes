namespace Heroes.Core.Models;

/// <summary>Результат одного действия в бою.</summary>
/// <param name="Entries">Записи лога, добавленные действием.</param>
/// <param name="IsCombatFinished">Признак завершения боя после действия.</param>
/// <param name="Status">Состояние боя после действия.</param>
public sealed record ActionResult(
    IReadOnlyList<CombatLogEntry> Entries,
    bool IsCombatFinished,
    CombatStatus Status);
