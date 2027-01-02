namespace Heroes.Cli.Tui;

/// <summary>ANSI-последовательности входа, выхода и управления терминалом.</summary>
public static class AnsiSequences
{
    public const string EnterAlternateScreen = "\u001b[?1049h";
    public const string LeaveAlternateScreen = "\u001b[?1049l";
    public const string HideCursor = "\u001b[?25l";
    public const string ShowCursor = "\u001b[?25h";
    public const string DisableLineWrap = "\u001b[?7l";
    public const string EnableLineWrap = "\u001b[?7h";
    public const string ResetStyle = "\u001b[0m";
    public const string ClearScreen = "\u001b[2J\u001b[H";

    public static string Enter()
    {
        return EnterAlternateScreen + HideCursor + DisableLineWrap + ClearScreen;
    }

    public static string Leave()
    {
        return ResetStyle + ShowCursor + EnableLineWrap + LeaveAlternateScreen;
    }
}
