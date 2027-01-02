using Heroes.Cli.Tui;

namespace Heroes.Cli.Screens;

/// <summary>Главное меню: заголовок «ГЕРОИ», пять пунктов и подсказка управления.</summary>
public static class MainMenuScreen
{
    public static IReadOnlyList<string> Items { get; } =
    [
        "Новая игра",
        "Продолжить",
        "Загрузить",
        "Рекорды",
        "Выход"
    ];

    public static Canvas Render(int width, int height, int selectedIndex, bool continueAvailable = true)
    {
        Canvas canvas = new(width, height);
        int titleY = Math.Max(1, height / 2 - 5);
        ScreenLayout.WriteCentered(canvas, titleY, "ГЕРОИ", AnsiStyle.Accent);
        ScreenLayout.WriteCentered(canvas, titleY + 1, "─────────", AnsiStyle.Muted);

        int menuWidth = 30;
        int menuX = Math.Max(0, (width - menuWidth) / 2);
        int menuY = titleY + 3;

        for (int i = 0; i < Items.Count; i++)
        {
            bool enabled = i != 1 || continueAvailable;
            bool selected = i == selectedIndex && enabled;
            string prefix = selected ? "▸ " : "  ";
            string suffix = enabled ? string.Empty : " — нет сохранения";
            string text = $"{prefix}{i + 1}. {Items[i]}{suffix}";
            AnsiStyle style = selected ? AnsiStyle.Selected : enabled ? AnsiStyle.Normal : AnsiStyle.Muted;
            canvas.Write(menuX, menuY + i, text, style);
        }

        ScreenLayout.WriteHint(
            canvas,
            "↑/↓ — выбор   Enter — подтвердить   1–5 — быстрый выбор   Ctrl+C — выход");

        return canvas;
    }
}
