namespace Heroes.Cli.Tui;

/// <summary>Стиль ячейки кадра: цвета, начертание и инверсия.</summary>
public readonly record struct AnsiStyle(
    AnsiColor Foreground = AnsiColor.Default,
    AnsiColor Background = AnsiColor.Default,
    bool Bold = false,
    bool Dim = false,
    bool Inverse = false)
{
    public static readonly AnsiStyle Normal = default;

    public static readonly AnsiStyle Selected = new(Inverse: true);

    public static readonly AnsiStyle Accent = new(AnsiColor.Yellow, Bold: true);

    public static readonly AnsiStyle Heading = new(AnsiColor.Cyan, Bold: true);

    public static readonly AnsiStyle Muted = new(AnsiColor.Gray, Dim: true);
}
