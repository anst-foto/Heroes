using Heroes.Cli.Screens;
using Heroes.Cli.Tui;
using Heroes.Core.Arena;
using Heroes.Core.Balance;
using Heroes.Core.Combat;
using Heroes.Core.Models;
using Heroes.Core.Progression;

namespace Heroes.Cli.App;

/// <summary>Навигация и игровой цикл TUI: меню, выбор класса, бой, пауза, награда и поражение.</summary>
public sealed class GameController
{
    public const string Stage7Message = "Будет доступно на этапе 7 (сохранения и рекорды).";

    private const string DefaultPlaceholderHint = "Enter / Esc — назад в меню";

    private static readonly CombatAction[] BattleActions =
    [
        CombatAction.Attack,
        CombatAction.Skill,
        CombatAction.ManaPotion
    ];

    private readonly BalanceConfig _balance;
    private readonly IReadOnlyList<HeroClassDefinition> _classes;
    private readonly CombatEngine _combatEngine;
    private readonly ProgressionService _progression;
    private readonly ArenaService _arena;
    private readonly Func<int> _nextSeed;

    private AppScreen _placeholderReturnScreen = AppScreen.MainMenu;
    private string _placeholderTitle = string.Empty;
    private string _placeholderMessage = Stage7Message;
    private string _placeholderHint = DefaultPlaceholderHint;

    private Hero? _hero;
    private int _wave;
    private int _defeatedWaves;
    private BattleEncounter? _encounter;
    private CombatState? _combat;
    private BattleSnapshot? _battleStartSnapshot;
    private RewardSummary? _reward;

    private int _selectedBattleActionIndex;
    private int _selectedRewardIndex;
    private int _selectedDefeatIndex;
    private int _selectedPauseIndex;
    private bool _exitConfirmOpen;
    private bool _exitConfirmYesSelected;

    public GameController(BalanceConfig balance, Func<int>? nextSeed = null)
    {
        ArgumentNullException.ThrowIfNull(balance);

        _balance = balance;
        _classes = HeroClassCatalog.All(balance);
        _combatEngine = new CombatEngine(balance);
        _progression = new ProgressionService(balance);
        _arena = new ArenaService(balance);
        _nextSeed = nextSeed ?? (() => Random.Shared.Next());
    }

    public AppScreen CurrentScreen { get; private set; } = AppScreen.MainMenu;

    public int SelectedMenuIndex { get; private set; }

    public int SelectedClassIndex { get; private set; }

    public bool ShouldQuit { get; private set; }

    public CombatState? CurrentCombat => _combat;

    public int CurrentWave => _wave;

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
                    CurrentScreen = _placeholderReturnScreen;
                }

                break;
            case AppScreen.ClassSelect:
                HandleClassSelectKey(key);
                break;
            case AppScreen.Battle:
                HandleBattleKey(key);
                break;
            case AppScreen.Pause:
                HandlePauseKey(key);
                break;
            case AppScreen.Reward:
                HandleRewardKey(key);
                break;
            case AppScreen.Defeat:
                HandleDefeatKey(key);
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
                _placeholderMessage,
                _placeholderHint),
            AppScreen.ClassSelect => ClassSelectScreen.Render(width, height, SelectedClassIndex, _classes),
            AppScreen.Battle => RenderBattle(width, height),
            AppScreen.Pause => RenderPause(width, height),
            AppScreen.Reward => RenderReward(width, height),
            AppScreen.Defeat => RenderDefeat(width, height),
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

    private static HeroState CaptureHeroState(Hero hero)
    {
        return new HeroState(
            hero.Level,
            hero.Xp,
            hero.XpToNext,
            hero.Stats,
            hero.Hp,
            hero.Mp,
            hero.ManaPotions);
    }

    private static void RestoreHeroState(Hero hero, HeroState state)
    {
        hero.Level = state.Level;
        hero.Xp = state.Xp;
        hero.XpToNext = state.XpToNext;
        hero.Stats = state.Stats;
        hero.Hp = state.Hp;
        hero.Mp = state.Mp;
        hero.ManaPotions = state.ManaPotions;
    }

    private static bool ContainsAction(IReadOnlyList<CombatAction> actions, CombatAction action)
    {
        for (int i = 0; i < actions.Count; i++)
        {
            if (actions[i] == action)
            {
                return true;
            }
        }

        return false;
    }

    private Canvas RenderBattle(int width, int height)
    {
        if (_combat is null)
        {
            throw new InvalidOperationException("Бой не начат.");
        }

        IReadOnlyList<CombatAction> available = _combatEngine.GetAvailableHeroActions(_combat);

        return BattleScreen.Render(
            width,
            height,
            _combat,
            _wave,
            available,
            _selectedBattleActionIndex,
            _balance.Ui.BattleLogLines);
    }

    private Canvas RenderPause(int width, int height)
    {
        Canvas canvas = RenderBattle(width, height);

        if (_exitConfirmOpen)
        {
            ConfirmDialogScreen.Draw(
                canvas,
                "В главное меню?",
                "Ход текущего боя не сохранится.",
                _exitConfirmYesSelected);
        }
        else
        {
            PauseScreen.DrawOverlay(canvas, _selectedPauseIndex);
        }

        return canvas;
    }

    private Canvas RenderReward(int width, int height)
    {
        if (_hero is null || _reward is null)
        {
            throw new InvalidOperationException("Награда не рассчитана.");
        }

        return RewardScreen.Render(
            width,
            height,
            _hero,
            _reward.Wave,
            _reward.XpReward,
            _reward.PreviousLevel,
            _reward.LevelUp,
            _reward.NextWave,
            _selectedRewardIndex);
    }

    private Canvas RenderDefeat(int width, int height)
    {
        if (_hero is null)
        {
            throw new InvalidOperationException("Герой не создан.");
        }

        return DefeatScreen.Render(width, height, _hero, _defeatedWaves, _selectedDefeatIndex);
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
                ShowPlaceholder(
                    MainMenuScreen.Items[SelectedMenuIndex],
                    Stage7Message,
                    AppScreen.MainMenu,
                    DefaultPlaceholderHint);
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
            StartNewRun();
            return;
        }

        if (IsConfirm(key))
        {
            StartNewRun();
        }
    }

    private void StartNewRun()
    {
        HeroClassId classId = _classes[SelectedClassIndex].Id;
        _hero = _progression.CreateHero(classId);
        _defeatedWaves = 0;
        _reward = null;
        _battleStartSnapshot = null;
        BeginBattle(1);
    }

    private void BeginBattle(int wave)
    {
        if (_hero is null)
        {
            throw new InvalidOperationException("Герой не создан.");
        }

        int seed = _nextSeed();
        BattleEncounter encounter = _arena.CreateEncounter(wave, seed);
        _wave = wave;
        _encounter = encounter;
        _battleStartSnapshot = new BattleSnapshot(wave, seed, CaptureHeroState(_hero));
        StartCombat(encounter);
    }

    private void RetryBattle()
    {
        if (_hero is null || _battleStartSnapshot is null)
        {
            return;
        }

        RestoreHeroState(_hero, _battleStartSnapshot.Hero);
        BattleEncounter encounter = _arena.CreateEncounter(_battleStartSnapshot.Wave, _battleStartSnapshot.Seed);
        _wave = _battleStartSnapshot.Wave;
        _encounter = encounter;
        StartCombat(encounter);
    }

    private void StartCombat(BattleEncounter encounter)
    {
        if (_hero is null)
        {
            throw new InvalidOperationException("Герой не создан.");
        }

        _combat = _combatEngine.Start(_hero, encounter.Enemy);
        _selectedBattleActionIndex = 0;
        _selectedPauseIndex = 0;
        _exitConfirmOpen = false;
        _exitConfirmYesSelected = false;

        if (_combat.CurrentActor == CombatParticipant.Enemy && !_combat.IsFinished)
        {
            _combatEngine.ExecuteEnemyTurn(_combat);
        }

        if (_combat.Status == CombatStatus.Defeat)
        {
            _selectedDefeatIndex = 0;
            CurrentScreen = AppScreen.Defeat;
        }
        else
        {
            CurrentScreen = AppScreen.Battle;
        }
    }

    private void HandleBattleKey(ConsoleKeyInfo key)
    {
        if (_combat is null)
        {
            return;
        }

        if (key.Key == ConsoleKey.Escape)
        {
            _selectedPauseIndex = 0;
            _exitConfirmOpen = false;
            _exitConfirmYesSelected = false;
            CurrentScreen = AppScreen.Pause;
            return;
        }

        if (key.Key == ConsoleKey.UpArrow)
        {
            MoveBattleSelection(-1);
            return;
        }

        if (key.Key == ConsoleKey.DownArrow)
        {
            MoveBattleSelection(1);
            return;
        }

        if (TryGetDigit(key, out int digitIndex) && digitIndex < BattleActions.Length)
        {
            CombatAction action = BattleActions[digitIndex];

            if (CanUseBattleAction(action))
            {
                _selectedBattleActionIndex = digitIndex;
                ExecuteHeroAction(action);
            }

            return;
        }

        if (IsConfirm(key) && CanUseBattleAction(BattleActions[_selectedBattleActionIndex]))
        {
            ExecuteHeroAction(BattleActions[_selectedBattleActionIndex]);
        }
    }

    private bool CanUseBattleAction(CombatAction action)
    {
        return _combat is not null && _combatEngine.CanUse(_combat, action);
    }

    private void MoveBattleSelection(int delta)
    {
        if (_combat is null)
        {
            return;
        }

        int index = _selectedBattleActionIndex;

        for (int step = 0; step < BattleActions.Length; step++)
        {
            index = (index + delta + BattleActions.Length) % BattleActions.Length;

            if (CanUseBattleAction(BattleActions[index]))
            {
                _selectedBattleActionIndex = index;
                return;
            }
        }
    }

    private void ExecuteHeroAction(CombatAction action)
    {
        if (_combat is null || !CanUseBattleAction(action))
        {
            return;
        }

        _combatEngine.ExecuteHeroAction(_combat, action);

        if (_combat.Status == CombatStatus.Victory)
        {
            HandleVictory();
            return;
        }

        if (_combat.Status == CombatStatus.Defeat)
        {
            HandleDefeat();
            return;
        }

        if (_combat.CurrentActor == CombatParticipant.Enemy && !_combat.IsFinished)
        {
            _combatEngine.ExecuteEnemyTurn(_combat);
        }

        if (_combat.Status == CombatStatus.Defeat)
        {
            HandleDefeat();
            return;
        }

        if (_combat.Status == CombatStatus.Victory)
        {
            HandleVictory();
            return;
        }

        _selectedBattleActionIndex = 0;
        CurrentScreen = AppScreen.Battle;
    }

    private void HandleVictory()
    {
        if (_hero is null || _encounter is null)
        {
            throw new InvalidOperationException("Бой не начат.");
        }

        int previousLevel = _hero.Level;
        LevelUpResult levelUp = _progression.ApplyVictory(_hero, _encounter.XpReward);
        _defeatedWaves = _wave;
        _reward = new RewardSummary(_wave, _encounter.XpReward, previousLevel, levelUp, _wave + 1);
        _selectedRewardIndex = 0;
        CurrentScreen = AppScreen.Reward;
    }

    private void HandleDefeat()
    {
        _selectedDefeatIndex = 0;
        CurrentScreen = AppScreen.Defeat;
    }

    private void HandleRewardKey(ConsoleKeyInfo key)
    {
        int count = RewardScreen.Items.Count;

        if (key.Key == ConsoleKey.UpArrow)
        {
            _selectedRewardIndex = (_selectedRewardIndex - 1 + count) % count;
            return;
        }

        if (key.Key == ConsoleKey.DownArrow)
        {
            _selectedRewardIndex = (_selectedRewardIndex + 1) % count;
            return;
        }

        if (TryGetDigit(key, out int digitIndex) && digitIndex < count)
        {
            _selectedRewardIndex = digitIndex;
            ActivateRewardItem();
            return;
        }

        if (IsConfirm(key))
        {
            ActivateRewardItem();
        }
    }

    private void ActivateRewardItem()
    {
        switch (_selectedRewardIndex)
        {
            case 0:
                if (_reward is not null)
                {
                    BeginBattle(_reward.NextWave);
                }

                break;
            case 1:
                ShowPlaceholder(
                    "Сохранить в слот",
                    Stage7Message,
                    AppScreen.Reward,
                    "Enter / Esc — назад к награде");
                break;
            case 2:
                EndRunAndReturnToMenu();
                break;
        }
    }

    private void HandleDefeatKey(ConsoleKeyInfo key)
    {
        int count = DefeatScreen.Items.Count;

        if (key.Key == ConsoleKey.UpArrow)
        {
            _selectedDefeatIndex = (_selectedDefeatIndex - 1 + count) % count;
            return;
        }

        if (key.Key == ConsoleKey.DownArrow)
        {
            _selectedDefeatIndex = (_selectedDefeatIndex + 1) % count;
            return;
        }

        if (TryGetDigit(key, out int digitIndex) && digitIndex < count)
        {
            _selectedDefeatIndex = digitIndex;
            ActivateDefeatItem();
            return;
        }

        if (IsConfirm(key))
        {
            ActivateDefeatItem();
        }
    }

    private void ActivateDefeatItem()
    {
        switch (_selectedDefeatIndex)
        {
            case 0:
                RetryBattle();
                break;
            case 1:
                ShowPlaceholder(
                    "Загрузить слот",
                    Stage7Message,
                    AppScreen.Defeat,
                    "Enter / Esc — назад к поражению");
                break;
            case 2:
                ResetRun();
                SelectedClassIndex = 0;
                CurrentScreen = AppScreen.ClassSelect;
                break;
            case 3:
                ShouldQuit = true;
                break;
        }
    }

    private void HandlePauseKey(ConsoleKeyInfo key)
    {
        if (_exitConfirmOpen)
        {
            HandleConfirmKey(key);
            return;
        }

        int count = PauseScreen.Items.Count;

        if (key.Key == ConsoleKey.Escape)
        {
            CurrentScreen = AppScreen.Battle;
            return;
        }

        if (key.Key == ConsoleKey.UpArrow)
        {
            _selectedPauseIndex = (_selectedPauseIndex - 1 + count) % count;
            return;
        }

        if (key.Key == ConsoleKey.DownArrow)
        {
            _selectedPauseIndex = (_selectedPauseIndex + 1) % count;
            return;
        }

        if (TryGetDigit(key, out int digitIndex) && digitIndex < count)
        {
            _selectedPauseIndex = digitIndex;
            ActivatePauseItem();
            return;
        }

        if (IsConfirm(key))
        {
            ActivatePauseItem();
        }
    }

    private void HandleConfirmKey(ConsoleKeyInfo key)
    {
        if (key.Key == ConsoleKey.Escape)
        {
            _exitConfirmOpen = false;
            return;
        }

        if (key.Key == ConsoleKey.LeftArrow
            || key.Key == ConsoleKey.RightArrow
            || key.Key == ConsoleKey.UpArrow
            || key.Key == ConsoleKey.DownArrow)
        {
            _exitConfirmYesSelected = !_exitConfirmYesSelected;
            return;
        }

        if (IsConfirm(key))
        {
            bool confirmed = _exitConfirmYesSelected;
            _exitConfirmOpen = false;

            if (confirmed)
            {
                EndRunAndReturnToMenu();
            }
        }
    }

    private void ActivatePauseItem()
    {
        switch (_selectedPauseIndex)
        {
            case 0:
                CurrentScreen = AppScreen.Battle;
                break;
            case 1:
                _exitConfirmOpen = true;
                _exitConfirmYesSelected = false;
                break;
            case 2:
                ShouldQuit = true;
                break;
        }
    }

    private void EndRunAndReturnToMenu()
    {
        ResetRun();
        SelectedMenuIndex = 0;
        CurrentScreen = AppScreen.MainMenu;
    }

    private void ResetRun()
    {
        _hero = null;
        _wave = 0;
        _defeatedWaves = 0;
        _encounter = null;
        _combat = null;
        _battleStartSnapshot = null;
        _reward = null;
        _selectedBattleActionIndex = 0;
        _selectedRewardIndex = 0;
        _selectedDefeatIndex = 0;
        _selectedPauseIndex = 0;
        _exitConfirmOpen = false;
        _exitConfirmYesSelected = false;
    }

    private void ShowPlaceholder(string title, string message, AppScreen returnScreen, string hint)
    {
        _placeholderTitle = title;
        _placeholderMessage = message;
        _placeholderReturnScreen = returnScreen;
        _placeholderHint = hint;
        CurrentScreen = AppScreen.Placeholder;
    }

    private sealed record HeroState(
        int Level,
        int Xp,
        int XpToNext,
        StatBlock Stats,
        int Hp,
        int Mp,
        int ManaPotions);

    private sealed record BattleSnapshot(int Wave, int Seed, HeroState Hero);

    private sealed record RewardSummary(
        int Wave,
        int XpReward,
        int PreviousLevel,
        LevelUpResult LevelUp,
        int NextWave);
}
