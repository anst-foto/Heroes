using Heroes.Cli.App;
using Heroes.Cli.Screens;
using Heroes.Core.Models;

namespace Heroes.Cli.Tests;

public class GameControllerTests
{
    [Fact]
    public void MainMenu_Render_ContainsTitleItemsAndHint()
    {
        GameController controller = TestGame.CreateController();

        string text = RenderText(controller);

        Assert.Equal(AppScreen.MainMenu, controller.CurrentScreen);
        Assert.Contains("ГЕРОИ", text);

        foreach (string item in MainMenuScreen.Items)
        {
            Assert.Contains(item, text);
        }

        Assert.Contains("Ctrl+C", text);
        Assert.Contains("▸ 1. Новая игра", text);
        Assert.Contains("Продолжить — нет сохранения", text);
    }

    [Fact]
    public void MainMenu_Navigation_SkipsDisabledContinue()
    {
        GameController controller = TestGame.CreateController();

        controller.HandleKey(TestKeys.Down);
        Assert.Equal(2, controller.SelectedMenuIndex);
        Assert.Contains("▸ 3. Загрузить", RenderText(controller));

        controller.HandleKey(TestKeys.Up);
        Assert.Equal(0, controller.SelectedMenuIndex);

        controller.HandleKey(TestKeys.Up);
        Assert.Equal(4, controller.SelectedMenuIndex);
    }

    [Fact]
    public void MainMenu_Navigation_VisitsContinueWhenAvailable()
    {
        string root = TestGame.CreateTempDirectory();
        GameController setup = TestGame.CreateController(dataDirectory: root);
        setup.HandleKey(TestKeys.Digit('1'));
        setup.HandleKey(TestKeys.Enter);
        setup.HandleKey(TestKeys.Digit('1'));
        setup.HandleKey(TestKeys.Digit('1'));
        setup.HandleKey(TestKeys.Digit('3'));

        GameController controller = TestGame.CreateController(dataDirectory: root);
        controller.HandleKey(TestKeys.Down);

        Assert.Equal(1, controller.SelectedMenuIndex);
        Assert.Contains("▸ 2. Продолжить", RenderText(controller));
        Assert.DoesNotContain("нет сохранения", RenderText(controller));
    }

    [Fact]
    public void MainMenu_DigitKeys_ActivateItems()
    {
        GameController controller = TestGame.CreateController();
        controller.HandleKey(TestKeys.Digit('1'));
        Assert.Equal(AppScreen.ClassSelect, controller.CurrentScreen);

        controller = TestGame.CreateController();
        controller.HandleKey(TestKeys.Digit('2'));
        Assert.Equal(AppScreen.MainMenu, controller.CurrentScreen);

        controller = TestGame.CreateController();
        controller.HandleKey(TestKeys.Digit('3'));
        Assert.Equal(AppScreen.Slots, controller.CurrentScreen);

        controller = TestGame.CreateController();
        controller.HandleKey(TestKeys.Digit('4'));
        Assert.Equal(AppScreen.Records, controller.CurrentScreen);

        controller = TestGame.CreateController();
        controller.HandleKey(TestKeys.Digit('5'));
        Assert.True(controller.ShouldQuit);
    }

    [Fact]
    public void MainMenu_ExitItem_Quits()
    {
        GameController controller = TestGame.CreateController();
        controller.HandleKey(TestKeys.Up);
        Assert.Equal(4, controller.SelectedMenuIndex);

        controller.HandleKey(TestKeys.Enter);

        Assert.True(controller.ShouldQuit);
    }

    [Fact]
    public void ClassSelect_NewGame_ShowsThreeClasses()
    {
        GameController controller = TestGame.CreateController();
        controller.HandleKey(TestKeys.Enter);

        Assert.Equal(AppScreen.ClassSelect, controller.CurrentScreen);
        string text = RenderText(controller);
        Assert.Contains("ВЫБОР КЛАССА", text);
        Assert.Contains("Воин", text);
        Assert.Contains("Маг", text);
        Assert.Contains("Жрец", text);
        Assert.Contains("Тяжёлый удар", text);
        Assert.Contains("Огненный шар", text);
        Assert.Contains("Исцеление", text);
        Assert.Contains("▸ 1. Воин", text);
    }

    [Fact]
    public void ClassSelect_SelectedCard_HighlightsWholeCardInterior()
    {
        GameController controller = TestGame.CreateController();
        controller.HandleKey(TestKeys.Enter);

        var canvas = controller.Render(80, 24);

        for (int x = 5; x <= 74; x++)
        {
            Assert.True(canvas.GetStyle(x, 4).Inverse);
        }

        Assert.True(canvas.GetStyle(4, 4).Inverse);
        Assert.False(canvas.GetStyle(3, 4).Inverse);
    }

    [Fact]
    public void ClassSelect_Navigation_WorksAndWraps()
    {
        GameController controller = TestGame.CreateController();
        controller.HandleKey(TestKeys.Enter);

        controller.HandleKey(TestKeys.Down);
        Assert.Equal(1, controller.SelectedClassIndex);
        Assert.Contains("▸ 2. Маг", RenderText(controller));

        controller.HandleKey(TestKeys.Down);
        controller.HandleKey(TestKeys.Down);
        Assert.Equal(0, controller.SelectedClassIndex);

        controller.HandleKey(TestKeys.Up);
        Assert.Equal(2, controller.SelectedClassIndex);
    }

    [Fact]
    public void ClassSelect_Escape_ReturnsToMainMenu()
    {
        GameController controller = TestGame.CreateController();
        controller.HandleKey(TestKeys.Enter);

        controller.HandleKey(TestKeys.Escape);

        Assert.Equal(AppScreen.MainMenu, controller.CurrentScreen);
    }

    [Fact]
    public void ClassSelect_Enter_StartsBattleWaveOneWithSelectedClass()
    {
        GameController controller = TestGame.CreateController();
        controller.HandleKey(TestKeys.Digit('1'));
        controller.HandleKey(TestKeys.Digit('2'));

        Assert.Equal(AppScreen.Battle, controller.CurrentScreen);
        string text = RenderText(controller);
        Assert.Contains("Маг, ур. 1", text);
        Assert.Contains("Враг: Скелет · волна 1", text);
        Assert.Contains("Лог боя", text);
        Assert.Contains("[2] Навык «Огненный шар» (3 MP)", text);
    }

    [Fact]
    public void ClassSelect_DigitKey_StartsBattleWithSelectedClass()
    {
        GameController controller = TestGame.CreateController();
        controller.HandleKey(TestKeys.Enter);
        controller.HandleKey(TestKeys.Digit('3'));

        Assert.Equal(2, controller.SelectedClassIndex);
        Assert.Equal(AppScreen.Battle, controller.CurrentScreen);
        string text = RenderText(controller);
        Assert.Contains("Жрец, ур. 1", text);
        Assert.Contains("Исцеление", text);
    }

    [Theory]
    [InlineData(AppScreen.MainMenu)]
    [InlineData(AppScreen.ClassSelect)]
    [InlineData(AppScreen.Battle)]
    [InlineData(AppScreen.Pause)]
    [InlineData(AppScreen.Reward)]
    [InlineData(AppScreen.Slots)]
    [InlineData(AppScreen.Records)]
    [InlineData(AppScreen.Message)]
    public void CtrlC_QuitsFromAnyScreen(AppScreen screen)
    {
        string root = TestGame.CreateTempDirectory();
        string recordsPath = Heroes.Core.Saving.SavePaths.GetRecordsPath(root);

        if (screen == AppScreen.Message)
        {
            File.WriteAllText(recordsPath, "{");
        }

        GameController controller = TestGame.CreateController(dataDirectory: root);
        NavigateTo(controller, screen);

        Assert.Equal(screen, controller.CurrentScreen);

        controller.HandleKey(TestKeys.CtrlC);

        Assert.True(controller.ShouldQuit);
    }

    [Fact]
    public void CtrlC_QuitsFromDefeatScreen()
    {
        GameController controller = TestGame.CreateController(
            TestBalance.CreateWithSkeleton(new StatBlock(100, 0, 100, 0, 10)));
        controller.HandleKey(TestKeys.Digit('1'));
        controller.HandleKey(TestKeys.Enter);

        Assert.Equal(AppScreen.Defeat, controller.CurrentScreen);

        controller.HandleKey(TestKeys.CtrlC);

        Assert.True(controller.ShouldQuit);
    }

    private static void NavigateTo(GameController controller, AppScreen screen)
    {
        switch (screen)
        {
            case AppScreen.MainMenu:
                break;
            case AppScreen.ClassSelect:
                controller.HandleKey(TestKeys.Digit('1'));
                break;
            case AppScreen.Battle:
                controller.HandleKey(TestKeys.Digit('1'));
                controller.HandleKey(TestKeys.Enter);
                break;
            case AppScreen.Pause:
                NavigateTo(controller, AppScreen.Battle);
                controller.HandleKey(TestKeys.Escape);
                break;
            case AppScreen.Reward:
                NavigateTo(controller, AppScreen.Battle);
                controller.HandleKey(TestKeys.Digit('1'));
                controller.HandleKey(TestKeys.Digit('1'));
                break;
            case AppScreen.Slots:
                controller.HandleKey(TestKeys.Digit('3'));
                break;
            case AppScreen.Records:
                controller.HandleKey(TestKeys.Digit('4'));
                break;
            case AppScreen.Message:
                controller.HandleKey(TestKeys.Digit('4'));
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(screen), screen, "Экран не поддерживается в этом тесте.");
        }
    }

    private static string RenderText(GameController controller)
    {
        return controller.Render(80, 24).ToPlainText();
    }
}
