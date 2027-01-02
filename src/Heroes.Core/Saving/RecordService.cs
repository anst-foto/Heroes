using Heroes.Core.Models;

namespace Heroes.Core.Saving;

/// <summary>Результат попытки обновить лучший рекорд забега.</summary>
/// <param name="Best">Текущий или новый лучший рекорд.</param>
/// <param name="IsNewRecord">Признак того, что рекорд был побит и сохранён.</param>
/// <param name="Error">Текст ошибки записи; <c>null</c> при успехе или отсутствии обновления.</param>
public sealed record RecordUpdateResult(BestRecord? Best, bool IsNewRecord, string? Error);

/// <summary>Обновление и чтение лучшего рекорда забега.</summary>
public sealed class RecordService
{
    private readonly RecordRepository _repository;

    /// <summary>Создаёт сервис рекордов с указанным репозиторием.</summary>
    /// <param name="repository">Репозиторий файла рекордов.</param>
    public RecordService(RecordRepository repository)
    {
        ArgumentNullException.ThrowIfNull(repository);
        _repository = repository;
    }

    /// <summary>Читает текущий лучший рекорд.</summary>
    /// <returns>Лучший рекорд или описание ошибки чтения.</returns>
    public RecordReadResult ReadBest()
    {
        return _repository.Read();
    }

    /// <summary>Обновляет рекорд, если результат побивает текущий лучший.</summary>
    /// <param name="defeatedWaves">Число побеждённых волн в забеге.</param>
    /// <param name="classId">Класс героя, которым достигнут результат.</param>
    /// <param name="achievedAtUtc">Время достижения результата в UTC.</param>
    /// <returns>Результат попытки обновления рекорда.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="defeatedWaves"/> отрицателен.</exception>
    public RecordUpdateResult UpdateIfBest(int defeatedWaves, HeroClassId classId, DateTimeOffset achievedAtUtc)
    {
        if (defeatedWaves < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(defeatedWaves),
                defeatedWaves,
                "Число пройденных волн не может быть отрицательным.");
        }

        RecordReadResult current = _repository.Read();
        BestRecord? best = current.Best;
        bool isNewRecord = best is null || defeatedWaves > best.DefeatedWaves;

        if (!isNewRecord)
        {
            return new RecordUpdateResult(best, false, current.Error);
        }

        BestRecord newBest = new()
        {
            DefeatedWaves = defeatedWaves,
            ClassId = classId,
            AchievedAtUtc = achievedAtUtc
        };

        try
        {
            _repository.Write(new RecordsData
            {
                SchemaVersion = SaveFormat.SchemaVersion,
                Best = newBest
            });

            return new RecordUpdateResult(newBest, true, null);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return new RecordUpdateResult(best, false, $"Не удалось записать рекорд: {ex.Message}");
        }
    }
}
