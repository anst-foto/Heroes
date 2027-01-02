using Heroes.Cli.App;
using Heroes.Cli.Screens;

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
    public void ClassSelect_Enter_OpensHeroCardWithDetailsAndBack()
    {
        GameController controller = new(TestBalance.Create());
        controller.HandleKey(TestKeys.Enter);
        controller.HandleKey(TestKeys.Enter);

        Assert.Equal(AppScreen.HeroCard, controller.CurrentScreen);
        string text = RenderText(controller);
        Assert.Contains("КАРТОЧКА ГЕРОЯ", text);
        Assert.Contains("Класс: Воин · Ближний боец", text);
        Assert.Contains("Характеристики: HP 40, MP 8, Атака 10, Защита 4, Скорость 5", text);
        Assert.Contains("Навык: «Тяжёлый удар» · стоимость 2 MP", text);
        Assert.Contains("Зелья маны на старте: 2", text);
        Assert.Contains("▸ [ Назад ]", text);

        controller.HandleKey(TestKeys.Escape);
        Assert.Equal(AppScreen.MainMenu, controller.CurrentScreen);

        controller.HandleKey(TestKeys.Enter);
        controller.HandleKey(TestKeys.Digit('2'));
        Assert.Equal(AppScreen.HeroCard, controller.CurrentScreen);
        Assert.Contains("Класс: Маг · Стеклянная пушка", RenderText(controller));

        controller.HandleKey(TestKeys.Enter);
        Assert.Equal(AppScreen.MainMenu, controller.CurrentScreen);
    }

    [Fact]
    public void ClassSelect_DigitKey_SelectsClassAndOpensHeroCard()
    {
        GameController controller = new(TestBalance.Create());
        controller.HandleKey(TestKeys.Enter);

        controller.HandleKey(TestKeys.Digit('3'));

        Assert.Equal(2, controller.SelectedClassIndex);
        Assert.Equal(AppScreen.HeroCard, controller.CurrentScreen);
        string text = RenderText(controller);
        Assert.Contains("Класс: Жрец", text);
        Assert.Contains("Исцеление", text);
    }

    [Theory]
    [InlineData(AppScreen.MainMenu)]
    [InlineData(AppScreen.ClassSelect)]
    [InlineData(AppScreen.HeroCard)]
    [InlineData(AppScreen.Placeholder)]
    public void CtrlC_QuitsFromAnyScreen(AppScreen screen)
    {
        GameController controller = new(TestBalance.Create());
        controller.HandleKey(TestKeys.Digit('1'));

        if (screen == AppScreen.HeroCard)
        {
            controller.HandleKey(TestKeys.Enter);
        }
        else if (screen == AppScreen.MainMenu)
        {
            controller.HandleKey(TestKeys.Escape);
        }
        else if (screen == AppScreen.Placeholder)
        {
            controller.HandleKey(TestKeys.Escape);
            controller.HandleKey(TestKeys.Digit('2'));
        }

        Assert.Equal(screen, controller.CurrentScreen);

        controller.HandleKey(TestKeys.CtrlC);

        Assert.True(controller.ShouldQuit);
    }

    private static string RenderText(GameController controller)
    {
        return controller.Render(80, 24).ToPlainText();
    }
}
