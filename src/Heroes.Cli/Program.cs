using System.Text;
using System.Text.Json;

using Heroes.Core.Balance;
using Heroes.Core.Models;

Console.OutputEncoding = Encoding.UTF8;

string balancePath = Path.Combine(AppContext.BaseDirectory, BalanceConfig.FileName);

try
{
    BalanceConfig balance = BalanceConfig.Load(balancePath);
    IReadOnlyList<HeroClassDefinition> classes = HeroClassCatalog.All(balance);

    Console.WriteLine("Герои — каркас решения (этап 1).");
    Console.WriteLine("Классы героя: " + string.Join(", ", classes.Select(c => c.Name)));
    Console.WriteLine("Файл баланса: " + balancePath);
    return 0;
}
catch (JsonException ex)
{
    Console.Error.WriteLine($"Не удалось прочитать {BalanceConfig.FileName}: {ex.Message}");
    return 1;
}
