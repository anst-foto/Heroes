namespace Heroes.Core.Saving;

/// <summary>Слоты сохранения: два автослота и три ручных слота.</summary>
public enum SaveSlot
{
    /// <summary>Автосохранение перед боем (снимок «до боя»).</summary>
    AutoPreBattle,

    /// <summary>Автосохранение после боя (снимок «после боя»).</summary>
    AutoPostBattle,

    /// <summary>Ручной слот 1.</summary>
    Manual1,

    /// <summary>Ручной слот 2.</summary>
    Manual2,

    /// <summary>Ручной слот 3.</summary>
    Manual3
}
