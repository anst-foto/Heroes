using System.Text.Json;

namespace Heroes.Core.Saving;

/// <summary>Результат чтения рекорда: лучший результат или описание ошибки.</summary>
/// <param name="Best">Лучший рекорд; <c>null</c>, если рекордов нет или чтение не удалось.</param>
/// <param name="Error">Текст ошибки чтения; <c>null</c> при успехе.</param>
public sealed record RecordReadResult(BestRecord? Best, string? Error);

/// <summary>Файловый репозиторий рекордов (records.json) с атомарной записью.</summary>
public sealed class RecordRepository
{
    private readonly string _recordsPath;

    /// <summary>Создаёт репозиторий для файла рекордов по указанному пути.</summary>
    /// <param name="recordsPath">Путь к файлу рекордов.</param>
    public RecordRepository(string recordsPath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(recordsPath);
        _recordsPath = recordsPath;
    }

    /// <summary>Путь к файлу рекордов.</summary>
    public string RecordsPath => _recordsPath;

    /// <summary>Читает рекорд из файла; отсутствие файла не считается ошибкой.</summary>
    /// <returns>Прочитанный рекорд или описание ошибки.</returns>
    public RecordReadResult Read()
    {
        if (!File.Exists(_recordsPath))
        {
            return new RecordReadResult(null, null);
        }

        try
        {
            string json = File.ReadAllText(_recordsPath);
            RecordsData? data = JsonSerializer.Deserialize<RecordsData>(json, SaveFormat.Options);
            string? error = SaveValidator.ValidateRecords(data);

            return error is null
                ? new RecordReadResult(data!.Best, null)
                : new RecordReadResult(null, error);
        }
        catch (JsonException)
        {
            return new RecordReadResult(null, "Файл рекордов повреждён.");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return new RecordReadResult(null, $"Не удалось прочитать рекорды: {ex.Message}");
        }
    }

    /// <summary>Атомарно записывает файл рекордов через временный файл.</summary>
    /// <param name="data">Данные рекордов для записи.</param>
    public void Write(RecordsData data)
    {
        ArgumentNullException.ThrowIfNull(data);

        string? directory = Path.GetDirectoryName(_recordsPath);

        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        string tempPath = _recordsPath + ".tmp";

        try
        {
            byte[] bytes = JsonSerializer.SerializeToUtf8Bytes(data, SaveFormat.Options);
            File.WriteAllBytes(tempPath, bytes);
            File.Move(tempPath, _recordsPath, overwrite: true);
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
}
