using Heroes.Cli.Tui;

namespace Heroes.Cli.Screens;

/// <summary>Экран-заглушка с сообщением и возвратом в меню (Этап 7: сохранения и рекорды).</summary>
public static class MessageScreen
{
    public static Canvas Render(int width, int height, string title, string message, string? hint = null)
    {
        Canvas canvas = new(width, height);
        ScreenLayout.WriteCentered(canvas, 1, title, AnsiStyle.Accent);

        int boxWidth = Math.Min(Math.Max(4, width - 8), 64);
        int boxX = Math.Max(0, (width - boxWidth) / 2);
        List<string> lines = [.. ScreenLayout.WrapText(message, Math.Max(1, boxWidth - 4))];
        int boxHeight = lines.Count + 2;
        int boxY = Math.Max(3, (height - boxHeight) / 2);

        canvas.DrawBox(boxX, boxY, boxWidth, boxHeight, null, AnsiStyle.Normal);

        for (int i = 0; i < lines.Count; i++)
        {
            canvas.Write(boxX + 2, boxY + 1 + i, lines[i], AnsiStyle.Normal);
        }

        ScreenLayout.WriteHint(canvas, hint ?? "Enter / Esc — назад в меню");

        return canvas;
    }
}
