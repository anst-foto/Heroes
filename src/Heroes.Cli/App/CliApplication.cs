using Heroes.Cli.Tui;
using Heroes.Core.Balance;

namespace Heroes.Cli.App;

/// <summary>Запуск приложения: владеет временем жизни терминала и гарантирует восстановление при выходе.</summary>
public static class CliApplication
{
    public static int Run(BalanceConfig balance, ITerminal terminal)
    {
        ArgumentNullException.ThrowIfNull(balance);
        ArgumentNullException.ThrowIfNull(terminal);

        using (terminal)
        {
            GameController controller = new(balance);
            GameLoop loop = new(terminal, controller);

            return loop.Run();
        }
    }
}
