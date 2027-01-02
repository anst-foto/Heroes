using Heroes.Cli.App;
using Heroes.Core.Models;

namespace Heroes.Cli.Tests;

public class BattleFlowTests
{
    [Fact]
    public void Battle_Start_RendersPanelsLogAndActions()
    {
        GameController controller = CreateController();
        StartBattle(controller);

        string text = RenderText(controller);

        Assert.Equal(AppScreen.Battle, controller.CurrentScreen);
        Assert.Contains("Герой", text);
        Assert.Contains("Воин, ур. 1", text);
        Assert.Contains("40 / 40", text);
        Assert.Contains("8 / 8", text);
        Assert.Contains("Зелья маны: 2", text);
        Assert.Contains("Враг: Скелет · волна 1", text);
        Assert.Contains("15 / 15", text);
        Assert.Contains("Скорость 3", text);
        Assert.Contains("Лог боя", text);
        Assert.Contains("Ход героя — выберите действие", text);
        Assert.Contains("▸ [1] Атака", text);
        Assert.Contains("[2] Навык «Тяжёлый удар» (2 MP)", text);
        Assert.Contains("[3] Зелье маны (2) — MP полны", text);
        Assert.Contains("Esc — пауза", text);
        Assert.Contains("Ctrl+C — выход", text);
    }

    [Fact]
    public void Battle_Navigation_SkipsUnavailableActionsAndIgnoresUnavailableDigits()
    {
        GameController controller = CreateController();
        StartBattle(controller);

        controller.HandleKey(TestKeys.Down);
        string text = RenderText(controller);
        Assert.Contains("▸ [2] Навык «Тяжёлый удар» (2 MP)", text);
        Assert.DoesNotContain("▸ [1] Атака", text);

        controller.HandleKey(TestKeys.Down);
        text = RenderText(controller);
        Assert.Contains("▸ [1] Атака", text);

        controller.HandleKey(TestKeys.Digit('3'));
        Assert.Empty(controller.CurrentCombat!.Log);
        Assert.Equal(AppScreen.Battle, controller.CurrentScreen);

        controller.HandleKey(TestKeys.Digit('2'));
        Assert.Equal(2, controller.CurrentCombat!.Log.Count);
        Assert.Equal(AppScreen.Battle, controller.CurrentScreen);

        text = RenderText(controller);
        Assert.Contains("2 / 15", text);
        Assert.Contains("6 / 8", text);
        Assert.Contains("38 / 40", text);
        Assert.Contains("▸ [1] Атака", text);
    }

    [Fact]
    public void Battle_Attack_ExecutesHeroActionThenEnemyTurn()
    {
        GameController controller = CreateController();
        StartBattle(controller);

        controller.HandleKey(TestKeys.Digit('1'));

        Assert.Equal(2, controller.CurrentCombat!.Log.Count);
        Assert.Equal(AppScreen.Battle, controller.CurrentScreen);

        string text = RenderText(controller);
        Assert.Contains("Воин атакует: Скелет получает 8 урона. HP врага: 7/15.", text);
        Assert.Contains("Скелет атакует: Воин получает 2 урона. HP героя: 38/40.", text);
        Assert.Contains("7 / 15", text);
        Assert.Contains("38 / 40", text);
    }

    [Fact]
    public void Battle_Log_ShowsOnlyLastConfiguredEntriesButKeepsFullHistory()
    {
        GameController controller = CreateController(
            TestBalance.CreateWithSkeleton(
                new StatBlock(1000, 0, 1, 0, 1),
                battleLogLines: 2));
        StartBattle(controller);

        controller.HandleKey(TestKeys.Digit('1'));
        controller.HandleKey(TestKeys.Digit('1'));
        controller.HandleKey(TestKeys.Digit('1'));

        Assert.Equal(6, controller.CurrentCombat!.Log.Count);

        string text = RenderText(controller);
        Assert.Contains("HP врага: 970/1000", text);
        Assert.Contains("HP героя: 34/40", text);
        Assert.DoesNotContain("HP врага: 990/1000", text);
        Assert.DoesNotContain("HP врага: 980/1000", text);
    }

    [Fact]
    public void Battle_ManaPotion_UnavailableWhenFullAndRestoresManaAfterSkill()
    {
        GameController controller = CreateController(
            TestBalance.CreateWithSkeleton(new StatBlock(1000, 0, 1, 0, 1)));
        StartBattle(controller);

        Assert.Contains("[3] Зелье маны (2) — MP полны", RenderText(controller));

        controller.HandleKey(TestKeys.Digit('2'));
        Assert.Equal(2, controller.CurrentCombat!.Log.Count);

        string text = RenderText(controller);
        Assert.Contains("[3] Зелье маны (2)", text);
        Assert.DoesNotContain("MP полны", text);

        controller.HandleKey(TestKeys.Down);
        controller.HandleKey(TestKeys.Down);
        Assert.Contains("▸ [3] Зелье маны (2)", RenderText(controller));

        controller.HandleKey(TestKeys.Digit('3'));

        Assert.Equal(4, controller.CurrentCombat!.Log.Count);
        Assert.Equal(1, controller.CurrentCombat.Hero.ManaPotions);
        Assert.Equal(8, controller.CurrentCombat.Hero.Mp);

        text = RenderText(controller);
        Assert.Contains("Зелья маны: 1", text);
        Assert.Contains("8 / 8", text);
        Assert.Contains("[3] Зелье маны (1) — MP полны", text);
    }

    [Fact]
    public void Battle_ManaPotion_UnavailableWithoutStock()
    {
        GameController controller = CreateController(
            TestBalance.CreateWithSkeleton(
                new StatBlock(1000, 0, 1, 0, 1),
                startingStock: 0));
        StartBattle(controller);

        string text = RenderText(controller);
        Assert.Contains("[3] Зелье маны (0) — нет зелий", text);

        controller.HandleKey(TestKeys.Digit('3'));

        Assert.Empty(controller.CurrentCombat!.Log);
    }

    [Fact]
    public void Battle_Skill_UnavailableWhenManaInsufficient()
    {
        GameController controller = CreateController(
            TestBalance.CreateWithSkeleton(new StatBlock(1000, 0, 1, 0, 1)));
        StartBattle(controller);

        for (int i = 0; i < 4; i++)
        {
            controller.HandleKey(TestKeys.Digit('2'));
        }

        Assert.Equal(8, controller.CurrentCombat!.Log.Count);
        Assert.Equal(0, controller.CurrentCombat.Hero.Mp);

        string text = RenderText(controller);
        Assert.Contains("[2] Навык «Тяжёлый удар» (2 MP) — мало MP", text);

        controller.HandleKey(TestKeys.Digit('2'));
        Assert.Equal(8, controller.CurrentCombat.Log.Count);

        controller.HandleKey(TestKeys.Down);
        Assert.Contains("▸ [3] Зелье маны (2)", RenderText(controller));
    }

    [Fact]
    public void Battle_Escape_OpensPauseAndResumes()
    {
        GameController controller = CreateController();
        StartBattle(controller);

        controller.HandleKey(TestKeys.Escape);

        Assert.Equal(AppScreen.Pause, controller.CurrentScreen);
        string text = RenderText(controller);
        Assert.Contains("ПАУЗА", text);
        Assert.Contains("▸ 1. Продолжить", text);
        Assert.Contains("2. В главное меню", text);
        Assert.Contains("3. Выход", text);

        controller.HandleKey(TestKeys.Digit('1'));

        Assert.Equal(AppScreen.Battle, controller.CurrentScreen);
        Assert.Empty(controller.CurrentCombat!.Log);
        Assert.Contains("▸ [1] Атака", RenderText(controller));
    }

    [Fact]
    public void Pause_Exit_Quits()
    {
        GameController controller = CreateController();
        StartBattle(controller);
        controller.HandleKey(TestKeys.Escape);

        controller.HandleKey(TestKeys.Digit('3'));

        Assert.True(controller.ShouldQuit);
    }

    [Fact]
    public void Pause_ReturnToMainMenu_RequiresConfirmation()
    {
        GameController controller = CreateController();
        StartBattle(controller);
        controller.HandleKey(TestKeys.Escape);

        controller.HandleKey(TestKeys.Down);
        Assert.Contains("▸ 2. В главное меню", RenderText(controller));

        controller.HandleKey(TestKeys.Enter);
        Assert.Equal(AppScreen.Pause, controller.CurrentScreen);
        string text = RenderText(controller);
        Assert.Contains("В главное меню?", text);
        Assert.Contains("Ход текущего боя не сохранится.", text);
        Assert.Contains("▸ Нет", text);
        Assert.Contains("  Да", text);

        controller.HandleKey(TestKeys.Enter);
        Assert.Equal(AppScreen.Pause, controller.CurrentScreen);
        Assert.DoesNotContain("В главное меню?", RenderText(controller));

        controller.HandleKey(TestKeys.Enter);
        Assert.Contains("В главное меню?", RenderText(controller));
        controller.HandleKey(TestKeys.Escape);
        Assert.Equal(AppScreen.Pause, controller.CurrentScreen);
        Assert.DoesNotContain("В главное меню?", RenderText(controller));

        controller.HandleKey(TestKeys.Enter);
        controller.HandleKey(TestKeys.Right);
        Assert.Contains("▸ Да", RenderText(controller));

        controller.HandleKey(TestKeys.Enter);

        Assert.Equal(AppScreen.MainMenu, controller.CurrentScreen);
        Assert.Null(controller.CurrentCombat);
        Assert.Equal(0, controller.CurrentWave);
        Assert.Equal(0, controller.SelectedMenuIndex);
        Assert.Contains("ГЕРОИ", RenderText(controller));
    }

    [Fact]
    public void Battle_EnemyFirst_AttacksBeforeHeroTurn()
    {
        GameController controller = CreateController(
            TestBalance.CreateWithSkeleton(new StatBlock(15, 0, 4, 2, 10)));
        StartBattle(controller);

        Assert.Single(controller.CurrentCombat!.Log);
        Assert.Equal(CombatParticipant.Hero, controller.CurrentCombat.CurrentActor);
        Assert.Equal(38, controller.CurrentCombat.Hero.Hp);

        string text = RenderText(controller);
        Assert.Contains("Скелет атакует: Воин получает 2 урона. HP героя: 38/40.", text);
        Assert.Contains("38 / 40", text);
        Assert.Contains("▸ [1] Атака", text);
    }

    [Fact]
    public void Battle_Victory_ShowsRewardWithLevelUpAndNewRecord()
    {
        GameController controller = CreateController();
        StartBattle(controller);

        controller.HandleKey(TestKeys.Digit('1'));
        controller.HandleKey(TestKeys.Digit('1'));

        Assert.Equal(AppScreen.Reward, controller.CurrentScreen);
        string text = RenderText(controller);
        Assert.Contains("ПОБЕДА", text);
        Assert.Contains("Волна 1 пройдена", text);
        Assert.Contains("Получено опыта: 10 (всего: 0/15)", text);
        Assert.Contains("Повышение уровня: 1 → 2", text);
        Assert.Contains("Ур. 2: HP +5, MP +1, Атака +2, Защита +1, Скорость +1", text);
        Assert.Contains("HP и MP восстановлены, зелья маны: 3.", text);
        Assert.Contains("Следующая волна: 2", text);
        Assert.Contains("▸ 1. В следующий бой", text);
        Assert.Contains("2. Сохранить в слот", text);
        Assert.Contains("3. В главное меню", text);
        Assert.Contains("Рекорд: 1 волн (Воин) — Новый рекорд!", text);

        Hero hero = controller.CurrentCombat!.Hero;
        Assert.Equal(2, hero.Level);
        Assert.Equal(0, hero.Xp);
        Assert.Equal(15, hero.XpToNext);
        Assert.Equal(45, hero.MaxHp);
        Assert.Equal(45, hero.Hp);
        Assert.Equal(9, hero.MaxMp);
        Assert.Equal(9, hero.Mp);
        Assert.Equal(3, hero.ManaPotions);
    }

    [Fact]
    public void Reward_WithoutLevelUp_OmitsLevelUpInfo()
    {
        GameController controller = CreateController(
            TestBalance.CreateWithSkeleton(
                new StatBlock(15, 0, 4, 2, 3),
                skeletonBaseXp: 5,
                skeletonXpPerWave: 0));
        StartBattle(controller);

        controller.HandleKey(TestKeys.Digit('1'));
        controller.HandleKey(TestKeys.Digit('1'));

        Assert.Equal(AppScreen.Reward, controller.CurrentScreen);
        string text = RenderText(controller);
        Assert.Contains("Получено опыта: 5 (всего: 5/10)", text);
        Assert.DoesNotContain("Повышение уровня", text);
        Assert.Contains("Следующая волна: 2", text);
        Assert.Equal(1, controller.CurrentCombat!.Hero.Level);
    }

    [Fact]
    public void Reward_NextBattle_StartsNextWaveWithRestoredHero()
    {
        GameController controller = CreateController();
        StartBattle(controller);
        controller.HandleKey(TestKeys.Digit('1'));
        controller.HandleKey(TestKeys.Digit('1'));
        Assert.Equal(AppScreen.Reward, controller.CurrentScreen);

        controller.HandleKey(TestKeys.Enter);

        Assert.Equal(AppScreen.Battle, controller.CurrentScreen);
        Assert.Equal(2, controller.CurrentWave);
        string text = RenderText(controller);
        Assert.Contains("Воин, ур. 2", text);
        Assert.Contains("Враг: Скелет · волна 2", text);
        Assert.Contains("45 / 45", text);
        Assert.Contains("9 / 9", text);
        Assert.Contains("Зелья маны: 3", text);
        Assert.Contains("▸ [1] Атака", text);
    }

    [Fact]
    public void Reward_SaveItem_OpensManualSlotsAndEscapeReturnsToReward()
    {
        GameController controller = CreateController();
        WinFirstWave(controller);

        controller.HandleKey(TestKeys.Digit('2'));

        Assert.Equal(AppScreen.Slots, controller.CurrentScreen);
        string text = RenderText(controller);
        Assert.Contains("СОХРАНИТЬ В СЛОТ", text);
        Assert.Contains("Слот 1", text);
        Assert.Contains("Пусто", text);

        controller.HandleKey(TestKeys.Escape);

        Assert.Equal(AppScreen.Reward, controller.CurrentScreen);
        text = RenderText(controller);
        Assert.Contains("ПОБЕДА", text);
        Assert.Contains("Следующая волна: 2", text);
        Assert.Contains("▸ 2. Сохранить в слот", text);
    }

    [Fact]
    public void Reward_MainMenu_EndsRun()
    {
        GameController controller = CreateController();
        WinFirstWave(controller);

        controller.HandleKey(TestKeys.Digit('3'));

        Assert.Equal(AppScreen.MainMenu, controller.CurrentScreen);
        Assert.Null(controller.CurrentCombat);
        Assert.Equal(0, controller.CurrentWave);
        Assert.Equal(0, controller.SelectedMenuIndex);
        Assert.Contains("ГЕРОИ", RenderText(controller));
    }

    [Fact]
    public void Battle_Defeat_ShowsSummaryAndRetryRestoresStartState()
    {
        GameController controller = CreateController(
            TestBalance.CreateWithSkeleton(new StatBlock(100, 0, 100, 0, 1)));
        StartBattle(controller);

        controller.HandleKey(TestKeys.Digit('1'));

        Assert.Equal(AppScreen.Defeat, controller.CurrentScreen);
        string text = RenderText(controller);
        Assert.Contains("ПОРАЖЕНИЕ", text);
        Assert.Contains("Класс: Воин", text);
        Assert.Contains("Уровень: 1", text);
        Assert.Contains("Пройдено волн: 0", text);
        Assert.Contains("▸ 1. Повторить бой", text);
        Assert.Contains("2. Загрузить слот", text);
        Assert.Contains("3. Новая игра", text);
        Assert.Contains("4. Выход", text);
        Assert.Equal(0, controller.CurrentCombat!.Hero.Hp);

        controller.HandleKey(TestKeys.Digit('1'));

        Assert.Equal(AppScreen.Battle, controller.CurrentScreen);
        Assert.Equal(1, controller.CurrentWave);
        Hero hero = controller.CurrentCombat!.Hero;
        Assert.Equal(40, hero.Hp);
        Assert.Equal(8, hero.Mp);
        Assert.Equal(2, hero.ManaPotions);
        Assert.Equal(1, hero.Level);
        Assert.Equal(100, controller.CurrentCombat.Enemy.MaxHp);
        Assert.Equal(100, controller.CurrentCombat.Enemy.Hp);
        Assert.Empty(controller.CurrentCombat.Log);

        text = RenderText(controller);
        Assert.Contains("Враг: Скелет · волна 1", text);
        Assert.Contains("40 / 40", text);
        Assert.Contains("100 / 100", text);
        Assert.Contains("Зелья маны: 2", text);
    }

    [Fact]
    public void Battle_Defeat_AfterWonWave_ShowsDefeatedWavesCount()
    {
        GameController controller = CreateController(
            TestBalance.CreateWithSkeleton(
                new StatBlock(5, 0, 1, 0, 1),
                new EnemyStatGrowth(100, 100, 0, 0),
                skeletonBaseXp: 5,
                skeletonXpPerWave: 0));
        StartBattle(controller);

        controller.HandleKey(TestKeys.Digit('1'));
        Assert.Equal(AppScreen.Reward, controller.CurrentScreen);

        controller.HandleKey(TestKeys.Digit('1'));
        Assert.Equal(AppScreen.Battle, controller.CurrentScreen);
        Assert.Equal(2, controller.CurrentWave);

        controller.HandleKey(TestKeys.Digit('1'));

        Assert.Equal(AppScreen.Defeat, controller.CurrentScreen);
        string text = RenderText(controller);
        Assert.Contains("Пройдено волн: 1", text);
        Assert.Contains("Уровень: 1", text);
    }

    [Fact]
    public void Battle_Defeat_OnEnemyFirstTurn_ShowsDefeatScreen()
    {
        GameController controller = CreateController(
            TestBalance.CreateWithSkeleton(new StatBlock(100, 0, 100, 0, 10)));

        controller.HandleKey(TestKeys.Digit('1'));
        controller.HandleKey(TestKeys.Enter);

        Assert.Equal(AppScreen.Defeat, controller.CurrentScreen);
        Assert.Contains("ПОРАЖЕНИЕ", RenderText(controller));
    }

    [Fact]
    public void Defeat_LoadItem_OpensSlotsAndEscapeReturnsToDefeat()
    {
        GameController controller = CreateDefeatedController();

        controller.HandleKey(TestKeys.Digit('2'));

        Assert.Equal(AppScreen.Slots, controller.CurrentScreen);
        string text = RenderText(controller);
        Assert.Contains("ЗАГРУЗИТЬ СОХРАНЕНИЕ", text);
        Assert.Contains("Автослот «до боя»", text);
        Assert.Contains("Слот 1", text);
        Assert.Contains("Пусто", text);

        controller.HandleKey(TestKeys.Escape);

        Assert.Equal(AppScreen.Defeat, controller.CurrentScreen);
        Assert.Contains("ПОРАЖЕНИЕ", RenderText(controller));
    }

    [Fact]
    public void Defeat_NewGame_RequiresOverwriteConfirmationAndStartsWaveOne()
    {
        GameController controller = CreateDefeatedController();

        controller.HandleKey(TestKeys.Digit('3'));
        Assert.Equal(AppScreen.Defeat, controller.CurrentScreen);
        string text = RenderText(controller);
        Assert.Contains("Начать новую игру?", text);
        Assert.Contains("Автосохранения текущего забега будут", text);

        controller.HandleKey(TestKeys.Enter);
        Assert.Equal(AppScreen.Defeat, controller.CurrentScreen);
        Assert.DoesNotContain("Начать новую игру?", RenderText(controller));

        controller.HandleKey(TestKeys.Digit('3'));
        controller.HandleKey(TestKeys.Right);
        controller.HandleKey(TestKeys.Enter);

        Assert.Equal(AppScreen.ClassSelect, controller.CurrentScreen);
        Assert.Equal(0, controller.SelectedClassIndex);
        Assert.Contains("ВЫБОР КЛАССА", RenderText(controller));

        controller.HandleKey(TestKeys.Digit('2'));

        Assert.Equal(AppScreen.Battle, controller.CurrentScreen);
        Assert.Equal(1, controller.CurrentWave);
        Assert.Contains("Маг, ур. 1", RenderText(controller));
    }

    [Fact]
    public void Defeat_Exit_Quits()
    {
        GameController controller = CreateDefeatedController();

        controller.HandleKey(TestKeys.Digit('4'));

        Assert.True(controller.ShouldQuit);
    }

    private static GameController CreateController(
        Heroes.Core.Balance.BalanceConfig? balance = null)
    {
        return TestGame.CreateController(balance);
    }

    private static GameController CreateDefeatedController()
    {
        GameController controller = CreateController(
            TestBalance.CreateWithSkeleton(new StatBlock(100, 0, 100, 0, 1)));
        StartBattle(controller);
        controller.HandleKey(TestKeys.Digit('1'));
        Assert.Equal(AppScreen.Defeat, controller.CurrentScreen);

        return controller;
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
