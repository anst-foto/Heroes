using Heroes.Cli.App;
using Heroes.Core.Models;
using Heroes.Core.Saving;

namespace Heroes.Cli.Tests;

public class SaveFlowTests
{
    [Fact]
    public void NewGame_WritesAutosaves_AndVictoryUpdatesRecordAndPostBattle()
    {
        string root = TestGame.CreateTempDirectory();
        SaveRepository repository = TestGame.CreateSaveRepository(root);
        GameController controller = TestGame.CreateController(dataDirectory: root);

        StartBattle(controller);

        Assert.True(repository.Exists(SaveSlot.AutoPreBattle));
        Assert.False(repository.Exists(SaveSlot.AutoPostBattle));
        SlotInfo pre = repository.ReadSlot(SaveSlot.AutoPreBattle);
        Assert.True(pre.HasData);
        Assert.Equal(1, pre.Data!.Run.Wave);
        Assert.Equal(0, pre.Data.Run.DefeatedWaves);
        Assert.Equal(EnemyTypeId.Skeleton, pre.Data.Battle!.EnemyTypeId);
        Assert.Equal(42, pre.Data.Battle.RngSeed);
        Assert.Equal(TestGame.FixedNow, pre.Data.SavedAtUtc);

        controller.HandleKey(TestKeys.Digit('1'));
        controller.HandleKey(TestKeys.Digit('1'));

        Assert.Equal(AppScreen.Reward, controller.CurrentScreen);
        Assert.Contains("Рекорд: 1 волн (Воин) — Новый рекорд!", RenderText(controller));
        Assert.True(repository.Exists(SaveSlot.AutoPostBattle));
        SlotInfo post = repository.ReadSlot(SaveSlot.AutoPostBattle);
        Assert.True(post.HasData);
        Assert.Equal(2, post.Data!.Run.Wave);
        Assert.Equal(1, post.Data.Run.DefeatedWaves);
        Assert.Equal(2, post.Data.Run.Level);
        Assert.Null(post.Data.Battle);

        RecordReadResult record = TestGame.CreateRecordService(root).ReadBest();
        Assert.Null(record.Error);
        Assert.Equal(1, record.Best!.DefeatedWaves);
        Assert.Equal(HeroClassId.Warrior, record.Best.ClassId);
    }

    [Fact]
    public void Continue_LoadsPostBattleAndStartsNextWave()
    {
        string root = TestGame.CreateTempDirectory();
        GameController first = TestGame.CreateController(dataDirectory: root);
        WinFirstWave(first);
        first.HandleKey(TestKeys.Digit('3'));

        GameController second = TestGame.CreateController(dataDirectory: root);
        Assert.DoesNotContain("нет сохранения", RenderText(second));

        second.HandleKey(TestKeys.Down);
        Assert.Equal(1, second.SelectedMenuIndex);
        Assert.Contains("▸ 2. Продолжить", RenderText(second));

        second.HandleKey(TestKeys.Enter);

        Assert.Equal(AppScreen.Battle, second.CurrentScreen);
        Assert.Equal(2, second.CurrentWave);
        string text = RenderText(second);
        Assert.Contains("Воин, ур. 2", text);
        Assert.Contains("волна 2", text);

        SlotInfo pre = TestGame.CreateSaveRepository(root).ReadSlot(SaveSlot.AutoPreBattle);
        Assert.True(pre.HasData);
        Assert.Equal(2, pre.Data!.Run.Wave);
        Assert.Equal(1, pre.Data.Run.DefeatedWaves);
    }

    [Fact]
    public void SaveToEmptySlot_ShowsMessageAndWritesState()
    {
        string root = TestGame.CreateTempDirectory();
        SaveRepository repository = TestGame.CreateSaveRepository(root);
        GameController controller = TestGame.CreateController(dataDirectory: root);
        WinFirstWave(controller);

        controller.HandleKey(TestKeys.Digit('2'));

        Assert.Equal(AppScreen.Slots, controller.CurrentScreen);
        Assert.Contains("СОХРАНИТЬ В СЛОТ", RenderText(controller));

        controller.HandleKey(TestKeys.Digit('1'));

        Assert.Equal(AppScreen.Message, controller.CurrentScreen);
        string text = RenderText(controller);
        Assert.Contains("Сохранение записано", text);
        Assert.Contains("Слот 1: Воин, ур. 2, волна 2.", text);
        Assert.True(repository.Exists(SaveSlot.Manual1));
        SlotInfo saved = repository.ReadSlot(SaveSlot.Manual1);
        Assert.True(saved.HasData);
        Assert.Equal(2, saved.Data!.Run.Wave);
        Assert.Equal(1, saved.Data.Run.DefeatedWaves);
        Assert.Equal(2, saved.Data.Run.Level);
        Assert.Null(saved.Data.Battle);
        Assert.Equal(TestGame.FixedNow, saved.Data.SavedAtUtc);

        controller.HandleKey(TestKeys.Enter);

        Assert.Equal(AppScreen.Reward, controller.CurrentScreen);
    }

    [Fact]
    public void SaveToOccupiedSlot_RequiresOverwriteConfirmation()
    {
        string root = TestGame.CreateTempDirectory();
        SaveRepository repository = TestGame.CreateSaveRepository(root);
        GameController controller = TestGame.CreateController(dataDirectory: root);
        WinFirstWave(controller);
        controller.HandleKey(TestKeys.Digit('2'));
        controller.HandleKey(TestKeys.Digit('1'));
        controller.HandleKey(TestKeys.Enter);

        controller.HandleKey(TestKeys.Digit('1'));
        controller.HandleKey(TestKeys.Digit('1'));
        controller.HandleKey(TestKeys.Digit('1'));
        controller.HandleKey(TestKeys.Digit('2'));

        Assert.Equal(AppScreen.Slots, controller.CurrentScreen);
        Assert.Contains("Воин, ур. 2", RenderText(controller));

        controller.HandleKey(TestKeys.Digit('1'));
        Assert.Equal(AppScreen.Slots, controller.CurrentScreen);
        Assert.Contains("Перезаписать Слот 1?", RenderText(controller));

        controller.HandleKey(TestKeys.Enter);
        Assert.Equal(AppScreen.Slots, controller.CurrentScreen);
        Assert.DoesNotContain("Перезаписать", RenderText(controller));

        controller.HandleKey(TestKeys.Digit('1'));
        controller.HandleKey(TestKeys.Right);
        controller.HandleKey(TestKeys.Enter);

        Assert.Equal(AppScreen.Message, controller.CurrentScreen);
        Assert.Contains("Сохранение записано", RenderText(controller));
        SlotInfo saved = repository.ReadSlot(SaveSlot.Manual1);
        Assert.True(saved.HasData);
        Assert.Equal(3, saved.Data!.Run.Wave);
        Assert.Equal(2, saved.Data.Run.DefeatedWaves);
        Assert.Equal(3, saved.Data.Run.Level);
    }

    [Fact]
    public void LoadManualSlot_FromMainMenu_StartsSavedWave()
    {
        string root = TestGame.CreateTempDirectory();
        GameController first = TestGame.CreateController(dataDirectory: root);
        WinFirstWave(first);
        first.HandleKey(TestKeys.Digit('2'));
        first.HandleKey(TestKeys.Digit('1'));
        first.HandleKey(TestKeys.Enter);
        first.HandleKey(TestKeys.Digit('3'));

        GameController second = TestGame.CreateController(dataDirectory: root);
        second.HandleKey(TestKeys.Digit('3'));

        Assert.Equal(AppScreen.Slots, second.CurrentScreen);
        Assert.Contains("Слот 1", RenderText(second));
        Assert.Contains("Воин, ур. 2", RenderText(second));

        second.HandleKey(TestKeys.Digit('3'));

        Assert.Equal(AppScreen.Battle, second.CurrentScreen);
        Assert.Equal(2, second.CurrentWave);
        Assert.Contains("Воин, ур. 2", RenderText(second));
    }

    [Fact]
    public void LoadFromDefeat_RequiresConfirmationBeforeReplacingActiveRun()
    {
        string root = TestGame.CreateTempDirectory();
        SaveRepository repository = TestGame.CreateSaveRepository(root);
        GameController first = TestGame.CreateController(dataDirectory: root);
        WinFirstWave(first);
        first.HandleKey(TestKeys.Digit('2'));
        first.HandleKey(TestKeys.Digit('1'));
        first.HandleKey(TestKeys.Enter);
        repository.Delete(SaveSlot.AutoPreBattle);
        repository.Delete(SaveSlot.AutoPostBattle);

        GameController second = TestGame.CreateController(
            TestBalance.CreateWithSkeleton(new StatBlock(100, 0, 100, 0, 1)),
            dataDirectory: root);
        StartBattle(second);
        second.HandleKey(TestKeys.Digit('1'));
        Assert.Equal(AppScreen.Defeat, second.CurrentScreen);

        second.HandleKey(TestKeys.Digit('2'));
        second.HandleKey(TestKeys.Digit('3'));

        Assert.Equal(AppScreen.Slots, second.CurrentScreen);
        Assert.Contains("Загрузить сохранение?", RenderText(second));
        second.HandleKey(TestKeys.Enter);
        Assert.Equal(AppScreen.Slots, second.CurrentScreen);
        Assert.DoesNotContain("Загрузить сохранение?", RenderText(second));

        second.HandleKey(TestKeys.Digit('3'));
        second.HandleKey(TestKeys.Right);
        second.HandleKey(TestKeys.Enter);

        Assert.Equal(AppScreen.Battle, second.CurrentScreen);
        Assert.Equal(2, second.CurrentWave);
        Assert.Contains("Воин, ур. 2", RenderText(second));
    }

    [Fact]
    public void NewGame_WithExistingAutosave_RequiresConfirmationAndOverwritesAutosaves()
    {
        string root = TestGame.CreateTempDirectory();
        SaveRepository repository = TestGame.CreateSaveRepository(root);
        GameController first = TestGame.CreateController(dataDirectory: root);
        WinFirstWave(first);
        first.HandleKey(TestKeys.Digit('3'));

        GameController second = TestGame.CreateController(dataDirectory: root);
        second.HandleKey(TestKeys.Digit('1'));

        Assert.Equal(AppScreen.MainMenu, second.CurrentScreen);
        Assert.Contains("Начать новую игру?", RenderText(second));
        second.HandleKey(TestKeys.Enter);
        Assert.Equal(AppScreen.MainMenu, second.CurrentScreen);
        Assert.True(repository.Exists(SaveSlot.AutoPostBattle));

        second.HandleKey(TestKeys.Digit('1'));
        second.HandleKey(TestKeys.Right);
        second.HandleKey(TestKeys.Enter);
        Assert.Equal(AppScreen.ClassSelect, second.CurrentScreen);

        second.HandleKey(TestKeys.Digit('1'));

        Assert.Equal(AppScreen.Battle, second.CurrentScreen);
        Assert.Equal(1, second.CurrentWave);
        Assert.False(repository.Exists(SaveSlot.AutoPostBattle));
        SlotInfo pre = repository.ReadSlot(SaveSlot.AutoPreBattle);
        Assert.True(pre.HasData);
        Assert.Equal(1, pre.Data!.Run.Wave);
        Assert.Equal(0, pre.Data.Run.DefeatedWaves);
    }

    [Fact]
    public void Continue_WithCorruptedPostBattle_ShowsErrorAndReturnsToMenu()
    {
        string root = TestGame.CreateTempDirectory();
        SaveRepository repository = TestGame.CreateSaveRepository(root);
        Directory.CreateDirectory(repository.SavesDirectory);
        File.WriteAllText(repository.GetPath(SaveSlot.AutoPostBattle), "{");
        GameController controller = TestGame.CreateController(dataDirectory: root);

        controller.HandleKey(TestKeys.Down);
        controller.HandleKey(TestKeys.Enter);

        Assert.Equal(AppScreen.Message, controller.CurrentScreen);
        string text = RenderText(controller);
        Assert.Contains("Не удалось загрузить сохранение", text);
        Assert.Contains("Сохранение повреждено.", text);

        controller.HandleKey(TestKeys.Enter);

        Assert.Equal(AppScreen.MainMenu, controller.CurrentScreen);
    }

    [Fact]
    public void LoadList_MarksCorruptedSlotUnavailable()
    {
        string root = TestGame.CreateTempDirectory();
        SaveRepository repository = TestGame.CreateSaveRepository(root);
        Directory.CreateDirectory(repository.SavesDirectory);
        File.WriteAllText(repository.GetPath(SaveSlot.Manual1), "{");
        GameController controller = TestGame.CreateController(dataDirectory: root);

        controller.HandleKey(TestKeys.Digit('3'));

        Assert.Equal(AppScreen.Slots, controller.CurrentScreen);
        string text = RenderText(controller);
        Assert.Contains("Недоступно:", text);
        Assert.Contains("Сохранение повреждено.", text);

        controller.HandleKey(TestKeys.Enter);
        controller.HandleKey(TestKeys.Digit('1'));
        Assert.Equal(AppScreen.Slots, controller.CurrentScreen);

        controller.HandleKey(TestKeys.Escape);
        Assert.Equal(AppScreen.MainMenu, controller.CurrentScreen);
    }

    [Fact]
    public void SaveToCorruptedSlot_RequiresConfirmationAndOverwrites()
    {
        string root = TestGame.CreateTempDirectory();
        SaveRepository repository = TestGame.CreateSaveRepository(root);
        GameController controller = TestGame.CreateController(dataDirectory: root);
        WinFirstWave(controller);
        Directory.CreateDirectory(repository.SavesDirectory);
        File.WriteAllText(repository.GetPath(SaveSlot.Manual1), "{");

        controller.HandleKey(TestKeys.Digit('2'));

        Assert.Equal(AppScreen.Slots, controller.CurrentScreen);
        Assert.Contains("Занято (повреждено:", RenderText(controller));

        controller.HandleKey(TestKeys.Digit('1'));
        Assert.Equal(AppScreen.Slots, controller.CurrentScreen);
        Assert.Contains("Перезаписать Слот 1?", RenderText(controller));

        controller.HandleKey(TestKeys.Right);
        controller.HandleKey(TestKeys.Enter);

        Assert.Equal(AppScreen.Message, controller.CurrentScreen);
        Assert.Contains("Сохранение записано", RenderText(controller));
        SlotInfo saved = repository.ReadSlot(SaveSlot.Manual1);
        Assert.True(saved.HasData);
        Assert.Equal(2, saved.Data!.Run.Wave);
    }

    [Fact]
    public void RecordsScreen_ShowsEmptyAndBestRecords_AndHandlesCorruption()
    {
        string root = TestGame.CreateTempDirectory();
        GameController controller = TestGame.CreateController(dataDirectory: root);

        controller.HandleKey(TestKeys.Digit('4'));
        Assert.Equal(AppScreen.Records, controller.CurrentScreen);
        Assert.Contains("Рекордов пока нет.", RenderText(controller));
        controller.HandleKey(TestKeys.Escape);
        Assert.Equal(AppScreen.MainMenu, controller.CurrentScreen);

        WinFirstWave(controller);
        controller.HandleKey(TestKeys.Digit('3'));
        controller.HandleKey(TestKeys.Digit('4'));

        string text = RenderText(controller);
        Assert.Contains("Лучшая пройденная волна: 1", text);
        Assert.Contains("Класс: Воин", text);
        controller.HandleKey(TestKeys.Escape);

        File.WriteAllText(TestGame.CreateRecordRepository(root).RecordsPath, "{");
        controller.HandleKey(TestKeys.Digit('4'));

        Assert.Equal(AppScreen.Message, controller.CurrentScreen);
        Assert.Contains("Рекорды недоступны", RenderText(controller));
        Assert.Contains("Файл рекордов повреждён.", RenderText(controller));
        controller.HandleKey(TestKeys.Enter);
        Assert.Equal(AppScreen.MainMenu, controller.CurrentScreen);
    }

    [Fact]
    public void AutoSaveWriteFailure_ShowsMessageAndGameContinues()
    {
        string root = TestGame.CreateTempDirectory();
        File.WriteAllText(SavePaths.GetSavesDirectory(root), "not a directory");
        GameController controller = TestGame.CreateController(dataDirectory: root);

        controller.HandleKey(TestKeys.Digit('1'));
        controller.HandleKey(TestKeys.Enter);

        Assert.Equal(AppScreen.Message, controller.CurrentScreen);
        Assert.Contains("Не удалось записать автосохранение", RenderText(controller));

        controller.HandleKey(TestKeys.Enter);

        Assert.Equal(AppScreen.Battle, controller.CurrentScreen);
        Assert.Contains("Ход героя", RenderText(controller));
    }

    private static void StartBattle(GameController controller, char classDigit = '1')
    {
        controller.HandleKey(TestKeys.Digit('1'));
        Assert.Equal(AppScreen.ClassSelect, controller.CurrentScreen);
        controller.HandleKey(TestKeys.Digit(classDigit));
        Assert.Equal(AppScreen.Battle, controller.CurrentScreen);
    }

    private static void WinFirstWave(GameController controller)
    {
        StartBattle(controller);
        controller.HandleKey(TestKeys.Digit('1'));
        controller.HandleKey(TestKeys.Digit('1'));
        Assert.Equal(AppScreen.Reward, controller.CurrentScreen);
    }

    private static string RenderText(GameController controller)
    {
        return controller.Render(80, 24).ToPlainText();
    }
}
