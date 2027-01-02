using Heroes.Core.Balance;
using Heroes.Core.Combat;
using Heroes.Core.Models;

namespace Heroes.Core.Tests;

public class CombatEngineTests
{
    [Fact]
    public void Start_HeroFaster_HeroActsFirst()
    {
        BalanceConfig balance = CombatTestData.CreateBalance();
        CombatEngine engine = new(balance);
        Hero hero = CombatTestData.CreateHero(balance, HeroClassId.Warrior);
        Enemy enemy = CombatTestData.CreateEnemy(speed: 4);

        CombatState state = engine.Start(hero, enemy);

        Assert.Equal(CombatParticipant.Hero, state.CurrentActor);
        Assert.Equal(CombatStatus.InProgress, state.Status);
        Assert.False(state.IsFinished);
        Assert.Empty(state.Log);
    }

    [Fact]
    public void Start_EnemyFaster_EnemyActsFirst()
    {
        BalanceConfig balance = CombatTestData.CreateBalance();
        CombatEngine engine = new(balance);
        Hero hero = CombatTestData.CreateHero(balance, HeroClassId.Priest);
        Enemy enemy = CombatTestData.CreateEnemy(speed: 6);

        CombatState state = engine.Start(hero, enemy);

        Assert.Equal(CombatParticipant.Enemy, state.CurrentActor);
        Assert.False(engine.CanUse(state, CombatAction.Attack));
        Assert.Empty(engine.GetAvailableHeroActions(state));
    }

    [Fact]
    public void Start_EqualSpeed_HeroActsFirst()
    {
        BalanceConfig balance = CombatTestData.CreateBalance();
        CombatEngine engine = new(balance);
        Hero hero = CombatTestData.CreateHero(balance, HeroClassId.Warrior);
        Enemy enemy = CombatTestData.CreateEnemy(speed: 5);

        CombatState state = engine.Start(hero, enemy);

        Assert.Equal(CombatParticipant.Hero, state.CurrentActor);
    }

    [Fact]
    public void NoExtraTurns_TurnPassesToOtherParticipantRegardlessOfSpeedGap()
    {
        BalanceConfig balance = CombatTestData.CreateBalance();
        CombatEngine engine = new(balance);
        Hero hero = CombatTestData.CreateHero(balance, HeroClassId.Warrior);
        hero.Stats = hero.Stats with { Speed = 100 };
        Enemy enemy = CombatTestData.CreateEnemy(speed: 1);
        CombatState state = engine.Start(hero, enemy);

        Assert.Equal(CombatParticipant.Hero, state.CurrentActor);

        engine.ExecuteHeroAction(state, CombatAction.Attack);
        Assert.Equal(CombatParticipant.Enemy, state.CurrentActor);

        engine.ExecuteEnemyTurn(state);
        Assert.Equal(CombatParticipant.Hero, state.CurrentActor);
    }

    [Fact]
    public void GetAvailableHeroActions_ReturnsOnlyActionsThatCanBeUsed()
    {
        BalanceConfig balance = CombatTestData.CreateBalance();
        CombatEngine engine = new(balance);

        Hero allActionsHero = CombatTestData.CreateHero(balance, HeroClassId.Warrior, manaPotions: 2);
        allActionsHero.Mp = 5;
        CombatState allActionsState = engine.Start(allActionsHero, CombatTestData.CreateEnemy(speed: 1));
        Assert.Equal(
            new[] { CombatAction.Attack, CombatAction.Skill, CombatAction.ManaPotion },
            engine.GetAvailableHeroActions(allActionsState));

        CombatState noPotionState = engine.Start(
            CombatTestData.CreateHero(balance, HeroClassId.Warrior, manaPotions: 0),
            CombatTestData.CreateEnemy(speed: 1));
        Assert.Equal(
            new[] { CombatAction.Attack, CombatAction.Skill },
            engine.GetAvailableHeroActions(noPotionState));

        Hero lowManaHero = CombatTestData.CreateHero(balance, HeroClassId.Warrior, manaPotions: 2);
        lowManaHero.Mp = 1;
        CombatState lowManaState = engine.Start(lowManaHero, CombatTestData.CreateEnemy(speed: 1));
        Assert.Equal(
            new[] { CombatAction.Attack, CombatAction.ManaPotion },
            engine.GetAvailableHeroActions(lowManaState));

        Hero lowManaNoPotionsHero = CombatTestData.CreateHero(balance, HeroClassId.Warrior, manaPotions: 0);
        lowManaNoPotionsHero.Mp = 1;
        CombatState lowManaNoPotionsState = engine.Start(lowManaNoPotionsHero, CombatTestData.CreateEnemy(speed: 1));
        Assert.Equal(
            new[] { CombatAction.Attack },
            engine.GetAvailableHeroActions(lowManaNoPotionsState));
    }

    [Fact]
    public void ExecuteHeroAction_Attack_DealsDamageUpdatesEnemyAndPassesTurn()
    {
        BalanceConfig balance = CombatTestData.CreateBalance();
        CombatEngine engine = new(balance);
        Hero hero = CombatTestData.CreateHero(balance, HeroClassId.Warrior);
        Enemy enemy = CombatTestData.CreateEnemy(hp: 30, defense: 3, speed: 4);
        CombatState state = engine.Start(hero, enemy);

        ActionResult result = engine.ExecuteHeroAction(state, CombatAction.Attack);

        Assert.False(result.IsCombatFinished);
        Assert.Equal(CombatStatus.InProgress, result.Status);
        Assert.Equal(23, enemy.Hp);
        Assert.Equal(CombatParticipant.Enemy, state.CurrentActor);

        CombatLogEntry entry = Assert.Single(result.Entries);
        Assert.Same(entry, Assert.Single(state.Log));
        Assert.Equal(CombatParticipant.Hero, entry.Actor);
        Assert.Equal(CombatAction.Attack, entry.Action);
        Assert.Equal(7, entry.Damage);
        Assert.Equal(0, entry.Healing);
        Assert.Equal(0, entry.ManaSpent);
        Assert.Equal(0, entry.ManaRestored);
        Assert.Equal(40, entry.HeroHpAfter);
        Assert.Equal(8, entry.HeroMpAfter);
        Assert.Equal(23, entry.EnemyHpAfter);
        Assert.Equal(2, entry.ManaPotionsAfter);
        Assert.Contains("Воин", entry.Description);
        Assert.Contains("Волк получает 7 урона", entry.Description);
        Assert.Contains("23/30", entry.Description);
    }

    [Fact]
    public void ExecuteEnemyTurn_AttacksHeroAndPassesTurnToHero()
    {
        BalanceConfig balance = CombatTestData.CreateBalance();
        CombatEngine engine = new(balance);
        Hero hero = CombatTestData.CreateHero(balance, HeroClassId.Warrior);
        Enemy enemy = CombatTestData.CreateEnemy(speed: 6);
        CombatState state = engine.Start(hero, enemy);

        Assert.Equal(CombatParticipant.Enemy, state.CurrentActor);

        ActionResult result = engine.ExecuteEnemyTurn(state);

        Assert.False(result.IsCombatFinished);
        Assert.Equal(37, hero.Hp);
        Assert.Equal(CombatParticipant.Hero, state.CurrentActor);

        CombatLogEntry entry = Assert.Single(result.Entries);
        Assert.Equal(CombatParticipant.Enemy, entry.Actor);
        Assert.Equal(CombatAction.Attack, entry.Action);
        Assert.Equal(3, entry.Damage);
        Assert.Equal(37, entry.HeroHpAfter);
        Assert.Equal(30, entry.EnemyHpAfter);
        Assert.Contains("37/40", entry.Description);
    }

    [Fact]
    public void ExecuteHeroAction_WhenEnemyTurn_ThrowsAndChangesNothing()
    {
        BalanceConfig balance = CombatTestData.CreateBalance();
        CombatEngine engine = new(balance);
        Hero hero = CombatTestData.CreateHero(balance, HeroClassId.Priest);
        Enemy enemy = CombatTestData.CreateEnemy(speed: 6);
        CombatState state = engine.Start(hero, enemy);

        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(
            () => engine.ExecuteHeroAction(state, CombatAction.Attack));

        Assert.Contains("ход врага", exception.Message);
        Assert.Empty(state.Log);
        Assert.Equal(30, enemy.Hp);
        Assert.Equal(30, hero.Hp);
        Assert.Equal(CombatParticipant.Enemy, state.CurrentActor);
    }

    [Fact]
    public void ExecuteEnemyTurn_WhenHeroTurn_ThrowsAndChangesNothing()
    {
        BalanceConfig balance = CombatTestData.CreateBalance();
        CombatEngine engine = new(balance);
        Hero hero = CombatTestData.CreateHero(balance, HeroClassId.Warrior);
        Enemy enemy = CombatTestData.CreateEnemy(speed: 4);
        CombatState state = engine.Start(hero, enemy);

        Assert.Throws<InvalidOperationException>(() => engine.ExecuteEnemyTurn(state));

        Assert.Empty(state.Log);
        Assert.Equal(40, hero.Hp);
        Assert.Equal(CombatParticipant.Hero, state.CurrentActor);
    }

    [Fact]
    public void HeroAction_KillsEnemy_SetsVictoryAndStopsCombat()
    {
        BalanceConfig balance = CombatTestData.CreateBalance();
        CombatEngine engine = new(balance);
        Hero hero = CombatTestData.CreateHero(balance, HeroClassId.Warrior);
        Enemy enemy = CombatTestData.CreateEnemy(hp: 5, defense: 3, speed: 4);
        CombatState state = engine.Start(hero, enemy);

        ActionResult result = engine.ExecuteHeroAction(state, CombatAction.Attack);

        Assert.True(result.IsCombatFinished);
        Assert.Equal(CombatStatus.Victory, result.Status);
        Assert.Equal(CombatStatus.Victory, state.Status);
        Assert.True(state.IsFinished);
        Assert.Equal(0, enemy.Hp);
        Assert.Empty(engine.GetAvailableHeroActions(state));
        Assert.False(engine.CanHeroAct(state));

        Assert.Throws<InvalidOperationException>(() => engine.ExecuteHeroAction(state, CombatAction.Attack));
        Assert.Throws<InvalidOperationException>(() => engine.ExecuteEnemyTurn(state));
        Assert.Single(state.Log);
    }

    [Fact]
    public void EnemyTurn_KillsHero_SetsDefeatAndStopsCombat()
    {
        BalanceConfig balance = CombatTestData.CreateBalance();
        CombatEngine engine = new(balance);
        Hero hero = CombatTestData.CreateHero(balance, HeroClassId.Warrior);
        hero.Hp = 2;
        Enemy enemy = CombatTestData.CreateEnemy(speed: 6);
        CombatState state = engine.Start(hero, enemy);

        ActionResult result = engine.ExecuteEnemyTurn(state);

        Assert.True(result.IsCombatFinished);
        Assert.Equal(CombatStatus.Defeat, result.Status);
        Assert.True(state.IsFinished);
        Assert.Equal(0, hero.Hp);
        Assert.Equal(0, Assert.Single(result.Entries).HeroHpAfter);

        Assert.Throws<InvalidOperationException>(() => engine.ExecuteHeroAction(state, CombatAction.Attack));
        Assert.Throws<InvalidOperationException>(() => engine.ExecuteEnemyTurn(state));
    }

    [Fact]
    public void Log_RecordsEveryActionInOrderWithSnapshots()
    {
        BalanceConfig balance = CombatTestData.CreateBalance();
        CombatEngine engine = new(balance);
        Hero hero = CombatTestData.CreateHero(balance, HeroClassId.Warrior, manaPotions: 2);
        Enemy enemy = CombatTestData.CreateEnemy(speed: 4);
        CombatState state = engine.Start(hero, enemy);

        ActionResult attack = engine.ExecuteHeroAction(state, CombatAction.Attack);
        ActionResult enemyAttack = engine.ExecuteEnemyTurn(state);
        ActionResult skill = engine.ExecuteHeroAction(state, CombatAction.Skill);
        ActionResult enemyAttack2 = engine.ExecuteEnemyTurn(state);
        ActionResult potion = engine.ExecuteHeroAction(state, CombatAction.ManaPotion);

        Assert.Equal(5, state.Log.Count);
        Assert.Equal(
            new[]
            {
                CombatParticipant.Hero,
                CombatParticipant.Enemy,
                CombatParticipant.Hero,
                CombatParticipant.Enemy,
                CombatParticipant.Hero
            },
            state.Log.Select(e => e.Actor));
        Assert.Equal(
            new[]
            {
                CombatAction.Attack,
                CombatAction.Attack,
                CombatAction.Skill,
                CombatAction.Attack,
                CombatAction.ManaPotion
            },
            state.Log.Select(e => e.Action));
        Assert.Equal(new[] { 23, 23, 11, 11, 11 }, state.Log.Select(e => e.EnemyHpAfter));
        Assert.Equal(new[] { 40, 37, 37, 34, 34 }, state.Log.Select(e => e.HeroHpAfter));
        Assert.Equal(new[] { 8, 8, 6, 6, 8 }, state.Log.Select(e => e.HeroMpAfter));
        Assert.Equal(new[] { 2, 2, 2, 2, 1 }, state.Log.Select(e => e.ManaPotionsAfter));

        Assert.Same(attack.Entries.Single(), state.Log[0]);
        Assert.Same(enemyAttack.Entries.Single(), state.Log[1]);
        Assert.Same(skill.Entries.Single(), state.Log[2]);
        Assert.Same(enemyAttack2.Entries.Single(), state.Log[3]);
        Assert.Same(potion.Entries.Single(), state.Log[4]);
    }

    [Fact]
    public void Combat_WithSameSetupAndActions_ProducesSameLog()
    {
        BalanceConfig balance = CombatTestData.CreateBalance();
        CombatEngine engine = new(balance);

        List<CombatLogEntry> Run()
        {
            Hero hero = CombatTestData.CreateHero(balance, HeroClassId.Warrior, manaPotions: 1);
            Enemy enemy = CombatTestData.CreateEnemy(speed: 4);
            CombatState state = engine.Start(hero, enemy);

            engine.ExecuteHeroAction(state, CombatAction.Attack);
            engine.ExecuteEnemyTurn(state);
            engine.ExecuteHeroAction(state, CombatAction.Skill);

            return [.. state.Log];
        }

        Assert.Equal(Run(), Run());
    }
}
