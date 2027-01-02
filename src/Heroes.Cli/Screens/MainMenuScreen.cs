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

    public static Canvas Render(int width, int height, int selectedIndex)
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
            bool selected = i == selectedIndex;
            string prefix = selected ? "▸ " : "  ";
            string text = $"{prefix}{i + 1}. {Items[i]}";
            canvas.Write(menuX, menuY + i, text, selected ? AnsiStyle.Selected : AnsiStyle.Normal);
        }

        ScreenLayout.WriteHint(
            canvas,
            "↑/↓ — выбор   Enter — подтвердить   1–5 — быстрый выбор   Ctrl+C — выход");

        return canvas;
    }
}
