using Heroes.Cli.Tui;
using Heroes.Core.Models;

namespace Heroes.Cli.Screens;

/// <summary>Экран поражения: итог забега и пункты повторного боя, загрузки, новой игры и выхода.</summary>
public static class DefeatScreen
{
    private static readonly AnsiStyle DefeatStyle = new(AnsiColor.Red, Bold: true);

    public static IReadOnlyList<string> Items { get; } =
    [
        "Повторить бой",
        "Загрузить слот",
        "Новая игра",
        "Выход"
    ];

    public static Canvas Render(int width, int height, Hero hero, int defeatedWaves, int selectedIndex)
    {
        ArgumentNullException.ThrowIfNull(hero);

        Canvas canvas = new(width, height);
        ScreenLayout.WriteCentered(canvas, 1, "ПОРАЖЕНИЕ", DefeatStyle);

        int boxWidth = Math.Min(Math.Max(4, width - 8), 50);
        int boxX = Math.Max(0, (width - boxWidth) / 2);
        int innerWidth = Math.Max(1, boxWidth - 4);
        int boxHeight = 5;
        int boxY = 4;

        ScreenLayout.DrawTitledBox(canvas, boxX, boxY, boxWidth, boxHeight, null, AnsiStyle.Normal, AnsiStyle.Normal);

        string[] lines =
        [
            $"Класс: {hero.Name}",
            $"Уровень: {hero.Level}",
            $"Пройдено волн: {defeatedWaves}"
        ];

        for (int i = 0; i < lines.Length; i++)
        {
            canvas.Write(boxX + 2, boxY + 1 + i, ScreenLayout.Fit(lines[i], innerWidth), AnsiStyle.Normal);
        }

        int menuY = boxY + boxHeight + 2;
        ScreenLayout.WriteCenteredMenu(canvas, menuY, Items, selectedIndex);
        ScreenLayout.WriteHint(canvas, "↑/↓ — выбор   Enter — подтвердить   1–4 — быстрый выбор");

        return canvas;
    }
}
