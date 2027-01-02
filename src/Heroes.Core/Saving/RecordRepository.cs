using System.Text.Json;

namespace Heroes.Core.Saving;

public sealed record RecordReadResult(BestRecord? Best, string? Error);

/// <summary>Файловый репозиторий рекордов (records.json) с атомарной записью.</summary>
public sealed class RecordRepository
{
    private readonly string _recordsPath;

    public RecordRepository(string recordsPath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(recordsPath);
        _recordsPath = recordsPath;
    }

    public string RecordsPath => _recordsPath;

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
