using Heroes.Cli.Screens;
using Heroes.Cli.Tui;
using Heroes.Core.Balance;
using Heroes.Core.Models;

namespace Heroes.Cli.App;

/// <summary>Навигация по экранам этапа 5: главное меню, заглушки, выбор класса и карточка героя.</summary>
public sealed class GameController
{
    private readonly BalanceConfig _balance;
    private readonly IReadOnlyList<HeroClassDefinition> _classes;
    private string _placeholderTitle = string.Empty;
    private HeroClassDefinition? _selectedClass;

    public GameController(BalanceConfig balance)
    {
        ArgumentNullException.ThrowIfNull(balance);
        _balance = balance;
        _classes = HeroClassCatalog.All(balance);
    }

    public AppScreen CurrentScreen { get; private set; } = AppScreen.MainMenu;

    public int SelectedMenuIndex { get; private set; }

    public int SelectedClassIndex { get; private set; }

    public bool ShouldQuit { get; private set; }

    public static bool IsCtrlC(ConsoleKeyInfo key)
    {
        return (key.Key == ConsoleKey.C && (key.Modifiers & ConsoleModifiers.Control) != 0)
               || key.KeyChar == '\u0003';
    }

    public void HandleKey(ConsoleKeyInfo key)
    {
        if (IsCtrlC(key))
        {
            ShouldQuit = true;
            return;
        }

        switch (CurrentScreen)
        {
            case AppScreen.MainMenu:
                HandleMainMenuKey(key);
                break;
            case AppScreen.Placeholder:
                if (IsConfirm(key) || key.Key == ConsoleKey.Escape)
                {
                    CurrentScreen = AppScreen.MainMenu;
                }

                break;
            case AppScreen.ClassSelect:
                HandleClassSelectKey(key);
                break;
            case AppScreen.HeroCard:
                if (IsConfirm(key) || key.Key == ConsoleKey.Escape)
                {
                    CurrentScreen = AppScreen.MainMenu;
                }

                break;
            default:
                throw new InvalidOperationException("Неизвестный экран.");
        }
    }

    public Canvas Render(int width, int height)
    {
        return CurrentScreen switch
        {
            AppScreen.MainMenu => MainMenuScreen.Render(width, height, SelectedMenuIndex),
            AppScreen.Placeholder => MessageScreen.Render(
                width,
                height,
                _placeholderTitle,
                "Будет доступно на этапе 7 (сохранения и рекорды)."),
            AppScreen.ClassSelect => ClassSelectScreen.Render(width, height, SelectedClassIndex, _classes),
            AppScreen.HeroCard => HeroCardScreen.Render(
                width,
                height,
                _selectedClass ?? throw new InvalidOperationException("Класс не выбран."),
                _balance.Potions.StartingStock),
            _ => throw new InvalidOperationException("Неизвестный экран.")
        };
    }

    private static bool IsConfirm(ConsoleKeyInfo key)
    {
        return key.Key == ConsoleKey.Enter || key.Key == ConsoleKey.Spacebar;
    }

    private static bool TryGetDigit(ConsoleKeyInfo key, out int index)
    {
        if (key.KeyChar >= '1' && key.KeyChar <= '9')
        {
            index = key.KeyChar - '1';
            return true;
        }

        index = -1;
        return false;
    }

    private void HandleMainMenuKey(ConsoleKeyInfo key)
    {
        int count = MainMenuScreen.Items.Count;

        if (key.Key == ConsoleKey.UpArrow)
        {
            SelectedMenuIndex = (SelectedMenuIndex - 1 + count) % count;
            return;
        }

        if (key.Key == ConsoleKey.DownArrow)
        {
            SelectedMenuIndex = (SelectedMenuIndex + 1) % count;
            return;
        }

        if (TryGetDigit(key, out int digitIndex) && digitIndex < count)
        {
            SelectedMenuIndex = digitIndex;
            ActivateMenuItem();
            return;
        }

        if (IsConfirm(key))
        {
            ActivateMenuItem();
        }
    }

    private void ActivateMenuItem()
    {
        switch (SelectedMenuIndex)
        {
            case 0:
                SelectedClassIndex = 0;
                CurrentScreen = AppScreen.ClassSelect;
                break;
            case 1:
            case 2:
            case 3:
                _placeholderTitle = MainMenuScreen.Items[SelectedMenuIndex];
                CurrentScreen = AppScreen.Placeholder;
                break;
            case 4:
                ShouldQuit = true;
                break;
        }
    }

    private void HandleClassSelectKey(ConsoleKeyInfo key)
    {
        int count = _classes.Count;

        if (key.Key == ConsoleKey.UpArrow)
        {
            SelectedClassIndex = (SelectedClassIndex - 1 + count) % count;
            return;
        }

        if (key.Key == ConsoleKey.DownArrow)
        {
            SelectedClassIndex = (SelectedClassIndex + 1) % count;
            return;
        }

        if (key.Key == ConsoleKey.Escape)
        {
            CurrentScreen = AppScreen.MainMenu;
            return;
        }

        if (TryGetDigit(key, out int digitIndex) && digitIndex < count)
        {
            SelectedClassIndex = digitIndex;
            OpenHeroCard();
            return;
        }

        if (IsConfirm(key))
        {
            OpenHeroCard();
        }
    }

    private void OpenHeroCard()
    {
        _selectedClass = _classes[SelectedClassIndex];
        CurrentScreen = AppScreen.HeroCard;
    }
}
