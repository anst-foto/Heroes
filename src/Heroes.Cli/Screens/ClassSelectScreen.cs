using Heroes.Cli.Tui;
using Heroes.Core.Models;

namespace Heroes.Cli.Screens;

/// <summary>Экран выбора класса: три карточки (Воин, Маг, Жрец).</summary>
public static class ClassSelectScreen
{
    public static Canvas Render(int width, int height, int selectedIndex, IReadOnlyList<HeroClassDefinition> classes)
    {
        Canvas canvas = new(width, height);
        ScreenLayout.WriteCentered(canvas, 1, "ВЫБОР КЛАССА", AnsiStyle.Accent);

        int cardWidth = Math.Min(Math.Max(4, width - 8), 76);
        int cardX = Math.Max(0, (width - cardWidth) / 2);
        int cardY = 3;

        for (int i = 0; i < classes.Count; i++)
        {
            HeroClassDefinition heroClass = classes[i];
            bool selected = i == selectedIndex;
            AnsiStyle cardStyle = selected ? AnsiStyle.Selected : AnsiStyle.Normal;
            List<string> lines = BuildCardLines(heroClass, Math.Max(1, cardWidth - 4));
            int cardHeight = lines.Count + 2;

            if (cardY + cardHeight > height - 2)
            {
                break;
            }

            string title = $"{i + 1}. {heroClass.Name} · {heroClass.Role}";

            if (selected)
            {
                title = "▸ " + title;
            }

            canvas.DrawBox(cardX, cardY, cardWidth, cardHeight, title, cardStyle);
            canvas.FillRect(cardX + 1, cardY + 1, cardWidth - 2, cardHeight - 2, ' ', cardStyle);

            for (int lineIndex = 0; lineIndex < lines.Count; lineIndex++)
            {
                canvas.Write(cardX + 2, cardY + 1 + lineIndex, lines[lineIndex], cardStyle);
            }

            cardY += cardHeight + 1;
        }

        ScreenLayout.WriteHint(canvas, "↑/↓ — выбор   Enter — выбрать   1–3 — выбрать   Esc — назад");

        return canvas;
    }

    public static string DescribeSkill(SkillDefinition skill)
    {
        if (skill.Kind == SkillKind.Heal)
        {
            return $"Эффект: лечение, доля от макс. HP {skill.HealFraction * 100:0.#}%";
        }

        return $"Эффект: урон, множитель {skill.PowerMultiplier:0.##}, игнор. Защиты {skill.DefenseIgnoreFraction * 100:0.#}%";
    }

    private static List<string> BuildCardLines(HeroClassDefinition heroClass, int innerWidth)
    {
        List<string> lines = [];

        lines.AddRange(ScreenLayout.WrapText(heroClass.Description, innerWidth));
        lines.Add($"Навык: «{heroClass.Skill.Name}» · стоимость {heroClass.Skill.ManaCost} MP");
        lines.Add(DescribeSkill(heroClass.Skill));

        return lines;
    }
}
