using Heroes.Cli.App;

namespace Heroes.Cli.Tests;

public class GameLoopTests
{
    [Fact]
    public void CliApplication_Run_WithCtrlC_ReturnsZeroAndDisposesTerminal()
    {
        FakeTerminal terminal = new(80, 24, TestKeys.CtrlC);

        int exitCode = CliApplication.Run(TestBalance.Create(), terminal, TestGame.CreateTempDirectory());

        Assert.Equal(0, exitCode);
        Assert.True(terminal.Disposed);
        Assert.NotNull(terminal.LastCanvas);
        Assert.Contains("ГЕРОИ", terminal.LastCanvas!.ToPlainText());
    }

    [Fact]
    public void CliApplication_Run_ExitMenuItem_ReturnsZeroAndDisposesTerminal()
    {
        FakeTerminal terminal = new(80, 24, TestKeys.Digit('5'));

        int exitCode = CliApplication.Run(TestBalance.Create(), terminal, TestGame.CreateTempDirectory());

        Assert.Equal(0, exitCode);
        Assert.True(terminal.Disposed);
    }

    [Fact]
    public void GameLoop_TooSmallTerminal_ShowsStubAndIgnoresRegularKeys()
    {
        GameController controller = TestGame.CreateController();
        FakeTerminal terminal = new(40, 10, TestKeys.Down, TestKeys.CtrlC);

        using (terminal)
        {
            GameLoop loop = new(terminal, controller);
            int exitCode = loop.Run();

            Assert.Equal(0, exitCode);
        }

        Assert.Equal(0, controller.SelectedMenuIndex);
        Assert.True(terminal.Disposed);
        Assert.NotNull(terminal.LastCanvas);
        Assert.Contains("слишком мал", terminal.LastCanvas!.ToPlainText());
    }

    [Fact]
    public void GameLoop_ResizeFromTooSmallToMinimum_RendersCurrentScreen()
    {
        GameController controller = TestGame.CreateController();
        FakeTerminal terminal = new(40, 10)
        {
            AfterRender = t =>
            {
                if (t.RenderCount == 1)
                {
                    t.Width = 80;
                    t.Height = 24;
                }
                else if (t.RenderCount == 2)
                {
                    t.AddKey(TestKeys.CtrlC);
                }
            }
        };

        using (terminal)
        {
            GameLoop loop = new(terminal, controller);
            int exitCode = loop.Run();

            Assert.Equal(0, exitCode);
        }

        Assert.Equal(2, terminal.RenderCount);
        Assert.Equal(AppScreen.MainMenu, controller.CurrentScreen);
        Assert.NotNull(terminal.LastCanvas);
        Assert.Contains("ГЕРОИ", terminal.LastCanvas!.ToPlainText());
    }

    [Fact]
    public void GameLoop_NavigatesAndExitsWithoutRealConsole()
    {
        FakeTerminal terminal = new(
            80,
            24,
            TestKeys.Down,
            TestKeys.Enter,
            TestKeys.Escape,
            TestKeys.Digit('5'));

        int exitCode = CliApplication.Run(TestBalance.Create(), terminal, TestGame.CreateTempDirectory());

        Assert.Equal(0, exitCode);
        Assert.True(terminal.Disposed);
        Assert.NotNull(terminal.LastCanvas);
    }

    [Fact]
    public void GameLoop_PlaysBattleThroughFakeTerminalAndExits()
    {
        FakeTerminal terminal = new(
            80,
            24,
            TestKeys.Digit('1'),
            TestKeys.Enter,
            TestKeys.Digit('1'),
            TestKeys.Digit('1'),
            TestKeys.Digit('3'),
            TestKeys.Digit('5'));

        int exitCode = CliApplication.Run(TestBalance.Create(), terminal, TestGame.CreateTempDirectory());

        Assert.Equal(0, exitCode);
        Assert.True(terminal.Disposed);
        Assert.NotNull(terminal.LastCanvas);
        Assert.Contains("ГЕРОИ", terminal.LastCanvas!.ToPlainText());
    }
}
