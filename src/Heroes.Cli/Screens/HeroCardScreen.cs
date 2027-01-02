using Heroes.Cli.Tui;
using Heroes.Core.Models;

namespace Heroes.Cli.Screens;

/// <summary>Карточка героя после выбора класса: статы, навык, стартовые зелья и кнопка «Назад».</summary>
public static class HeroCardScreen
{
    public static Canvas Render(int width, int height, HeroClassDefinition heroClass, int startingPotions)
    {
        Canvas canvas = new(width, height);
        ScreenLayout.WriteCentered(canvas, 1, "КАРТОЧКА ГЕРОЯ", AnsiStyle.Accent);

        int boxWidth = Math.Min(Math.Max(4, width - 8), 76);
        int boxX = Math.Max(0, (width - boxWidth) / 2);
        int innerWidth = Math.Max(1, boxWidth - 4);
        StatBlock stats = heroClass.BaseStats;
        StatGrowth growth = heroClass.Growth;
        SkillDefinition skill = heroClass.Skill;

        List<string> lines = [];
        AddWrapped(lines, $"Класс: {heroClass.Name} · {heroClass.Role}", innerWidth);
        AddWrapped(lines, $"Описание: {heroClass.Description}", innerWidth);
        AddWrapped(lines, $"Характеристики: HP {stats.HpMax}, MP {stats.MpMax}, Атака {stats.Attack}, Защита {stats.Defense}, Скорость {stats.Speed}", innerWidth);
        AddWrapped(lines, $"Рост за уровень: HP +{growth.HpPerLevel}, MP +{growth.MpPerLevel}, Атака +{growth.AttackPerLevel}, Защита +{growth.DefensePerLevel}, Скорость +{growth.SpeedPerLevel}", innerWidth);
        AddWrapped(lines, $"Навык: «{skill.Name}» · стоимость {skill.ManaCost} MP", innerWidth);
        AddWrapped(lines, ClassSelectScreen.DescribeSkill(skill), innerWidth);
        AddWrapped(lines, $"Зелья маны на старте: {startingPotions}", innerWidth);

        int boxHeight = Math.Min(lines.Count + 2, Math.Max(2, height - 6));
        canvas.DrawBox(boxX, 3, boxWidth, boxHeight, heroClass.Name, AnsiStyle.Normal);

        for (int i = 0; i < lines.Count && i < boxHeight - 2; i++)
        {
            canvas.Write(boxX + 2, 4 + i, lines[i], AnsiStyle.Normal);
        }

        int buttonY = 3 + boxHeight + 1;

        if (buttonY < height - 1)
        {
            ScreenLayout.WriteCentered(canvas, buttonY, "▸ [ Назад ]", AnsiStyle.Selected);
        }

        ScreenLayout.WriteHint(canvas, "Enter / Esc — назад в главное меню");

        return canvas;
    }

    private static void AddWrapped(List<string> lines, string text, int maxWidth)
    {
        lines.AddRange(ScreenLayout.WrapText(text, maxWidth));
    }
}
