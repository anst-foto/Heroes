namespace Heroes.Cli.Tests;

internal static class TestKeys
{
    public static ConsoleKeyInfo Up => new('\0', ConsoleKey.UpArrow, false, false, false);

    public static ConsoleKeyInfo Down => new('\0', ConsoleKey.DownArrow, false, false, false);

    public static ConsoleKeyInfo Left => new('\0', ConsoleKey.LeftArrow, false, false, false);

    public static ConsoleKeyInfo Right => new('\0', ConsoleKey.RightArrow, false, false, false);

    public static ConsoleKeyInfo Enter => new('\r', ConsoleKey.Enter, false, false, false);

    public static ConsoleKeyInfo Space => new(' ', ConsoleKey.Spacebar, false, false, false);

    public static ConsoleKeyInfo Escape => new('\u001b', ConsoleKey.Escape, false, false, false);

    public static ConsoleKeyInfo CtrlC => new('\u0003', ConsoleKey.C, false, false, true);

    public static ConsoleKeyInfo Digit(char digit)
    {
        return new ConsoleKeyInfo(digit, ConsoleKey.D1, false, false, false);
    }
}
