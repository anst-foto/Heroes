using System.Text;

namespace Heroes.Cli.Tui;

/// <summary>Преобразует кадр Canvas в строку ANSI-последовательностей с полной перерисовкой.</summary>
public static class AnsiRenderer
{
    public static string Render(Canvas canvas)
    {
        ArgumentNullException.ThrowIfNull(canvas);

        StringBuilder builder = new();

        for (int y = 0; y < canvas.Height; y++)
        {
            builder.Append("\u001b[").Append(y + 1).Append(";1H");
            AnsiStyle? currentStyle = null;

            for (int x = 0; x < canvas.Width; x++)
            {
                AnsiStyle style = canvas.GetStyle(x, y);

                if (currentStyle != style)
                {
                    builder.Append(BuildStyleCode(style));
                    currentStyle = style;
                }

                builder.Append(canvas.GetChar(x, y));
            }

            builder.Append(AnsiSequences.ResetStyle);
        }

        return builder.ToString();
    }

    public static string BuildStyleCode(AnsiStyle style)
    {
        StringBuilder builder = new("\u001b[0");

        if (style.Bold)
        {
            builder.Append(";1");
        }

        if (style.Dim)
        {
            builder.Append(";2");
        }

        if (style.Inverse)
        {
            builder.Append(";7");
        }

        if (style.Foreground != AnsiColor.Default)
        {
            builder.Append(';').Append((int)style.Foreground);
        }

        if (style.Background != AnsiColor.Default)
        {
            builder.Append(';').Append((int)style.Background + 10);
        }

        builder.Append('m');
        return builder.ToString();
    }
}
