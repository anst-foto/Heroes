using Heroes.Core.Models;

namespace Heroes.Core.Saving;

/// <summary>Сериализуемое состояние забега: герой, прогресс и (для снимка «до боя») враг с seed.</summary>
public sealed class SaveData
{
    public int SchemaVersion { get; set; } = SaveFormat.SchemaVersion;

    public DateTimeOffset SavedAtUtc { get; set; }

    public string GameVersion { get; set; } = SaveFormat.GameVersion;

    public RunSaveData Run { get; set; } = new();

    public BattleSaveData? Battle { get; set; }
}

/// <summary>Сохраняемые параметры героя и положение в забеге.</summary>
public sealed class RunSaveData
{
    public HeroClassId ClassId { get; set; }

    public int Level { get; set; }

    public int Xp { get; set; }

    public int XpToNext { get; set; }

    public int Hp { get; set; }

    public int HpMax { get; set; }

    public int Mp { get; set; }

    public int MpMax { get; set; }

    public int ManaPotions { get; set; }

    public int Atk { get; set; }

    public int Def { get; set; }

    public int Speed { get; set; }

    public int Wave { get; set; }

    public int DefeatedWaves { get; set; }
}

/// <summary>Данные волны для снимка «до боя»: зафиксированный тип врага и seed.</summary>
public sealed class BattleSaveData
{
    public EnemyTypeId EnemyTypeId { get; set; }

    public int RngSeed { get; set; }
}
