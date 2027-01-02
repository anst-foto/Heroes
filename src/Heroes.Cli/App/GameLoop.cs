using Heroes.Cli.Screens;
using Heroes.Cli.Tui;

namespace Heroes.Cli.App;

/// <summary>Цикл TUI: полная перерисовка кадра, опрос ввода, размер окна и заглушка 80×24.</summary>
public sealed class GameLoop
{
    public const int MinimumWidth = 80;
    public const int MinimumHeight = 24;

    private readonly ITerminal _terminal;
    private readonly GameController _controller;

    public GameLoop(ITerminal terminal, GameController controller)
    {
        ArgumentNullException.ThrowIfNull(terminal);
        ArgumentNullException.ThrowIfNull(controller);
        _terminal = terminal;
        _controller = controller;
    }

    public int Run()
    {
        int lastWidth = -1;
        int lastHeight = -1;
        bool needsRender = true;

        while (!_controller.ShouldQuit)
        {
            int width = Math.Max(0, _terminal.Width);
            int height = Math.Max(0, _terminal.Height);
            bool tooSmall = width < MinimumWidth || height < MinimumHeight;

            if (needsRender || width != lastWidth || height != lastHeight)
            {
                lastWidth = width;
                lastHeight = height;
                needsRender = false;

                Canvas canvas = tooSmall ? TooSmallScreen.Render(width, height) : _controller.Render(width, height);
                _terminal.Render(canvas);
            }

            if (_terminal.KeyAvailable)
            {
                ConsoleKeyInfo key = _terminal.ReadKey();

                if (!tooSmall || GameController.IsCtrlC(key))
                {
                    _controller.HandleKey(key);
                }

                needsRender = true;
            }
            else
            {
                Thread.Sleep(50);
            }
        }

        return 0;
    }
}
