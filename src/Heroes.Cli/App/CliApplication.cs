using Heroes.Cli.Tui;
using Heroes.Core.Balance;
using Heroes.Core.Saving;

namespace Heroes.Cli.App;

/// <summary>Запуск приложения: владеет временем жизни терминала и гарантирует восстановление при выходе.</summary>
public static class CliApplication
{
    public static int Run(BalanceConfig balance, ITerminal terminal, string? dataDirectory = null)
    {
        ArgumentNullException.ThrowIfNull(balance);
        ArgumentNullException.ThrowIfNull(terminal);

        string root = dataDirectory ?? SavePaths.DefaultDataDirectory;
        SaveRepository saveRepository = new(SavePaths.GetSavesDirectory(root));
        RecordService recordService = new(new RecordRepository(SavePaths.GetRecordsPath(root)));

        using (terminal)
        {
            GameController controller = new(balance, saveRepository, recordService);
            GameLoop loop = new(terminal, controller);

            return loop.Run();
        }
    }
}
