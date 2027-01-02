using System.Text.Json;

namespace Heroes.Core.Saving;

/// <summary>Результат чтения слота: данные, отсутствие файла (оба поля null) или ошибка.</summary>
public sealed record SlotInfo(SaveSlot Slot, SaveData? Data, string? Error)
{
    public bool IsEmpty => Data is null && Error is null;

    public bool IsCorrupted => Error is not null;

    public bool HasData => Data is not null;
}

/// <summary>Файловый репозиторий слотов сохранения с атомарной записью.</summary>
public sealed class SaveRepository
{
    private readonly string _savesDirectory;

    public SaveRepository(string savesDirectory)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(savesDirectory);
        _savesDirectory = savesDirectory;
    }

    public string SavesDirectory => _savesDirectory;

    public static string GetFileName(SaveSlot slot)
    {
        return slot switch
        {
            SaveSlot.AutoPreBattle => "autosave-pre-battle.json",
            SaveSlot.AutoPostBattle => "autosave-post-battle.json",
            SaveSlot.Manual1 => "slot-1.json",
            SaveSlot.Manual2 => "slot-2.json",
            SaveSlot.Manual3 => "slot-3.json",
            _ => throw new ArgumentOutOfRangeException(nameof(slot), slot, "Неизвестный слот сохранения.")
        };
    }

    public string GetPath(SaveSlot slot)
    {
        return Path.Combine(_savesDirectory, GetFileName(slot));
    }

    public bool Exists(SaveSlot slot)
    {
        return File.Exists(GetPath(slot));
    }

    public SlotInfo ReadSlot(SaveSlot slot)
    {
        string path = GetPath(slot);

        if (!File.Exists(path))
        {
            return new SlotInfo(slot, null, null);
        }

        try
        {
            string json = File.ReadAllText(path);
            SaveData? data = JsonSerializer.Deserialize<SaveData>(json, SaveFormat.Options);
            string? error = SaveValidator.Validate(data, slot);

            return error is null
                ? new SlotInfo(slot, data!, null)
                : new SlotInfo(slot, null, error);
        }
        catch (JsonException)
        {
            return new SlotInfo(slot, null, "Сохранение повреждено.");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return new SlotInfo(slot, null, $"Не удалось прочитать сохранение: {ex.Message}");
        }
    }

    public void Write(SaveSlot slot, SaveData data)
    {
        ArgumentNullException.ThrowIfNull(data);

        Directory.CreateDirectory(_savesDirectory);
        string path = GetPath(slot);
        string tempPath = path + ".tmp";

        try
        {
            byte[] bytes = JsonSerializer.SerializeToUtf8Bytes(data, SaveFormat.Options);
            File.WriteAllBytes(tempPath, bytes);
            File.Move(tempPath, path, overwrite: true);
        }
        catch
        {
            try
            {
                if (File.Exists(tempPath))
                {
                    File.Delete(tempPath);
                }
            }
            catch
            {
                // Временный файл не удалось убрать — исходная ошибка важнее.
            }

            throw;
        }
    }

    public bool Delete(SaveSlot slot)
    {
        string path = GetPath(slot);

        if (!File.Exists(path))
        {
            return false;
        }

        File.Delete(path);
        return true;
    }
}
