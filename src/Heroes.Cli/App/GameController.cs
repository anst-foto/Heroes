using Heroes.Cli.Screens;
using Heroes.Cli.Tui;
using Heroes.Core.Arena;
using Heroes.Core.Balance;
using Heroes.Core.Combat;
using Heroes.Core.Models;
using Heroes.Core.Progression;
using Heroes.Core.Saving;

namespace Heroes.Cli.App;

/// <summary>
/// Навигация и игровой цикл TUI: меню, выбор класса, бой, пауза, награда, поражение, сохранения и рекорды.
/// </summary>
public sealed class GameController
{
    private const string DefaultMessageHint = "Enter / Esc — назад";

    private static readonly CombatAction[] BattleActions =
    [
        CombatAction.Attack,
        CombatAction.Skill,
        CombatAction.ManaPotion
    ];

    private static readonly SaveSlot[] LoadSlotOrder =
    [
        SaveSlot.AutoPreBattle,
        SaveSlot.AutoPostBattle,
        SaveSlot.Manual1,
        SaveSlot.Manual2,
        SaveSlot.Manual3
    ];

    private static readonly SaveSlot[] SaveSlotOrder =
    [
        SaveSlot.Manual1,
        SaveSlot.Manual2,
        SaveSlot.Manual3
    ];

    private readonly BalanceConfig _balance;
    private readonly IReadOnlyList<HeroClassDefinition> _classes;
    private readonly CombatEngine _combatEngine;
    private readonly ProgressionService _progression;
    private readonly ArenaService _arena;
    private readonly SaveRepository _saveRepository;
    private readonly SaveService _saveService;
    private readonly RecordService _recordService;
    private readonly Func<int> _nextSeed;
    private readonly Func<DateTimeOffset> _utcNow;

    private AppScreen _messageReturnScreen = AppScreen.MainMenu;
    private string _messageTitle = string.Empty;
    private string _messageText = string.Empty;
    private string _messageHint = DefaultMessageHint;

    private Hero? _hero;
    private int _wave;
    private int _defeatedWaves;
    private BattleEncounter? _encounter;
    private CombatState? _combat;
    private BattleSnapshot? _battleStartSnapshot;
    private RewardSummary? _reward;

    private SlotScreenMode _slotsMode;
    private AppScreen _slotsReturnScreen = AppScreen.MainMenu;
    private List<SlotInfo> _slots = [];
    private int _selectedSlotIndex = -1;
    private BestRecord? _recordsBest;

    private bool _confirmOpen;
    private bool _confirmYesSelected;
    private string _confirmTitle = string.Empty;
    private string _confirmMessage = string.Empty;
    private Action? _confirmAction;

    private int _selectedBattleActionIndex;
    private int _selectedRewardIndex;
    private int _selectedDefeatIndex;
    private int _selectedPauseIndex;

    public GameController(
        BalanceConfig balance,
        SaveRepository saveRepository,
        RecordService recordService,
        Func<int>? nextSeed = null,
        Func<DateTimeOffset>? utcNow = null)
    {
        ArgumentNullException.ThrowIfNull(balance);
        ArgumentNullException.ThrowIfNull(saveRepository);
        ArgumentNullException.ThrowIfNull(recordService);

        _balance = balance;
        _classes = HeroClassCatalog.All(balance);
        _combatEngine = new CombatEngine(balance);
        _progression = new ProgressionService(balance);
        _arena = new ArenaService(balance);
        _saveRepository = saveRepository;
        _saveService = new SaveService(balance);
        _recordService = recordService;
        _nextSeed = nextSeed ?? (() => Random.Shared.Next());
        _utcNow = utcNow ?? (() => DateTimeOffset.UtcNow);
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

        if (_confirmOpen)
        {
            HandleConfirmKey(key);
            return;
        }

        switch (CurrentScreen)
        {
            case AppScreen.MainMenu:
                HandleMainMenuKey(key);
                break;
            case AppScreen.Message:
                if (IsConfirm(key) || key.Key == ConsoleKey.Escape)
                {
                    CurrentScreen = _messageReturnScreen;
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
            case AppScreen.Slots:
                HandleSlotsKey(key);
                break;
            case AppScreen.Records:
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
        Canvas canvas = CurrentScreen switch
        {
            AppScreen.MainMenu => MainMenuScreen.Render(width, height, SelectedMenuIndex, IsContinueAvailable),
            AppScreen.Message => MessageScreen.Render(width, height, _messageTitle, _messageText, _messageHint),
            AppScreen.ClassSelect => ClassSelectScreen.Render(width, height, SelectedClassIndex, _classes),
            AppScreen.Battle => RenderBattle(width, height),
            AppScreen.Pause => RenderPause(width, height),
            AppScreen.Reward => RenderReward(width, height),
            AppScreen.Defeat => RenderDefeat(width, height),
            AppScreen.Slots => SlotsScreen.Render(width, height, _slotsMode, _slots, _selectedSlotIndex),
            AppScreen.Records => RecordsScreen.Render(width, height, _recordsBest),
            _ => throw new InvalidOperationException("Неизвестный экран.")
        };

        if (_confirmOpen)
        {
            ConfirmDialogScreen.Draw(canvas, _confirmTitle, _confirmMessage, _confirmYesSelected);
        }

        return canvas;
    }

    private bool IsContinueAvailable => _saveRepository.Exists(SaveSlot.AutoPostBattle);

    private bool HasAnyAutoSave =>
        _saveRepository.Exists(SaveSlot.AutoPreBattle) || _saveRepository.Exists(SaveSlot.AutoPostBattle);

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

    private static bool IsStorageException(Exception ex)
    {
        return ex is IOException or UnauthorizedAccessException;
    }

    private static string GetMessageHint(AppScreen returnScreen)
    {
        return returnScreen switch
        {
            AppScreen.MainMenu => "Enter / Esc — назад в меню",
            AppScreen.Slots => "Enter / Esc — назад к списку слотов",
            AppScreen.Reward => "Enter / Esc — назад к награде",
            AppScreen.Defeat => "Enter / Esc — назад к поражению",
            _ => "Enter / Esc — продолжить"
        };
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

    private static bool IsSlotSelectable(SlotScreenMode mode, SlotInfo info)
    {
        return mode == SlotScreenMode.Save || info.HasData;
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

        if (!_confirmOpen)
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
            _reward.BestRecord,
            _reward.IsNewRecord,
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

    private void OpenConfirm(string title, string message, Action onConfirm)
    {
        _confirmOpen = true;
        _confirmYesSelected = false;
        _confirmTitle = title;
        _confirmMessage = message;
        _confirmAction = onConfirm;
    }

    private void CloseConfirm()
    {
        _confirmOpen = false;
        _confirmYesSelected = false;
        _confirmAction = null;
    }

    private void HandleConfirmKey(ConsoleKeyInfo key)
    {
        if (key.Key == ConsoleKey.Escape)
        {
            CloseConfirm();
            return;
        }

        if (key.Key == ConsoleKey.LeftArrow
            || key.Key == ConsoleKey.RightArrow
            || key.Key == ConsoleKey.UpArrow
            || key.Key == ConsoleKey.DownArrow)
        {
            _confirmYesSelected = !_confirmYesSelected;
            return;
        }

        if (IsConfirm(key))
        {
            bool confirmed = _confirmYesSelected;
            Action? action = _confirmAction;
            CloseConfirm();

            if (confirmed)
            {
                action?.Invoke();
            }
        }
    }

    private void ShowMessage(string title, string message, AppScreen returnScreen, string? hint = null)
    {
        _messageTitle = title;
        _messageText = message;
        _messageReturnScreen = returnScreen;
        _messageHint = hint ?? GetMessageHint(returnScreen);
        CurrentScreen = AppScreen.Message;
    }

    private bool IsMainMenuItemEnabled(int index)
    {
        return index != 1 || IsContinueAvailable;
    }

    private void HandleMainMenuKey(ConsoleKeyInfo key)
    {
        int count = MainMenuScreen.Items.Count;

        if (key.Key == ConsoleKey.UpArrow)
        {
            MoveMainMenuSelection(-1);
            return;
        }

        if (key.Key == ConsoleKey.DownArrow)
        {
            MoveMainMenuSelection(1);
            return;
        }

        if (TryGetDigit(key, out int digitIndex) && digitIndex < count && IsMainMenuItemEnabled(digitIndex))
        {
            SelectedMenuIndex = digitIndex;
            ActivateMenuItem();
            return;
        }

        if (IsConfirm(key) && IsMainMenuItemEnabled(SelectedMenuIndex))
        {
            ActivateMenuItem();
        }
    }

    private void MoveMainMenuSelection(int delta)
    {
        int count = MainMenuScreen.Items.Count;
        int index = SelectedMenuIndex;

        for (int step = 0; step < count; step++)
        {
            index = (index + delta + count) % count;

            if (IsMainMenuItemEnabled(index))
            {
                SelectedMenuIndex = index;
                return;
            }
        }
    }

    private void ActivateMenuItem()
    {
        switch (SelectedMenuIndex)
        {
            case 0:
                RequestNewGame();
                break;
            case 1:
                ContinueFromAutoSave();
                break;
            case 2:
                OpenSlots(SlotScreenMode.Load, AppScreen.MainMenu);
                break;
            case 3:
                OpenRecords();
                break;
            case 4:
                ShouldQuit = true;
                break;
        }
    }

    private void RequestNewGame()
    {
        if (HasAnyAutoSave)
        {
            OpenConfirm(
                "Начать новую игру?",
                "Автосохранения текущего забега будут перезаписаны.",
                StartClassSelection);
            return;
        }

        StartClassSelection();
    }

    private void StartClassSelection()
    {
        ResetRun();
        SelectedClassIndex = 0;
        CurrentScreen = AppScreen.ClassSelect;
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
        List<string> errors = [];

        try
        {
            _saveRepository.Delete(SaveSlot.AutoPostBattle);
        }
        catch (Exception ex) when (IsStorageException(ex))
        {
            errors.Add($"Не удалось очистить автосохранение: {ex.Message}");
        }

        string? battleError = BeginBattle(1);

        if (battleError is not null)
        {
            errors.Add(battleError);
        }

        if (errors.Count > 0)
        {
            ShowMessage("Не удалось записать автосохранение", string.Join(" ", errors), CurrentScreen);
        }
    }

    private string? BeginBattle(int wave)
    {
        if (_hero is null)
        {
            throw new InvalidOperationException("Герой не создан.");
        }

        int seed = _nextSeed();
        BattleEncounter encounter = _arena.CreateEncounter(wave, seed);
        return BeginEncounter(wave, encounter);
    }

    private string? BeginEncounter(int wave, BattleEncounter encounter)
    {
        if (_hero is null)
        {
            throw new InvalidOperationException("Герой не создан.");
        }

        _wave = wave;
        _encounter = encounter;
        _battleStartSnapshot = new BattleSnapshot(wave, encounter.EnemyTypeId, encounter.RngSeed, CaptureHeroState(_hero));
        string? saveError = TryWriteAutoPreBattle(_utcNow());
        StartCombat(encounter);
        return saveError;
    }

    private void RetryBattle()
    {
        if (_hero is null || _battleStartSnapshot is null)
        {
            return;
        }

        RestoreHeroState(_hero, _battleStartSnapshot.Hero);
        BattleEncounter encounter = _arena.CreateEncounter(
            _battleStartSnapshot.Wave,
            _battleStartSnapshot.EnemyTypeId,
            _battleStartSnapshot.Seed);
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

    private string? TryWrite(SaveSlot slot, SaveData data, string description)
    {
        try
        {
            _saveRepository.Write(slot, data);
            return null;
        }
        catch (Exception ex) when (IsStorageException(ex))
        {
            return $"Не удалось записать {description}: {ex.Message}";
        }
    }

    private string? TryWriteAutoPreBattle(DateTimeOffset savedAtUtc)
    {
        if (_hero is null || _encounter is null)
        {
            return null;
        }

        SaveData data = _saveService.CreatePreBattleData(_hero, _wave, _defeatedWaves, _encounter, savedAtUtc);
        return TryWrite(SaveSlot.AutoPreBattle, data, "автосохранение «до боя»");
    }

    private string? TryWriteAutoPostBattle(int nextWave, DateTimeOffset savedAtUtc)
    {
        if (_hero is null)
        {
            return null;
        }

        SaveData data = _saveService.CreatePostBattleData(_hero, nextWave, _defeatedWaves, savedAtUtc);
        return TryWrite(SaveSlot.AutoPostBattle, data, "автосохранение «после боя»");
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
        int nextWave = _wave + 1;
        DateTimeOffset now = _utcNow();
        RecordUpdateResult recordResult = _recordService.UpdateIfBest(_defeatedWaves, _hero.Class.Id, now);
        _reward = new RewardSummary(
            _wave,
            _encounter.XpReward,
            previousLevel,
            levelUp,
            nextWave,
            recordResult.Best,
            recordResult.IsNewRecord);
        _selectedRewardIndex = 0;
        string? autoSaveError = TryWriteAutoPostBattle(nextWave, now);
        CurrentScreen = AppScreen.Reward;
        List<string> errors = [];

        if (recordResult.Error is not null)
        {
            errors.Add(recordResult.Error);
        }

        if (autoSaveError is not null)
        {
            errors.Add(autoSaveError);
        }

        if (errors.Count > 0)
        {
            ShowMessage("Ошибка сохранения", string.Join(" ", errors), AppScreen.Reward);
        }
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
                    string? error = BeginBattle(_reward.NextWave);

                    if (error is not null)
                    {
                        ShowMessage("Не удалось записать автосохранение", error, CurrentScreen);
                    }
                }

                break;
            case 1:
                OpenSlots(SlotScreenMode.Save, AppScreen.Reward);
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
                OpenSlots(SlotScreenMode.Load, AppScreen.Defeat);
                break;
            case 2:
                RequestNewGame();
                break;
            case 3:
                ShouldQuit = true;
                break;
        }
    }

    private void HandlePauseKey(ConsoleKeyInfo key)
    {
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

    private void ActivatePauseItem()
    {
        switch (_selectedPauseIndex)
        {
            case 0:
                CurrentScreen = AppScreen.Battle;
                break;
            case 1:
                OpenConfirm("В главное меню?", "Ход текущего боя не сохранится.", EndRunAndReturnToMenu);
                break;
            case 2:
                ShouldQuit = true;
                break;
        }
    }

    private void OpenSlots(SlotScreenMode mode, AppScreen returnScreen)
    {
        _slotsMode = mode;
        _slotsReturnScreen = returnScreen;
        _slots = LoadSlotInfos(mode);
        _selectedSlotIndex = FindFirstSelectableSlotIndex(mode, _slots);
        CurrentScreen = AppScreen.Slots;
    }

    private List<SlotInfo> LoadSlotInfos(SlotScreenMode mode)
    {
        SaveSlot[] order = mode == SlotScreenMode.Save ? SaveSlotOrder : LoadSlotOrder;
        List<SlotInfo> slots = [];

        foreach (SaveSlot slot in order)
        {
            slots.Add(_saveRepository.ReadSlot(slot));
        }

        return slots;
    }

    private static int FindFirstSelectableSlotIndex(SlotScreenMode mode, IReadOnlyList<SlotInfo> slots)
    {
        for (int i = 0; i < slots.Count; i++)
        {
            if (IsSlotSelectable(mode, slots[i]))
            {
                return i;
            }
        }

        return -1;
    }

    private void HandleSlotsKey(ConsoleKeyInfo key)
    {
        int count = _slots.Count;

        if (key.Key == ConsoleKey.Escape)
        {
            CurrentScreen = _slotsReturnScreen;
            return;
        }

        if (key.Key == ConsoleKey.UpArrow)
        {
            MoveSlotSelection(-1);
            return;
        }

        if (key.Key == ConsoleKey.DownArrow)
        {
            MoveSlotSelection(1);
            return;
        }

        if (TryGetDigit(key, out int digitIndex) && digitIndex < count
            && IsSlotSelectable(_slotsMode, _slots[digitIndex]))
        {
            _selectedSlotIndex = digitIndex;
            ActivateSlot();
            return;
        }

        if (IsConfirm(key)
            && _selectedSlotIndex >= 0
            && _selectedSlotIndex < count
            && IsSlotSelectable(_slotsMode, _slots[_selectedSlotIndex]))
        {
            ActivateSlot();
        }
    }

    private void MoveSlotSelection(int delta)
    {
        if (_slots.Count == 0)
        {
            return;
        }

        if (_selectedSlotIndex < 0)
        {
            for (int i = 0; i < _slots.Count; i++)
            {
                int index = delta > 0 ? i : _slots.Count - 1 - i;

                if (IsSlotSelectable(_slotsMode, _slots[index]))
                {
                    _selectedSlotIndex = index;
                    return;
                }
            }

            return;
        }

        int current = _selectedSlotIndex;

        for (int step = 0; step < _slots.Count; step++)
        {
            current = (current + delta + _slots.Count) % _slots.Count;

            if (IsSlotSelectable(_slotsMode, _slots[current]))
            {
                _selectedSlotIndex = current;
                return;
            }
        }
    }

    private void ActivateSlot()
    {
        if (_selectedSlotIndex < 0 || _selectedSlotIndex >= _slots.Count)
        {
            return;
        }

        SlotInfo info = _slots[_selectedSlotIndex];

        if (_slotsMode == SlotScreenMode.Save)
        {
            if (info.IsEmpty)
            {
                SaveToSlot(info.Slot);
            }
            else
            {
                OpenConfirm(
                    $"Перезаписать {SlotsScreen.SlotTitle(info.Slot)}?",
                    "Сохранение в этом слоте будет заменено.",
                    () => SaveToSlot(info.Slot));
            }

            return;
        }

        if (!info.HasData)
        {
            return;
        }

        if (_hero is not null)
        {
            OpenConfirm(
                "Загрузить сохранение?",
                "Текущий забег будет потерян.",
                () => LoadSlotData(info.Data!, AppScreen.Slots));
        }
        else
        {
            LoadSlotData(info.Data!, AppScreen.Slots);
        }
    }

    private void SaveToSlot(SaveSlot slot)
    {
        if (_hero is null || _reward is null)
        {
            return;
        }

        DateTimeOffset now = _utcNow();
        SaveData data = _saveService.CreatePostBattleData(_hero, _reward.NextWave, _defeatedWaves, now);

        try
        {
            _saveRepository.Write(slot, data);
        }
        catch (Exception ex) when (IsStorageException(ex))
        {
            ShowMessage(
                "Не удалось записать файл",
                $"Не удалось сохранить в {SlotsScreen.SlotTitle(slot)}: {ex.Message}",
                AppScreen.Slots);
            return;
        }

        ShowMessage(
            "Сохранение записано",
            $"{SlotsScreen.SlotTitle(slot)}: {HeroClassCatalog.GetName(_hero.Class.Id)}, ур. {_hero.Level}, волна {data.Run.Wave}.",
            AppScreen.Reward);
    }

    private void ContinueFromAutoSave()
    {
        if (!IsContinueAvailable)
        {
            return;
        }

        SlotInfo slot = _saveRepository.ReadSlot(SaveSlot.AutoPostBattle);

        if (!slot.HasData)
        {
            ShowMessage(
                "Не удалось загрузить сохранение",
                slot.Error ?? "Файл автосохранения недоступен.",
                AppScreen.MainMenu);
            return;
        }

        LoadSlotData(slot.Data!, AppScreen.MainMenu);
    }

    private void LoadSlotData(SaveData data, AppScreen errorReturnScreen)
    {
        Hero hero;
        BattleEncounter? savedEncounter;

        try
        {
            hero = _saveService.RestoreHero(data);
            savedEncounter = _saveService.RestoreEncounter(data);
        }
        catch (Exception ex) when (ex is InvalidOperationException or ArgumentException)
        {
            ShowMessage("Сохранение повреждено", ex.Message, errorReturnScreen);
            return;
        }

        _hero = hero;
        _wave = data.Run.Wave;
        _defeatedWaves = data.Run.DefeatedWaves;
        _reward = null;
        _combat = null;
        _encounter = null;
        _battleStartSnapshot = null;
        DateTimeOffset now = _utcNow();
        BattleEncounter encounter = savedEncounter ?? _arena.CreateEncounter(_wave, _nextSeed());
        _encounter = encounter;
        _battleStartSnapshot = new BattleSnapshot(_wave, encounter.EnemyTypeId, encounter.RngSeed, CaptureHeroState(_hero));
        List<string> autoErrors = [];
        string? preError = TryWriteAutoPreBattle(now);

        if (preError is not null)
        {
            autoErrors.Add(preError);
        }

        SaveData postData = _saveService.CreatePostBattleData(_hero, _wave, _defeatedWaves, now);
        string? postError = TryWrite(SaveSlot.AutoPostBattle, postData, "автосохранение «после боя»");

        if (postError is not null)
        {
            autoErrors.Add(postError);
        }

        StartCombat(encounter);

        if (autoErrors.Count > 0)
        {
            ShowMessage("Не удалось записать автосохранение", string.Join(" ", autoErrors), CurrentScreen);
        }
    }

    private void OpenRecords()
    {
        RecordReadResult result = _recordService.ReadBest();

        if (result.Error is not null)
        {
            ShowMessage("Рекорды недоступны", result.Error, AppScreen.MainMenu);
            return;
        }

        _recordsBest = result.Best;
        CurrentScreen = AppScreen.Records;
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
        _slots = [];
        _selectedSlotIndex = -1;
        _selectedBattleActionIndex = 0;
        _selectedRewardIndex = 0;
        _selectedDefeatIndex = 0;
        _selectedPauseIndex = 0;
    }

    private sealed record HeroState(
        int Level,
        int Xp,
        int XpToNext,
        StatBlock Stats,
        int Hp,
        int Mp,
        int ManaPotions);

    private sealed record BattleSnapshot(
        int Wave,
        EnemyTypeId EnemyTypeId,
        int Seed,
        HeroState Hero);

    private sealed record RewardSummary(
        int Wave,
        int XpReward,
        int PreviousLevel,
        LevelUpResult LevelUp,
        int NextWave,
        BestRecord? BestRecord,
        bool IsNewRecord);
}
