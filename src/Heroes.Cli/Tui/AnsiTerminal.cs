using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Text;

namespace Heroes.Cli.Tui;

/// <summary>Реальный терминал: альтернативный экран, UTF-8, VT на Windows, восстановление при Dispose.</summary>
public sealed class AnsiTerminal : ITerminal
{
    private const int StdOutputHandle = -11;
    private const uint EnableVirtualTerminalProcessing = 0x0004;
    private const nint InvalidHandleValue = -1;

    private readonly TextWriter _output = Console.Out;
    private readonly bool _originalTreatControlCAsInput;
    private bool _disposed;

    public AnsiTerminal()
    {
        Console.OutputEncoding = Encoding.UTF8;

        if (OperatingSystem.IsWindows())
        {
            EnableVirtualTerminal();
        }

        _originalTreatControlCAsInput = Console.TreatControlCAsInput;
        Console.TreatControlCAsInput = true;

        _output.Write(AnsiSequences.Enter());
        _output.Flush();
    }

    public int Width => Console.WindowWidth;

    public int Height => Console.WindowHeight;

    public bool KeyAvailable => Console.KeyAvailable;

    public ConsoleKeyInfo ReadKey()
    {
        return Console.ReadKey(intercept: true);
    }

    public void Render(Canvas canvas)
    {
        ArgumentNullException.ThrowIfNull(canvas);

        _output.Write(AnsiRenderer.Render(canvas));
        _output.Flush();
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        _output.Write(AnsiSequences.Leave());
        _output.Flush();
        Console.TreatControlCAsInput = _originalTreatControlCAsInput;
    }

    [SupportedOSPlatform("windows")]
    private static void EnableVirtualTerminal()
    {
        nint handle = GetStdHandle(StdOutputHandle);

        if (handle == 0 || handle == InvalidHandleValue)
        {
            return;
        }

        if (GetConsoleMode(handle, out uint mode) && (mode & EnableVirtualTerminalProcessing) == 0)
        {
            SetConsoleMode(handle, mode | EnableVirtualTerminalProcessing);
        }
    }

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern nint GetStdHandle(int nStdHandle);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool GetConsoleMode(nint hConsoleHandle, out uint lpMode);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool SetConsoleMode(nint hConsoleHandle, uint dwMode);
}
