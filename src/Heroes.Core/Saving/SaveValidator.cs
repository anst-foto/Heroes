using Heroes.Core.Models;

namespace Heroes.Core.Saving;

internal static class SaveValidator
{
    public static string? Validate(SaveData? data, SaveSlot slot)
    {
        if (data is null)
        {
            return "Сохранение повреждено: пустой файл.";
        }

        if (data.SchemaVersion != SaveFormat.SchemaVersion)
        {
            return $"Несовместимая версия сохранения ({data.SchemaVersion}).";
        }

        if (data.SavedAtUtc == default)
        {
            return "Сохранение повреждено: не указана дата.";
        }

        if (string.IsNullOrWhiteSpace(data.GameVersion))
        {
            return "Сохранение повреждено: не указана версия игры.";
        }

        if (data.Run is null)
        {
            return "Сохранение повреждено: нет данных забега.";
        }

        RunSaveData run = data.Run;

        if (!Enum.IsDefined(run.ClassId))
        {
            return "Сохранение повреждено: неизвестный класс героя.";
        }

        if (run.Level < 1 || run.Xp < 0 || run.XpToNext <= 0)
        {
            return "Сохранение повреждено: недопустимые параметры опыта.";
        }

        if (run.HpMax < 0 || run.Hp < 0 || run.Hp > run.HpMax)
        {
            return "Сохранение повреждено: недопустимые HP.";
        }

        if (run.MpMax < 0 || run.Mp < 0 || run.Mp > run.MpMax)
        {
            return "Сохранение повреждено: недопустимые MP.";
        }

        if (run.ManaPotions < 0 || run.Atk < 0 || run.Def < 0 || run.Speed < 0)
        {
            return "Сохранение повреждено: недопустимые характеристики.";
        }

        if (run.Wave < 1 || run.DefeatedWaves < 0 || run.DefeatedWaves == int.MaxValue
            || run.Wave != run.DefeatedWaves + 1)
        {
            return "Сохранение повреждено: недопустимый номер волны.";
        }

        if (slot == SaveSlot.AutoPreBattle && data.Battle is null)
        {
            return "Снимок «до боя» повреждён: нет данных врага.";
        }

        if (slot != SaveSlot.AutoPreBattle && data.Battle is not null)
        {
            return "Сохранение повреждено: лишние данные боя.";
        }

        if (data.Battle is not null && !Enum.IsDefined(data.Battle.EnemyTypeId))
        {
            return "Сохранение повреждено: неизвестный тип врага.";
        }

        return null;
    }

    public static string? ValidateRecords(RecordsData? data)
    {
        if (data is null)
        {
            return "Файл рекордов пуст или повреждён.";
        }

        if (data.SchemaVersion != SaveFormat.SchemaVersion)
        {
            return $"Несовместимая версия файла рекордов ({data.SchemaVersion}).";
        }

        if (data.Best is not null)
        {
            if (data.Best.DefeatedWaves < 1)
            {
                return "Файл рекордов повреждён: недопустимое число волн.";
            }

            if (!Enum.IsDefined(data.Best.ClassId))
            {
                return "Файл рекордов повреждён: неизвестный класс.";
            }

            if (data.Best.AchievedAtUtc == default)
            {
                return "Файл рекордов повреждён: не указана дата.";
            }
        }

        return null;
    }
}
