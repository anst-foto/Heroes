namespace Heroes.Core.Saving;

/// <summary>Пути к каталогу данных пользователя, сохранениям и файлу рекордов.</summary>
public static class SavePaths
{
    /// <summary>Каталог данных пользователя по умолчанию (LocalApplicationData/Heroes).</summary>
    public static string DefaultDataDirectory =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Heroes");

    /// <summary>Возвращает каталог файлов сохранений внутри каталога данных.</summary>
    /// <param name="dataDirectory">Базовый каталог данных пользователя.</param>
    /// <returns>Путь к каталогу <c>saves</c>.</returns>
    public static string GetSavesDirectory(string dataDirectory)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(dataDirectory);
        return Path.Combine(dataDirectory, "saves");
    }

    /// <summary>Возвращает путь к файлу рекордов внутри каталога данных.</summary>
    /// <param name="dataDirectory">Базовый каталог данных пользователя.</param>
    /// <returns>Путь к файлу <c>records.json</c>.</returns>
    public static string GetRecordsPath(string dataDirectory)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(dataDirectory);
        return Path.Combine(dataDirectory, "records.json");
    }
}
