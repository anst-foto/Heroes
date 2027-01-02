using Heroes.Core.Models;

namespace Heroes.Core.Saving;

public sealed record RecordUpdateResult(BestRecord? Best, bool IsNewRecord, string? Error);

/// <summary>Обновление и чтение лучшего рекорда забега.</summary>
public sealed class RecordService
{
    private readonly RecordRepository _repository;

    public RecordService(RecordRepository repository)
    {
        ArgumentNullException.ThrowIfNull(repository);
        _repository = repository;
    }

    public RecordReadResult ReadBest()
    {
        return _repository.Read();
    }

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
