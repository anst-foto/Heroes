using Heroes.Core.Models;

namespace Heroes.Core.Saving;

/// <summary>Сериализуемое состояние забега: герой, прогресс и (для снимка «до боя») враг с seed.</summary>
public sealed class SaveData
{
    /// <summary>Версия формата сохранения.</summary>
    public int SchemaVersion { get; set; } = SaveFormat.SchemaVersion;

    /// <summary>Время создания сохранения в UTC.</summary>
    public DateTimeOffset SavedAtUtc { get; set; }

    /// <summary>Версия игры, создавшей сохранение.</summary>
    public string GameVersion { get; set; } = SaveFormat.GameVersion;

    /// <summary>Состояние героя и положение в забеге.</summary>
    public RunSaveData Run { get; set; } = new();

    /// <summary>Данные волны для снимка «до боя»; <c>null</c> для остальных сохранений.</summary>
    public BattleSaveData? Battle { get; set; }
}

/// <summary>Сохраняемые параметры героя и положение в забеге.</summary>
public sealed class RunSaveData
{
    /// <summary>Идентификатор класса героя.</summary>
    public HeroClassId ClassId { get; set; }

    /// <summary>Уровень героя.</summary>
    public int Level { get; set; }

    /// <summary>Накопленный опыт в пределах текущего уровня.</summary>
    public int Xp { get; set; }

    /// <summary>Порог опыта для перехода на следующий уровень.</summary>
    public int XpToNext { get; set; }

    /// <summary>Текущее здоровье.</summary>
    public int Hp { get; set; }

    /// <summary>Максимальное здоровье.</summary>
    public int HpMax { get; set; }

    /// <summary>Текущая мана.</summary>
    public int Mp { get; set; }

    /// <summary>Максимальная мана.</summary>
    public int MpMax { get; set; }

    /// <summary>Запас зелий маны.</summary>
    public int ManaPotions { get; set; }

    /// <summary>Атака.</summary>
    public int Atk { get; set; }

    /// <summary>Защита.</summary>
    public int Def { get; set; }

    /// <summary>Скорость.</summary>
    public int Speed { get; set; }

    /// <summary>Номер текущей волны.</summary>
    public int Wave { get; set; }

    /// <summary>Число побеждённых волн.</summary>
    public int DefeatedWaves { get; set; }
}

/// <summary>Данные волны для снимка «до боя»: зафиксированный тип врага и seed.</summary>
public sealed class BattleSaveData
{
    /// <summary>Тип врага, зафиксированный для волны.</summary>
    public EnemyTypeId EnemyTypeId { get; set; }

    /// <summary>Seed генератора случайных чисел для выбора типа врага.</summary>
    public int RngSeed { get; set; }
}
