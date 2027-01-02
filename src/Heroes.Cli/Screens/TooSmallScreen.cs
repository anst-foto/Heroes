using Heroes.Cli.App;
using Heroes.Cli.Tui;

namespace Heroes.Cli.Screens;

/// <summary>Заглушка для окна терминала меньше 80×24.</summary>
public static class TooSmallScreen
{
    public static Canvas Render(int width, int height)
    {
        Canvas canvas = new(width, height);
        string[] lines =
        [
            "Терминал слишком мал",
            $"Нужно не меньше {GameLoop.MinimumWidth}×{GameLoop.MinimumHeight}, сейчас {width}×{height}",
            "Увеличьте окно терминала",
            "Ctrl+C — выход"
        ];

        int startY = Math.Max(0, (height - lines.Length) / 2);

        for (int i = 0; i < lines.Length; i++)
        {
            ScreenLayout.WriteCentered(canvas, startY + i, lines[i], i == 0 ? AnsiStyle.Accent : AnsiStyle.Normal);
        }

        return canvas;
    }
}
