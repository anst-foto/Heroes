using System;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

Console.OutputEncoding = Encoding.UTF8;

var messagePath = Args[0];
var lines = File.ReadAllLines(messagePath, Encoding.UTF8);
var header = lines.Length > 0 ? lines[0].TrimEnd('\r', ' ', '\t') : string.Empty;

if (header.Length == 0)
{
    Console.Error.WriteLine("Сообщение коммита не может быть пустым.");
    return 1;
}

// Merge-коммиты версию не меняют, их заголовок формирует Git.
if (header.StartsWith("Merge ", StringComparison.Ordinal) || header.StartsWith("Revert ", StringComparison.Ordinal))
{
    return 0;
}

var allowedTypes = new[] { "feat", "fix", "docs", "style", "refactor", "test", "build", "ci", "chore" };
var match = Regex.Match(header, @"^(?<type>[a-z]+)(?:\((?<scope>[^()\r\n]+)\))?(?<bang>!)?: (?<description>.+)$");

string error = null;

if (!match.Success)
{
    error = "неверный формат заголовка. Ожидается: <тип>[(контекст)][!]: <описание>, например: feat(combat): добавить инициативу";
}
else if (Array.IndexOf(allowedTypes, match.Groups["type"].Value) < 0)
{
    error = $"недопустимый тип «{match.Groups["type"].Value}». Допустимые типы: {string.Join(", ", allowedTypes)}";
}
else if (header.Length > 72)
{
    error = $"заголовок длиннее 72 символов ({header.Length})";
}
else if (match.Groups["description"].Value.EndsWith(".", StringComparison.Ordinal))
{
    error = "описание не должно заканчиваться точкой";
}

if (error != null)
{
    Console.Error.WriteLine($"Некорректное сообщение коммита: {error}.");
    Console.Error.WriteLine("Правило: Conventional Commits 1.0.0 (см. AGENTS.md).");
    return 1;
}

return 0;
