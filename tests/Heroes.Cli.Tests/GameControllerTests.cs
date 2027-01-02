using Heroes.Cli.App;
using Heroes.Cli.Screens;
using Heroes.Core.Models;

namespace Heroes.Cli.Tests;

public class GameControllerTests
{
    [Fact]
    public void MainMenu_Render_ContainsTitleItemsAndHint()
    {
        GameController controller = new(TestBalance.Create());

        string text = RenderText(controller);

        Assert.Equal(AppScreen.MainMenu, controller.CurrentScreen);
        Assert.Contains("ГЕРОИ", text);

        foreach (string item in MainMenuScreen.Items)
        {
            Assert.Contains(item, text);
        }

        Assert.Contains("Ctrl+C", text);
        Assert.Contains("▸ 1. Новая игра", text);
    }

    [Fact]
    public void MainMenu_Navigation_MovesSelectionAndWraps()
    {
        GameController controller = new(TestBalance.Create());

        controller.HandleKey(TestKeys.Down);
        Assert.Equal(1, controller.SelectedMenuIndex);
        Assert.Contains("▸ 2. Продолжить", RenderText(controller));

        controller.HandleKey(TestKeys.Up);
        controller.HandleKey(TestKeys.Up);
        Assert.Equal(4, controller.SelectedMenuIndex);
        Assert.Contains("▸ 5. Выход", RenderText(controller));

        controller.HandleKey(TestKeys.Down);
        Assert.Equal(0, controller.SelectedMenuIndex);
    }

    [Theory]
    [InlineData(1, "Продолжить")]
    [InlineData(2, "Загрузить")]
    [InlineData(3, "Рекорды")]
    public void MainMenu_PlaceholderItems_OpenPlaceholderAndReturnOnEscape(int itemIndex, string title)
    {
        GameController controller = new(TestBalance.Create());

        for (int i = 0; i < itemIndex; i++)
        {
            controller.HandleKey(TestKeys.Down);
        }

        controller.HandleKey(TestKeys.Enter);

        Assert.Equal(AppScreen.Placeholder, controller.CurrentScreen);
        string text = RenderText(controller);
        Assert.Contains(title, text);
        Assert.Contains("этапе 7", text);

        controller.HandleKey(TestKeys.Escape);
        Assert.Equal(AppScreen.MainMenu, controller.CurrentScreen);
    }

    [Fact]
    public void Placeholder_ReturnsOnEnter()
    {
        GameController controller = new(TestBalance.Create());
        controller.HandleKey(TestKeys.Digit('2'));
        Assert.Equal(AppScreen.Placeholder, controller.CurrentScreen);

        controller.HandleKey(TestKeys.Enter);

        Assert.Equal(AppScreen.MainMenu, controller.CurrentScreen);
    }

    [Fact]
    public void MainMenu_DigitKeys_ActivateItems()
    {
        GameController controller = new(TestBalance.Create());
        controller.HandleKey(TestKeys.Digit('1'));
        Assert.Equal(AppScreen.ClassSelect, controller.CurrentScreen);

        controller = new GameController(TestBalance.Create());
        controller.HandleKey(TestKeys.Digit('3'));
        Assert.Equal(AppScreen.Placeholder, controller.CurrentScreen);
        Assert.Contains("Загрузить", RenderText(controller));

        controller = new GameController(TestBalance.Create());
        controller.HandleKey(TestKeys.Digit('5'));
        Assert.True(controller.ShouldQuit);
    }

    [Fact]
    public void MainMenu_ExitItem_Quits()
    {
        GameController controller = new(TestBalance.Create());
        controller.HandleKey(TestKeys.Up);
        Assert.Equal(4, controller.SelectedMenuIndex);

        controller.HandleKey(TestKeys.Enter);

        Assert.True(controller.ShouldQuit);
    }

    [Fact]
    public void ClassSelect_NewGame_ShowsThreeClasses()
    {
        GameController controller = new(TestBalance.Create());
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
        GameController controller = new(TestBalance.Create());
        controller.HandleKey(TestKeys.Enter);

        var canvas = controller.Render(80, 24);

        // Карточка 72 символа шириной начинается с x = 4 и y = 3; первая строка внутри — y = 4.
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
        GameController controller = new(TestBalance.Create());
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
        GameController controller = new(TestBalance.Create());
        controller.HandleKey(TestKeys.Enter);

        controller.HandleKey(TestKeys.Escape);

        Assert.Equal(AppScreen.MainMenu, controller.CurrentScreen);
    }

    [Fact]
    public void ClassSelect_Enter_StartsBattleWaveOneWithSelectedClass()
    {
        GameController controller = new(TestBalance.Create(), () => 42);
        controller.HandleKey(TestKeys.Digit('1'));
        controller.HandleKey(TestKeys.Digit('2'));

        Assert.Equal(AppScreen.Battle, controller.CurrentScreen);
        string text = RenderText(controller);
        Assert.Contains("Герой", text);
        Assert.Contains("Маг, ур. 1", text);
        Assert.Contains("Враг: Скелет · волна 1", text);
        Assert.Contains("Лог боя", text);
        Assert.Contains("[1] Атака", text);
        Assert.Contains("[2] Навык «Огненный шар» (3 MP)", text);
        Assert.Contains("[3] Зелье маны (2)", text);
    }

    [Fact]
    public void ClassSelect_DigitKey_StartsBattleWithSelectedClass()
    {
        GameController controller = new(TestBalance.Create(), () => 42);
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
    [InlineData(AppScreen.Placeholder)]
    public void CtrlC_QuitsFromAnyScreen(AppScreen screen)
    {
        GameController controller = new(TestBalance.Create(), () => 42);
        NavigateTo(controller, screen);

        Assert.Equal(screen, controller.CurrentScreen);

        controller.HandleKey(TestKeys.CtrlC);

        Assert.True(controller.ShouldQuit);
    }

    [Fact]
    public void CtrlC_QuitsFromDefeatScreen()
    {
        GameController controller = new(
            TestBalance.CreateWithSkeleton(new StatBlock(100, 0, 100, 0, 10)),
            () => 42);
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
            case AppScreen.Placeholder:
                controller.HandleKey(TestKeys.Digit('2'));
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
            default:
                throw new ArgumentOutOfRangeException(nameof(screen), screen, "Экран не поддерживается в этом тесте.");
        }
    }

    private static string RenderText(GameController controller)
    {
        return controller.Render(80, 24).ToPlainText();
    }
}
