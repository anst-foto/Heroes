using Heroes.Cli.Tui;

namespace Heroes.Cli.Screens;

/// <summary>Оверлей паузы в бою: «Продолжить», «В главное меню» (с подтверждением), «Выход».</summary>
public static class PauseScreen
{
    public static IReadOnlyList<string> Items { get; } =
    [
        "Продолжить",
        "В главное меню",
        "Выход"
    ];

    public static void DrawOverlay(Canvas canvas, int selectedIndex)
    {
        ArgumentNullException.ThrowIfNull(canvas);

        int boxWidth = Math.Min(Math.Max(20, canvas.Width - 8), 40);
        int boxHeight = Items.Count + 2;
        int boxX = Math.Max(0, (canvas.Width - boxWidth) / 2);
        int boxY = Math.Max(0, (canvas.Height - boxHeight) / 2 - 1);

        canvas.FillRect(boxX, boxY, boxWidth, boxHeight, ' ', AnsiStyle.Normal);
        ScreenLayout.DrawTitledBox(canvas, boxX, boxY, boxWidth, boxHeight, "ПАУЗА", AnsiStyle.Normal, AnsiStyle.Accent);
        ScreenLayout.WriteCenteredMenu(canvas, boxY + 1, Items, selectedIndex);

        int hintY = canvas.Height - 1;

        if (hintY >= 0)
        {
            canvas.FillRect(0, hintY, canvas.Width, 1, ' ', AnsiStyle.Normal);
            ScreenLayout.WriteHint(canvas, "↑/↓ — выбор   Enter — подтвердить   Esc — продолжить");
        }
    }
}
