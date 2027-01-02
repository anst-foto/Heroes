using Heroes.Core.Models;

namespace Heroes.Core.Saving;

/// <summary>Файл рекордов: лучшая пройденная волна, класс и дата достижения.</summary>
public sealed class RecordsData
{
    public int SchemaVersion { get; set; } = SaveFormat.SchemaVersion;

    public BestRecord? Best { get; set; }
}

public sealed class BestRecord
{
    public int DefeatedWaves { get; set; }

    public HeroClassId ClassId { get; set; }

    public DateTimeOffset AchievedAtUtc { get; set; }
}
