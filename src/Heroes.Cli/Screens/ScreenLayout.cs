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

    public static string Fit(string text, int maxWidth)
    {
        if (maxWidth <= 0 || string.IsNullOrEmpty(text))
        {
            return string.Empty;
        }

        if (text.Length <= maxWidth)
        {
            return text;
        }

        return maxWidth == 1 ? "…" : text[..(maxWidth - 1)] + "…";
    }

    public static void DrawTitledBox(
        Canvas canvas,
        int x,
        int y,
        int width,
        int height,
        string? title,
        AnsiStyle borderStyle,
        AnsiStyle titleStyle)
    {
        canvas.DrawBox(x, y, width, height, null, borderStyle);

        if (string.IsNullOrEmpty(title) || width < 6)
        {
            return;
        }

        string label = "─ " + title + " ";
        int maxLength = width - 2;

        if (label.Length > maxLength)
        {
            label = label[..maxLength];
        }

        canvas.Write(x + 1, y, label, titleStyle);
    }

    public static void WriteCenteredMenu(Canvas canvas, int y, IReadOnlyList<string> items, int selectedIndex)
    {
        int blockWidth = 0;

        for (int i = 0; i < items.Count; i++)
        {
            blockWidth = Math.Max(blockWidth, 2 + (i + 1).ToString().Length + 2 + items[i].Length);
        }

        int x = Math.Max(0, (canvas.Width - blockWidth) / 2);

        for (int i = 0; i < items.Count; i++)
        {
            bool selected = i == selectedIndex;
            string prefix = selected ? "▸ " : "  ";
            string text = $"{prefix}{i + 1}. {items[i]}";
            canvas.Write(x, y + i, text, selected ? AnsiStyle.Selected : AnsiStyle.Normal);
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
