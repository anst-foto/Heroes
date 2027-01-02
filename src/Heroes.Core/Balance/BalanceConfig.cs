using System.Text.Json;

namespace Heroes.Core.Balance;

/// <summary>
/// Числовые параметры баланса MVP. Загружаются из файла <c>balance.json</c> рядом с приложением;
/// если файла нет, используются значения по умолчанию, совпадающие с поставляемым <c>balance.json</c>.
/// </summary>
public sealed class BalanceConfig
{
    /// <summary>Имя файла параметров баланса рядом с приложением.</summary>
    public const string FileName = "balance.json";

    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true
    };

    /// <summary>Параметры классов героя.</summary>
    public ClassesBalance Classes { get; init; } = new();

    /// <summary>Параметры формул боя.</summary>
    public CombatBalance Combat { get; init; } = new();

    /// <summary>Параметры зелий маны.</summary>
    public PotionsBalance Potions { get; init; } = new();

    /// <summary>Параметры опыта и порогов уровней.</summary>
    public ExperienceBalance Experience { get; init; } = new();

    /// <summary>Параметры врагов и выбора типов на волне.</summary>
    public EnemiesBalance Enemies { get; init; } = new();

    /// <summary>Параметры интерфейса.</summary>
    public UiBalance Ui { get; init; } = new();

    /// <summary>
    /// Загружает конфигурацию из JSON-файла. Если файла нет, возвращает значения по умолчанию;
    /// ошибки формата JSON пробрасываются как <see cref="JsonException"/>.
    /// </summary>
    /// <param name="path">Путь к файлу <c>balance.json</c>.</param>
    /// <returns>Загруженная конфигурация или значения по умолчанию, если файла нет.</returns>
    /// <exception cref="JsonException">Файл содержит некорректный JSON.</exception>
    public static BalanceConfig Load(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        return !File.Exists(path) ? new BalanceConfig() : Parse(File.ReadAllText(path));
    }

    /// <summary>Разбирает JSON конфигурации; пустой результат считается ошибкой формата.</summary>
    /// <param name="json">JSON-текст параметров баланса.</param>
    /// <returns>Разобранная конфигурация.</returns>
    /// <exception cref="JsonException">JSON пуст или имеет неверный формат.</exception>
    public static BalanceConfig Parse(string json)
    {
        ArgumentNullException.ThrowIfNull(json);

        return JsonSerializer.Deserialize<BalanceConfig>(json, SerializerOptions)
               ?? throw new JsonException("Файл параметров баланса пуст или имеет неверный формат.");
    }
}
