using System.Text.Json;

namespace Heroes.Core.Balance;

/// <summary>
/// Числовые параметры баланса MVP. Загружаются из файла <c>balance.json</c> рядом с приложением;
/// если файла нет, используются значения по умолчанию, совпадающие с поставляемым <c>balance.json</c>.
/// </summary>
public sealed class BalanceConfig
{
    public const string FileName = "balance.json";

    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true
    };

    public ClassesBalance Classes { get; init; } = new();

    public CombatBalance Combat { get; init; } = new();

    public PotionsBalance Potions { get; init; } = new();

    public ExperienceBalance Experience { get; init; } = new();

    public EnemiesBalance Enemies { get; init; } = new();

    public UiBalance Ui { get; init; } = new();

    /// <summary>
    /// Загружает конфигурацию из JSON-файла. Если файла нет, возвращает значения по умолчанию;
    /// ошибки формата JSON пробрасываются как <see cref="JsonException"/>.
    /// </summary>
    public static BalanceConfig Load(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        return !File.Exists(path) ? new BalanceConfig() : Parse(File.ReadAllText(path));
    }

    /// <summary>Разбирает JSON конфигурации; пустой результат считается ошибкой формата.</summary>
    public static BalanceConfig Parse(string json)
    {
        ArgumentNullException.ThrowIfNull(json);

        return JsonSerializer.Deserialize<BalanceConfig>(json, SerializerOptions)
               ?? throw new JsonException("Файл параметров баланса пуст или имеет неверный формат.");
    }
}
