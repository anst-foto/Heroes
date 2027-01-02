using Heroes.Core.Models;

namespace Heroes.Core.Saving;

/// <summary>Файл рекордов: лучшая пройденная волна, класс и дата достижения.</summary>
public sealed class RecordsData
{
    /// <summary>Версия формата файла рекордов.</summary>
    public int SchemaVersion { get; set; } = SaveFormat.SchemaVersion;

    /// <summary>Лучший результат; <c>null</c>, если рекордов ещё нет.</summary>
    public BestRecord? Best { get; set; }
}

/// <summary>Лучший результат забега: число пройденных волн, класс героя и время достижения.</summary>
public sealed class BestRecord
{
    /// <summary>Число побеждённых волн.</summary>
    public int DefeatedWaves { get; set; }

    /// <summary>Класс героя, которым установлен рекорд.</summary>
    public HeroClassId ClassId { get; set; }

    /// <summary>Время установления рекорда в UTC.</summary>
    public DateTimeOffset AchievedAtUtc { get; set; }
}
