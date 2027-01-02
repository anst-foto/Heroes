using Heroes.Cli.Screens;
using Heroes.Cli.Tui;

namespace Heroes.Cli.Tests;

public class TuiTests
{
    [Fact]
    public void AnsiSequences_EnterAndLeave_ContainRequiredSequences()
    {
        string enter = AnsiSequences.Enter();
        string leave = AnsiSequences.Leave();

        Assert.Contains("\u001b[?1049h", enter);
        Assert.Contains("\u001b[?25l", enter);
        Assert.Contains("\u001b[?1049l", leave);
        Assert.Contains("\u001b[?25h", leave);
        Assert.Contains("\u001b[0m", leave);
    }

    [Fact]
    public void AnsiRenderer_RendersCursorPositionAndStyles()
    {
        Canvas canvas = new(3, 1);
        canvas.Write(0, 0, "AB", AnsiStyle.Selected);

        string ansi = AnsiRenderer.Render(canvas);

        Assert.StartsWith("\u001b[1;1H", ansi);
        Assert.Contains("\u001b[0;7mAB", ansi);
        Assert.EndsWith("\u001b[0m", ansi);
    }

    [Fact]
    public void Canvas_DrawBox_DrawsFrameAndTitle()
    {
        Canvas canvas = new(24, 5);

        canvas.DrawBox(0, 0, 24, 5, "Тест", AnsiStyle.Normal);

        string[] lines = canvas.ToPlainText().Split('\n');
        Assert.Contains("┌─ Тест", lines[0]);
        Assert.Contains("┐", lines[0]);
        Assert.Contains("└", lines[4]);
        Assert.Contains("┘", lines[4]);
        Assert.Contains("│", lines[1]);
    }

    [Fact]
    public void ScreenLayout_WrapText_WrapsLongLines()
    {
        IReadOnlyList<string> lines = ScreenLayout.WrapText("один два три четыре", 10);

        Assert.Equal(new[] { "один два", "три четыре" }, lines);
    }

    [Fact]
    public void TooSmallScreen_Render_ContainsMinimumSizeAndCurrentSize()
    {
        string text = TooSmallScreen.Render(40, 10).ToPlainText();

        Assert.Contains("слишком мал", text);
        Assert.Contains("80×24", text);
        Assert.Contains("40×10", text);
        Assert.Contains("Ctrl+C", text);
    }
}
