using Heroes.Cli.Tui;

namespace Heroes.Cli.Tests;

internal sealed class FakeTerminal : ITerminal
{
    private readonly Queue<ConsoleKeyInfo> _keys;

    public FakeTerminal(int width, int height, params ConsoleKeyInfo[] keys)
    {
        Width = width;
        Height = height;
        _keys = new Queue<ConsoleKeyInfo>(keys);
    }

    public int Width { get; set; }

    public int Height { get; set; }

    public Action<FakeTerminal>? AfterRender { get; set; }

    public bool Disposed { get; private set; }

    public Canvas? LastCanvas { get; private set; }

    public int RenderCount { get; private set; }

    public bool KeyAvailable => _keys.Count > 0;

    public ConsoleKeyInfo ReadKey()
    {
        return _keys.Dequeue();
    }

    public void AddKey(ConsoleKeyInfo key)
    {
        _keys.Enqueue(key);
    }

    public void Render(Canvas canvas)
    {
        LastCanvas = canvas;
        RenderCount++;
        AfterRender?.Invoke(this);
    }

    public void Dispose()
    {
        Disposed = true;
    }
}
