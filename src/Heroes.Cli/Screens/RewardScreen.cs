using Heroes.Cli.Tui;
using Heroes.Core.Models;
using Heroes.Core.Progression;
using Heroes.Core.Saving;

namespace Heroes.Cli.Screens;

/// <summary>Экран награды после победы: опыт, повышение уровня, следующая волна и меню.</summary>
public static class RewardScreen
{
    public static IReadOnlyList<string> Items { get; } =
    [
        "В следующий бой",
        "Сохранить в слот",
        "В главное меню"
    ];

    public static Canvas Render(
        int width,
        int height,
        Hero hero,
        int wave,
        int xpReward,
        int previousLevel,
        LevelUpResult levelUp,
        int nextWave,
        BestRecord? bestRecord,
        bool isNewRecord,
        int selectedIndex)
    {
        ArgumentNullException.ThrowIfNull(hero);
        ArgumentNullException.ThrowIfNull(levelUp);

        Canvas canvas = new(width, height);
        ScreenLayout.WriteCentered(canvas, 1, "ПОБЕДА", AnsiStyle.Accent);
        ScreenLayout.WriteCentered(canvas, 2, $"Волна {wave} пройдена", AnsiStyle.Normal);

        List<string> lines =
        [
            $"Получено опыта: {xpReward} (всего: {hero.Xp}/{hero.XpToNext})"
        ];

        if (levelUp.LevelsGained > 0)
        {
            lines.Add($"Повышение уровня: {previousLevel} → {levelUp.Level}");
            StatGrowth growth = hero.Class.Growth;

            foreach (LevelUpInfo info in levelUp.LevelUps)
            {
                lines.Add(
                    $"Ур. {info.Level}: HP +{growth.HpPerLevel}, MP +{growth.MpPerLevel}, " +
                    $"Атака +{growth.AttackPerLevel}, Защита +{growth.DefensePerLevel}, Скорость +{growth.SpeedPerLevel}");
            }
        }

        lines.Add($"HP и MP восстановлены, зелья маны: {hero.ManaPotions}.");
        string recordLine = bestRecord is null
            ? "Рекорд: недоступен."
            : $"Рекорд: {bestRecord.DefeatedWaves} волн ({HeroClassCatalog.GetName(bestRecord.ClassId)})"
              + (isNewRecord ? " — Новый рекорд!" : string.Empty);
        lines.Add(recordLine);
        lines.Add($"Следующая волна: {nextWave}");

        int boxWidth = Math.Min(Math.Max(4, width - 8), 64);
        int boxX = Math.Max(0, (width - boxWidth) / 2);
        int innerWidth = Math.Max(1, boxWidth - 4);
        List<string> displayLines = [];

        foreach (string line in lines)
        {
            displayLines.AddRange(ScreenLayout.WrapText(line, innerWidth));
        }

        int boxY = 4;
        int maxBoxHeight = Math.Max(3, height - boxY - Items.Count - 3);
        int boxHeight = Math.Min(displayLines.Count + 2, maxBoxHeight);
        ScreenLayout.DrawTitledBox(canvas, boxX, boxY, boxWidth, boxHeight, null, AnsiStyle.Normal, AnsiStyle.Normal);

        for (int i = 0; i < displayLines.Count && i < boxHeight - 2; i++)
        {
            canvas.Write(boxX + 2, boxY + 1 + i, ScreenLayout.Fit(displayLines[i], innerWidth), AnsiStyle.Normal);
        }

        int menuY = Math.Min(boxY + boxHeight + 1, height - 1 - Items.Count);
        ScreenLayout.WriteCenteredMenu(canvas, menuY, Items, selectedIndex);
        ScreenLayout.WriteHint(canvas, "↑/↓ — выбор   Enter — подтвердить   1–3 — быстрый выбор");

        return canvas;
    }
}
