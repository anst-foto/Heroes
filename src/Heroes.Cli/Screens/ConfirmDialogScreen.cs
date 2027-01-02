using Heroes.Cli.Tui;

namespace Heroes.Cli.Screens;

/// <summary>Модальный диалог подтверждения «Да / Нет» поверх текущего экрана.</summary>
public static class ConfirmDialogScreen
{
    public static void Draw(Canvas canvas, string title, string message, bool yesSelected)
    {
        ArgumentNullException.ThrowIfNull(canvas);
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        ArgumentNullException.ThrowIfNull(message);

        int boxWidth = Math.Min(Math.Max(24, canvas.Width - 8), 48);
        int boxX = Math.Max(0, (canvas.Width - boxWidth) / 2);
        int innerWidth = Math.Max(1, boxWidth - 4);
        List<string> lines = [.. ScreenLayout.WrapText(message, innerWidth)];
        int boxHeight = lines.Count + 4;
        int boxY = Math.Max(0, (canvas.Height - boxHeight) / 2);

        canvas.FillRect(boxX, boxY, boxWidth, boxHeight, ' ', AnsiStyle.Normal);
        ScreenLayout.DrawTitledBox(canvas, boxX, boxY, boxWidth, boxHeight, title, AnsiStyle.Normal, AnsiStyle.Accent);

        for (int i = 0; i < lines.Count; i++)
        {
            canvas.Write(boxX + 2, boxY + 1 + i, ScreenLayout.Fit(lines[i], innerWidth), AnsiStyle.Normal);
        }

        string yes = yesSelected ? "▸ Да" : "  Да";
        string no = yesSelected ? "  Нет" : "▸ Нет";
        const string gap = "    ";
        int buttonsWidth = yes.Length + gap.Length + no.Length;
        int buttonsX = boxX + Math.Max(1, (boxWidth - buttonsWidth) / 2);
        int buttonsY = boxY + boxHeight - 2;

        canvas.Write(buttonsX, buttonsY, yes, yesSelected ? AnsiStyle.Selected : AnsiStyle.Normal);
        canvas.Write(buttonsX + yes.Length, buttonsY, gap, AnsiStyle.Normal);
        canvas.Write(
            buttonsX + yes.Length + gap.Length,
            buttonsY,
            no,
            yesSelected ? AnsiStyle.Normal : AnsiStyle.Selected);

        int hintY = canvas.Height - 1;

        if (hintY >= 0)
        {
            canvas.FillRect(0, hintY, canvas.Width, 1, ' ', AnsiStyle.Normal);
            ScreenLayout.WriteHint(canvas, "←/→ — выбор   Enter — подтвердить   Esc — нет");
        }
    }
}
