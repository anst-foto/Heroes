using Heroes.Cli.App;
using Heroes.Core.Balance;
using Heroes.Core.Saving;

namespace Heroes.Cli.Tests;

internal static class TestGame
{
    public static readonly DateTimeOffset FixedNow = new(2027, 1, 2, 12, 0, 0, TimeSpan.Zero);

    private static readonly object Gate = new();
    private static readonly List<string> Directories = [];

    static TestGame()
    {
        AppDomain.CurrentDomain.ProcessExit += (_, _) => Cleanup();
    }

    public static string CreateTempDirectory()
    {
        string path = Path.Combine(Path.GetTempPath(), "heroes-tests-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(path);
        lock (Gate)
        {
            Directories.Add(path);
        }

        return path;
    }

    public static SaveRepository CreateSaveRepository(string root)
    {
        return new SaveRepository(SavePaths.GetSavesDirectory(root));
    }

    public static RecordRepository CreateRecordRepository(string root)
    {
        return new RecordRepository(SavePaths.GetRecordsPath(root));
    }

    public static RecordService CreateRecordService(string root)
    {
        return new RecordService(CreateRecordRepository(root));
    }

    public static GameController CreateController(
        BalanceConfig? balance = null,
        Func<int>? nextSeed = null,
        string? dataDirectory = null,
        Func<DateTimeOffset>? utcNow = null)
    {
        string root = dataDirectory ?? CreateTempDirectory();
        return new GameController(
            balance ?? TestBalance.Create(),
            CreateSaveRepository(root),
            CreateRecordService(root),
            nextSeed ?? (() => 42),
            utcNow ?? (() => FixedNow));
    }

    private static void Cleanup()
    {
        lock (Gate)
        {
            foreach (string dir in Directories)
            {
                try
                {
                    if (Directory.Exists(dir))
                    {
                        Directory.Delete(dir, true);
                    }
                }
                catch
                {
                    // Временный каталог мог остаться занят — уборка не должна ронять процесс.
                }
            }
        }
    }
}
