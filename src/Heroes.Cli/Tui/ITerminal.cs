namespace Heroes.Cli.Tui;

/// <summary>Абстракция терминала: размеры, ввод клавиш и вывод кадра.</summary>
public interface ITerminal : IDisposable
{
    int Width { get; }

    int Height { get; }

    bool KeyAvailable { get; }

    ConsoleKeyInfo ReadKey();

    void Render(Canvas canvas);
}
