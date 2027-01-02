using Heroes.Cli.Tui;
using Heroes.Core.Models;

namespace Heroes.Cli.Screens;

/// <summary>Экран боя 1×1: панели героя и врага, лог боя, меню действий и строка состояния.</summary>
public static class BattleScreen
{
    public const int PanelsHeight = 6;

    private const int PanelGap = 2;
    private const int MaxBarWidth = 20;

    public static Canvas Render(
        int width,
        int height,
        CombatState combat,
        int wave,
        IReadOnlyList<CombatAction> availableActions,
        int selectedActionIndex,
        int logLines)
    {
        ArgumentNullException.ThrowIfNull(combat);

        Canvas canvas = new(width, height);
        Hero hero = combat.Hero;
        Enemy enemy = combat.Enemy;

        int leftWidth = Math.Max(20, (width - PanelGap) / 2);
        int rightWidth = Math.Max(20, width - PanelGap - leftWidth);
        int rightX = leftWidth + PanelGap;

        DrawHeroPanel(canvas, 0, leftWidth, hero);
        DrawEnemyPanel(canvas, rightX, rightWidth, enemy, wave);

        int statusY = Math.Max(PanelsHeight + 3, height - 8);
        int logY = PanelsHeight + 1;
        int logBottomY = statusY - 2;
        int logHeight = Math.Max(4, logBottomY - logY + 1);

        DrawLogPanel(canvas, logY, logHeight, combat.Log, logLines);
        DrawStatusAndActions(canvas, statusY, combat, availableActions, selectedActionIndex);

        ScreenLayout.WriteHint(
            canvas,
            "↑/↓ — выбор   Enter — действие   1–3 — выбор   Esc — пауза   Ctrl+C — выход");

        return canvas;
    }

    public static string UnavailableReason(Hero hero, CombatAction action)
    {
        ArgumentNullException.ThrowIfNull(hero);

        return action switch
        {
            CombatAction.Skill => "мало MP",
            CombatAction.ManaPotion => hero.ManaPotions <= 0 ? "нет зелий" : "MP полны",
            _ => "недоступно"
        };
    }

    private static void DrawHeroPanel(Canvas canvas, int x, int width, Hero hero)
    {
        ScreenLayout.DrawTitledBox(
            canvas,
            x,
            0,
            width,
            PanelsHeight,
            "Герой",
            AnsiStyle.Normal,
            AnsiStyle.Heading);

        int textX = x + 2;
        int innerWidth = Math.Max(1, width - 4);

        canvas.Write(textX, 1, ScreenLayout.Fit($"{hero.Name}, ур. {hero.Level}", innerWidth), AnsiStyle.Normal);
        WriteBarLine(canvas, textX, 2, innerWidth, "HP", hero.Hp, hero.MaxHp, HpColor(hero.Hp, hero.MaxHp));
        WriteBarLine(canvas, textX, 3, innerWidth, "MP", hero.Mp, hero.MaxMp, AnsiColor.Cyan);
        canvas.Write(
            textX,
            4,
            ScreenLayout.Fit($"Зелья маны: {hero.ManaPotions}", innerWidth),
            AnsiStyle.Normal);
    }

    private static void DrawEnemyPanel(Canvas canvas, int x, int width, Enemy enemy, int wave)
    {
        ScreenLayout.DrawTitledBox(
            canvas,
            x,
            0,
            width,
            PanelsHeight,
            $"Враг: {enemy.Name} · волна {wave}",
            AnsiStyle.Normal,
            AnsiStyle.Heading);

        int textX = x + 2;
        int innerWidth = Math.Max(1, width - 4);

        WriteBarLine(canvas, textX, 1, innerWidth, "HP", enemy.Hp, enemy.MaxHp, HpColor(enemy.Hp, enemy.MaxHp));
        canvas.Write(
            textX,
            2,
            ScreenLayout.Fit($"Скорость {enemy.Stats.Speed}", innerWidth),
            AnsiStyle.Normal);
        canvas.Write(
            textX,
            3,
            ScreenLayout.Fit($"Атака {enemy.Stats.Attack} · Защита {enemy.Stats.Defense}", innerWidth),
            AnsiStyle.Normal);
    }

    private static void DrawLogPanel(
        Canvas canvas,
        int y,
        int height,
        IReadOnlyList<CombatLogEntry> log,
        int logLines)
    {
        ScreenLayout.DrawTitledBox(canvas, 0, y, canvas.Width, height, "Лог боя", AnsiStyle.Normal, AnsiStyle.Heading);

        int innerWidth = Math.Max(1, canvas.Width - 4);
        int maxLines = Math.Max(0, height - 2);
        List<string> lines = BuildLogLines(log, innerWidth, Math.Max(1, logLines), maxLines);

        for (int i = 0; i < lines.Count; i++)
        {
            canvas.Write(2, y + 1 + i, ScreenLayout.Fit(lines[i], innerWidth), AnsiStyle.Normal);
        }
    }

    private static List<string> BuildLogLines(
        IReadOnlyList<CombatLogEntry> log,
        int innerWidth,
        int logLines,
        int maxLines)
    {
        List<string> allLines = [];
        int start = Math.Max(0, log.Count - logLines);

        for (int i = start; i < log.Count; i++)
        {
            string text = "> " + log[i].Description;

            foreach (string line in ScreenLayout.WrapText(text, innerWidth))
            {
                allLines.Add(line);
            }
        }

        if (allLines.Count <= maxLines)
        {
            return allLines;
        }

        return allLines.GetRange(allLines.Count - maxLines, maxLines);
    }

    private static void DrawStatusAndActions(
        Canvas canvas,
        int statusY,
        CombatState combat,
        IReadOnlyList<CombatAction> availableActions,
        int selectedActionIndex)
    {
        Hero hero = combat.Hero;
        string status = combat.CurrentActor == CombatParticipant.Hero
            ? "Ход героя — выберите действие"
            : "Ход врага";
        AnsiStyle statusStyle = combat.CurrentActor == CombatParticipant.Hero ? AnsiStyle.Accent : AnsiStyle.Heading;
        canvas.Write(2, statusY, ScreenLayout.Fit(status, Math.Max(1, canvas.Width - 4)), statusStyle);

        CombatAction[] actions =
        [
            CombatAction.Attack,
            CombatAction.Skill,
            CombatAction.ManaPotion
        ];

        for (int i = 0; i < actions.Length; i++)
        {
            CombatAction action = actions[i];
            bool available = Contains(availableActions, action);
            bool selected = available && i == selectedActionIndex;
            string label = ActionLabel(action, hero);
            string prefix = selected ? "▸ " : "  ";
            string suffix = available ? string.Empty : $" — {UnavailableReason(hero, action)}";
            AnsiStyle style = !available
                ? AnsiStyle.Muted
                : selected ? AnsiStyle.Selected : AnsiStyle.Normal;

            canvas.Write(
                2,
                statusY + 1 + i,
                ScreenLayout.Fit(prefix + label + suffix, Math.Max(1, canvas.Width - 4)),
                style);
        }
    }

    private static string ActionLabel(CombatAction action, Hero hero)
    {
        return action switch
        {
            CombatAction.Attack => "[1] Атака",
            CombatAction.Skill => $"[2] Навык «{hero.Skill.Name}» ({hero.Skill.ManaCost} MP)",
            CombatAction.ManaPotion => $"[3] Зелье маны ({hero.ManaPotions})",
            _ => "[?] Неизвестное действие"
        };
    }

    private static bool Contains(IReadOnlyList<CombatAction> actions, CombatAction action)
    {
        for (int i = 0; i < actions.Count; i++)
        {
            if (actions[i] == action)
            {
                return true;
            }
        }

        return false;
    }

    private static void WriteBarLine(
        Canvas canvas,
        int x,
        int y,
        int maxWidth,
        string label,
        int current,
        int max,
        AnsiColor color)
    {
        string prefix = $"{label}  [";
        string suffix = $"]  {current} / {max}";
        int barWidth = Math.Min(MaxBarWidth, Math.Max(2, maxWidth - prefix.Length - suffix.Length));
        int column = x;

        canvas.Write(column, y, prefix, AnsiStyle.Normal);
        column += prefix.Length;

        double fraction = max <= 0 ? 0 : Math.Clamp((double)current / max, 0.0, 1.0);
        int filled = (int)Math.Round(fraction * barWidth, MidpointRounding.AwayFromZero);

        if (filled > 0)
        {
            canvas.Write(column, y, new string('█', filled), new AnsiStyle(color));
            column += filled;
        }

        if (barWidth - filled > 0)
        {
            canvas.Write(column, y, new string('░', barWidth - filled), AnsiStyle.Muted);
            column += barWidth - filled;
        }

        canvas.Write(column, y, suffix, AnsiStyle.Normal);
    }

    private static AnsiColor HpColor(int current, int max)
    {
        if (max <= 0)
        {
            return AnsiColor.Red;
        }

        double fraction = Math.Clamp((double)current / max, 0.0, 1.0);

        if (fraction > 0.5)
        {
            return AnsiColor.Green;
        }

        return fraction > 0.25 ? AnsiColor.Yellow : AnsiColor.Red;
    }
}
