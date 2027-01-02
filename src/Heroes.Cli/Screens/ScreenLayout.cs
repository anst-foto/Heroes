using Heroes.Cli.Tui;

namespace Heroes.Cli.Screens;

/// <summary>Общие приёмы вёрстки экранов: центрирование, перенос строк и подсказка внизу.</summary>
public static class ScreenLayout
{
    public static void WriteCentered(Canvas canvas, int y, string text, AnsiStyle style)
    {
        int x = Math.Max(0, (canvas.Width - text.Length) / 2);
        canvas.Write(x, y, text, style);
    }

    public static void WriteHint(Canvas canvas, string hint)
    {
        int y = canvas.Height - 1;

        if (y >= 0)
        {
            WriteCentered(canvas, y, hint, AnsiStyle.Muted);
        }
    }

    public static IReadOnlyList<string> WrapText(string text, int maxWidth)
    {
        if (string.IsNullOrEmpty(text))
        {
            return [string.Empty];
        }

        int width = Math.Max(1, maxWidth);
        List<string> lines = [];
        string current = string.Empty;

        foreach (string word in text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            if (current.Length == 0)
            {
                current = word;
            }
            else if (current.Length + 1 + word.Length <= width)
            {
                current += " " + word;
            }
            else
            {
                lines.Add(current);
                current = word;
            }
        }

        if (current.Length > 0)
        {
            lines.Add(current);
        }

        List<string> result = [];

        foreach (string line in lines)
        {
            string remaining = line;

            while (remaining.Length > width)
            {
                result.Add(remaining[..width]);
                remaining = remaining[width..];
            }

            result.Add(remaining);
        }

        return result.Count > 0 ? result : [string.Empty];
    }
}
