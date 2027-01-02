using System.Text;
using System.Text.Json;

using Heroes.Cli.App;
using Heroes.Cli.Tui;
using Heroes.Core.Balance;

Console.OutputEncoding = Encoding.UTF8;

string balancePath = Path.Combine(AppContext.BaseDirectory, BalanceConfig.FileName);

try
{
    BalanceConfig balance = BalanceConfig.Load(balancePath);
    return CliApplication.Run(balance, new AnsiTerminal());
}
catch (JsonException ex)
{
    Console.Error.WriteLine($"Не удалось прочитать {BalanceConfig.FileName}: {ex.Message}");
    return 1;
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Ошибка: {ex.Message}");
    return 1;
}
