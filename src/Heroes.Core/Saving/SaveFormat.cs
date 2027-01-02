using System.Text.Json;
using System.Text.Json.Serialization;

namespace Heroes.Core.Saving;

/// <summary>Общие константы и настройки JSON для файлов сохранений и рекордов.</summary>
internal static class SaveFormat
{
    public const int SchemaVersion = 1;

    public const string GameVersion = "0.1.0";

    public static readonly JsonSerializerOptions Options = CreateOptions();

    private static JsonSerializerOptions CreateOptions()
    {
        JsonSerializerOptions options = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            PropertyNameCaseInsensitive = true,
            WriteIndented = true,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };
        options.Converters.Add(new JsonStringEnumConverter());
        return options;
    }
}
