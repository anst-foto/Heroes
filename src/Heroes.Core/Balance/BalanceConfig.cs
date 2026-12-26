using System.Text.Json;

namespace Heroes.Core.Balance;

/// <summary>
/// Числовые параметры баланса MVP. Загружаются из файла <c>balance.json</c> рядом с приложением;
/// если файла нет, используются значения по умолчанию (на этапе каркаса это черновые нули).
/// </summary>
public sealed class BalanceConfig
{
    public const string FileName = "balance.json";

    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
    };

    public ClassesBalance Classes { get; init; } = new();

    /// <summary>
    /// Загружает конфигурацию из JSON-файла. Если файла нет, возвращает значения по умолчанию;
    /// ошибки формата JSON пробрасываются как <see cref="JsonException"/>.
    /// </summary>
    public static BalanceConfig Load(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        if (!File.Exists(path))
        {
            return new BalanceConfig();
        }

        return Parse(File.ReadAllText(path));
    }

    /// <summary>Разбирает JSON конфигурации; пустой результат считается ошибкой формата.</summary>
    public static BalanceConfig Parse(string json)
    {
        ArgumentNullException.ThrowIfNull(json);

        return JsonSerializer.Deserialize<BalanceConfig>(json, SerializerOptions)
            ?? throw new JsonException("Файл параметров баланса пуст или имеет неверный формат.");
    }
}
