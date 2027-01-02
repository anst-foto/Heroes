using Heroes.Cli.Tui;
using Heroes.Core.Models;
using Heroes.Core.Saving;

namespace Heroes.Cli.Screens;

/// <summary>Экран рекордов: лучшая пройденная волна, класс и дата.</summary>
public static class RecordsScreen
{
    public static Canvas Render(int width, int height, BestRecord? best)
    {
        Canvas canvas = new(width, height);
        ScreenLayout.WriteCentered(canvas, 1, "РЕКОРДЫ", AnsiStyle.Accent);

        List<string> lines = [];

        if (best is null)
        {
            lines.Add("Рекордов пока нет.");
        }
        else
        {
            lines.Add($"Лучшая пройденная волна: {best.DefeatedWaves}");
            lines.Add($"Класс: {HeroClassCatalog.GetName(best.ClassId)}");
            lines.Add($"Дата: {best.AchievedAtUtc.ToLocalTime():dd.MM.yyyy HH:mm}");
        }

        int boxWidth = Math.Min(Math.Max(4, width - 8), 60);
        int boxX = Math.Max(0, (width - boxWidth) / 2);
        int innerWidth = Math.Max(1, boxWidth - 4);
        int boxHeight = lines.Count + 2;
        int boxY = Math.Max(3, (height - boxHeight) / 2);

        ScreenLayout.DrawTitledBox(canvas, boxX, boxY, boxWidth, boxHeight, null, AnsiStyle.Normal, AnsiStyle.Normal);

        for (int i = 0; i < lines.Count; i++)
        {
            canvas.Write(boxX + 2, boxY + 1 + i, ScreenLayout.Fit(lines[i], innerWidth), AnsiStyle.Normal);
        }

        ScreenLayout.WriteHint(canvas, "Enter / Esc — назад в меню");

        return canvas;
    }
}
