namespace Heroes.Core.Saving;

/// <summary>Пути к каталогу данных пользователя, сохранениям и файлу рекордов.</summary>
public static class SavePaths
{
    public static string DefaultDataDirectory =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Heroes");

    public static string GetSavesDirectory(string dataDirectory)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(dataDirectory);
        return Path.Combine(dataDirectory, "saves");
    }

    public static string GetRecordsPath(string dataDirectory)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(dataDirectory);
        return Path.Combine(dataDirectory, "records.json");
    }
}
