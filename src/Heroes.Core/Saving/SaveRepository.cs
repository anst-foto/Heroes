using System.Text.Json;

namespace Heroes.Core.Saving;

/// <summary>Результат чтения слота: данные, отсутствие файла (оба поля null) или ошибка.</summary>
/// <param name="Slot">Слот сохранения.</param>
/// <param name="Data">Данные сохранения; <c>null</c>, если слот пуст или повреждён.</param>
/// <param name="Error">Описание ошибки; <c>null</c>, если слот пуст или прочитан успешно.</param>
public sealed record SlotInfo(SaveSlot Slot, SaveData? Data, string? Error)
{
    /// <summary>Слот пуст: файла нет и ошибки чтения нет.</summary>
    public bool IsEmpty => Data is null && Error is null;

    /// <summary>Слот повреждён: при чтении возникла ошибка.</summary>
    public bool IsCorrupted => Error is not null;

    /// <summary>Слот содержит корректные данные.</summary>
    public bool HasData => Data is not null;
}

/// <summary>Файловый репозиторий слотов сохранения с атомарной записью.</summary>
public sealed class SaveRepository
{
    private readonly string _savesDirectory;

    /// <summary>Создаёт репозиторий слотов в указанном каталоге сохранений.</summary>
    /// <param name="savesDirectory">Каталог файлов сохранений.</param>
    public SaveRepository(string savesDirectory)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(savesDirectory);
        _savesDirectory = savesDirectory;
    }

    /// <summary>Каталог файлов сохранений.</summary>
    public string SavesDirectory => _savesDirectory;

    /// <summary>Возвращает имя файла для слота сохранения.</summary>
    /// <param name="slot">Слот сохранения.</param>
    /// <returns>Имя JSON-файла слота.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Слот неизвестен.</exception>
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

    /// <summary>Возвращает полный путь к файлу слота.</summary>
    /// <param name="slot">Слот сохранения.</param>
    /// <returns>Путь к файлу слота в каталоге сохранений.</returns>
    public string GetPath(SaveSlot slot)
    {
        return Path.Combine(_savesDirectory, GetFileName(slot));
    }

    /// <summary>Проверяет, существует ли файл слота.</summary>
    /// <param name="slot">Слот сохранения.</param>
    /// <returns><c>true</c>, если файл слота существует.</returns>
    public bool Exists(SaveSlot slot)
    {
        return File.Exists(GetPath(slot));
    }

    /// <summary>Читает и проверяет слот сохранения.</summary>
    /// <param name="slot">Слот сохранения.</param>
    /// <returns>Данные слота, признак отсутствия файла или описание ошибки.</returns>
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

    /// <summary>Атомарно записывает данные в слот через временный файл.</summary>
    /// <param name="slot">Слот сохранения.</param>
    /// <param name="data">Данные сохранения для записи.</param>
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

    /// <summary>Удаляет файл слота, если он существует.</summary>
    /// <param name="slot">Слот сохранения.</param>
    /// <returns><c>true</c>, если файл был удалён; иначе <c>false</c>.</returns>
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
