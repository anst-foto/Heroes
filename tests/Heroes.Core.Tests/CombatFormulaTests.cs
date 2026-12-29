using Heroes.Core.Balance;
using Heroes.Core.Combat;
using Heroes.Core.Models;

namespace Heroes.Core.Tests;

public class CombatFormulaTests
{
    [Fact]
    public void BasicAttack_UsesAttackFactor()
    {
        BalanceConfig balance = CombatTestData.CreateBalance(attackFactor: 1.5);
        CombatEngine engine = new(balance);
        Hero hero = CombatTestData.CreateHero(balance, HeroClassId.Warrior);
        Enemy enemy = CombatTestData.CreateEnemy(hp: 40, defense: 4, speed: 1);
        CombatState state = engine.Start(hero, enemy);

        ActionResult result = engine.ExecuteHeroAction(state, CombatAction.Attack);

        Assert.Equal(11, Assert.Single(result.Entries).Damage);
        Assert.Equal(29, enemy.Hp);
    }

    [Theory]
    [InlineData(0.9, 7)]
    [InlineData(0.5, 9)]
    [InlineData(0.1, 10)]
    public void BasicAttack_RoundsToNearestInteger_HalfUp(double defenseFactor, int expectedDamage)
    {
        BalanceConfig balance = CombatTestData.CreateBalance(defenseFactor: defenseFactor, minDamage: 0);
        CombatEngine engine = new(balance);
        Hero hero = CombatTestData.CreateHero(balance, HeroClassId.Warrior);
        Enemy enemy = CombatTestData.CreateEnemy(hp: 30, defense: 3, speed: 1);
        CombatState state = engine.Start(hero, enemy);

        ActionResult result = engine.ExecuteHeroAction(state, CombatAction.Attack);

        Assert.Equal(expectedDamage, Assert.Single(result.Entries).Damage);
    }

    [Fact]
    public void BasicAttack_UsesMinDamage_WhenDefenseIsHigh()
    {
        BalanceConfig balance = CombatTestData.CreateBalance(minDamage: 2);
        CombatEngine engine = new(balance);
        Hero hero = CombatTestData.CreateHero(balance, HeroClassId.Warrior);
        Enemy enemy = CombatTestData.CreateEnemy(hp: 30, defense: 100, speed: 1);
        CombatState state = engine.Start(hero, enemy);

        ActionResult result = engine.ExecuteHeroAction(state, CombatAction.Attack);

        Assert.Equal(2, Assert.Single(result.Entries).Damage);
        Assert.Equal(28, enemy.Hp);
    }

    [Fact]
    public void EnemyAttack_UsesMinDamage_WhenHeroDefenseIsHigh()
    {
        BalanceConfig balance = CombatTestData.CreateBalance(minDamage: 2);
        CombatEngine engine = new(balance);
        Hero hero = CombatTestData.CreateHero(balance, HeroClassId.Warrior);
        Enemy enemy = CombatTestData.CreateEnemy(attack: 1, speed: 6);
        CombatState state = engine.Start(hero, enemy);

        ActionResult result = engine.ExecuteEnemyTurn(state);

        Assert.Equal(2, Assert.Single(result.Entries).Damage);
        Assert.Equal(38, hero.Hp);
    }

    [Fact]
    public void DamageSkill_AppliesAttackFactorMultiplierAndDefenseIgnore()
    {
        BalanceConfig balance = CombatTestData.CreateBalance(attackFactor: 2.0);
        CombatEngine engine = new(balance);
        Hero hero = CombatTestData.CreateHero(balance, HeroClassId.Mage);
        Enemy enemy = CombatTestData.CreateEnemy(hp: 30, defense: 4, speed: 1);
        CombatState state = engine.Start(hero, enemy);

        ActionResult result = engine.ExecuteHeroAction(state, CombatAction.Skill);

        // 8 × 2.0 × 1.75 − 4 × 1.0 × (1 − 0.25) = 28 − 3 = 25
        CombatLogEntry entry = Assert.Single(result.Entries);
        Assert.Equal(25, entry.Damage);
        Assert.Equal(3, entry.ManaSpent);
        Assert.Equal(17, hero.Mp);
        Assert.Equal(17, entry.HeroMpAfter);
        Assert.Equal(5, enemy.Hp);
        Assert.Equal(CombatParticipant.Enemy, state.CurrentActor);
        Assert.Contains("Огненный шар", entry.Description);
    }

    [Fact]
    public void DamageSkill_UsesMinDamage_WhenDefenseIsHigh()
    {
        BalanceConfig balance = CombatTestData.CreateBalance(minDamage: 2);
        CombatEngine engine = new(balance);
        Hero hero = CombatTestData.CreateHero(balance, HeroClassId.Mage);
        Enemy enemy = CombatTestData.CreateEnemy(hp: 30, defense: 100, speed: 1);
        CombatState state = engine.Start(hero, enemy);

        ActionResult result = engine.ExecuteHeroAction(state, CombatAction.Skill);

        CombatLogEntry entry = Assert.Single(result.Entries);
        Assert.Equal(2, entry.Damage);
        Assert.Equal(28, enemy.Hp);
        Assert.Equal(17, hero.Mp);
    }

    [Fact]
    public void Skill_IsUnavailable_WhenManaIsNotEnough()
    {
        BalanceConfig balance = CombatTestData.CreateBalance();
        CombatEngine engine = new(balance);
        Hero hero = CombatTestData.CreateHero(balance, HeroClassId.Mage, manaPotions: 0);
        hero.Mp = 2;
        Enemy enemy = CombatTestData.CreateEnemy(speed: 1);
        CombatState state = engine.Start(hero, enemy);

        Assert.False(engine.CanUse(state, CombatAction.Skill));
        Assert.Equal(new[] { CombatAction.Attack }, engine.GetAvailableHeroActions(state));

        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(
            () => engine.ExecuteHeroAction(state, CombatAction.Skill));

        Assert.Contains("Недостаточно MP", exception.Message);
        Assert.Empty(state.Log);
        Assert.Equal(2, hero.Mp);
        Assert.Equal(30, enemy.Hp);
        Assert.Equal(CombatParticipant.Hero, state.CurrentActor);
    }

    [Fact]
    public void HealSkill_RestoresFractionOfMaxHp()
    {
        BalanceConfig balance = CombatTestData.CreateBalance();
        CombatEngine engine = new(balance);
        Hero hero = CombatTestData.CreateHero(balance, HeroClassId.Priest);
        hero.Hp = 10;
        Enemy enemy = CombatTestData.CreateEnemy(speed: 1);
        CombatState state = engine.Start(hero, enemy);

        ActionResult result = engine.ExecuteHeroAction(state, CombatAction.Skill);

        // 30 × 0.3 = 9
        CombatLogEntry entry = Assert.Single(result.Entries);
        Assert.Equal(9, entry.Healing);
        Assert.Equal(0, entry.Damage);
        Assert.Equal(4, entry.ManaSpent);
        Assert.Equal(19, hero.Hp);
        Assert.Equal(14, hero.Mp);
        Assert.Equal(19, entry.HeroHpAfter);
        Assert.Equal(14, entry.HeroMpAfter);
        Assert.Equal(30, entry.EnemyHpAfter);
        Assert.Equal(CombatParticipant.Enemy, state.CurrentActor);
        Assert.Contains("Исцеление", entry.Description);
    }

    [Fact]
    public void HealSkill_DoesNotExceedMaxHp()
    {
        BalanceConfig balance = CombatTestData.CreateBalance();
        CombatEngine engine = new(balance);
        Hero hero = CombatTestData.CreateHero(balance, HeroClassId.Priest);
        hero.Hp = 28;
        Enemy enemy = CombatTestData.CreateEnemy(speed: 1);
        CombatState state = engine.Start(hero, enemy);

        ActionResult result = engine.ExecuteHeroAction(state, CombatAction.Skill);

        CombatLogEntry entry = Assert.Single(result.Entries);
        Assert.Equal(2, entry.Healing);
        Assert.Equal(30, hero.Hp);
        Assert.Equal(14, hero.Mp);
    }

    [Fact]
    public void HealSkill_RoundsToNearestInteger()
    {
        BalanceConfig balance = CombatTestData.CreateBalance();
        CombatEngine engine = new(balance);
        HeroClassDefinition customClass = CombatTestData.CreateCustomClass(
            hpMax: 25,
            mpMax: 18,
            attack: 5,
            defense: 3,
            speed: 6,
            SkillKind.Heal,
            manaCost: 4,
            healFraction: 0.3);
        Hero hero = new(customClass, 0);
        hero.Hp = 10;
        Enemy enemy = CombatTestData.CreateEnemy(speed: 1);
        CombatState state = engine.Start(hero, enemy);

        ActionResult result = engine.ExecuteHeroAction(state, CombatAction.Skill);

        // 25 × 0.3 = 7.5 → 8
        CombatLogEntry entry = Assert.Single(result.Entries);
        Assert.Equal(8, entry.Healing);
        Assert.Equal(18, hero.Hp);
    }

    [Fact]
    public void HealSkill_AtFullHp_HealsZeroAndStillSpendsManaAndTurn()
    {
        BalanceConfig balance = CombatTestData.CreateBalance();
        CombatEngine engine = new(balance);
        Hero hero = CombatTestData.CreateHero(balance, HeroClassId.Priest);
        Enemy enemy = CombatTestData.CreateEnemy(speed: 1);
        CombatState state = engine.Start(hero, enemy);

        ActionResult result = engine.ExecuteHeroAction(state, CombatAction.Skill);

        CombatLogEntry entry = Assert.Single(result.Entries);
        Assert.Equal(0, entry.Healing);
        Assert.Equal(30, hero.Hp);
        Assert.Equal(14, hero.Mp);
        Assert.Equal(CombatParticipant.Enemy, state.CurrentActor);
    }

    [Fact]
    public void ManaPotion_RestoresManaConsumesPotionAndTurn()
    {
        BalanceConfig balance = CombatTestData.CreateBalance(manaRestore: 6);
        CombatEngine engine = new(balance);
        Hero hero = CombatTestData.CreateHero(balance, HeroClassId.Warrior, manaPotions: 2);
        hero.Mp = 2;
        Enemy enemy = CombatTestData.CreateEnemy(speed: 1);
        CombatState state = engine.Start(hero, enemy);

        ActionResult result = engine.ExecuteHeroAction(state, CombatAction.ManaPotion);

        CombatLogEntry entry = Assert.Single(result.Entries);
        Assert.Equal(6, entry.ManaRestored);
        Assert.Equal(0, entry.ManaSpent);
        Assert.Equal(8, hero.Mp);
        Assert.Equal(8, entry.HeroMpAfter);
        Assert.Equal(1, hero.ManaPotions);
        Assert.Equal(1, entry.ManaPotionsAfter);
        Assert.Equal(30, enemy.Hp);
        Assert.Equal(CombatParticipant.Enemy, state.CurrentActor);
        Assert.Contains("8/8", entry.Description);
    }

    [Fact]
    public void ManaPotion_DoesNotExceedMaxMp()
    {
        BalanceConfig balance = CombatTestData.CreateBalance(manaRestore: 6);
        CombatEngine engine = new(balance);
        Hero hero = CombatTestData.CreateHero(balance, HeroClassId.Warrior, manaPotions: 2);
        hero.Mp = 5;
        Enemy enemy = CombatTestData.CreateEnemy(speed: 1);
        CombatState state = engine.Start(hero, enemy);

        ActionResult result = engine.ExecuteHeroAction(state, CombatAction.ManaPotion);

        CombatLogEntry entry = Assert.Single(result.Entries);
        Assert.Equal(3, entry.ManaRestored);
        Assert.Equal(8, hero.Mp);
        Assert.Equal(1, hero.ManaPotions);
    }

    [Fact]
    public void ManaPotion_IsUnavailable_WhenNoPotions()
    {
        BalanceConfig balance = CombatTestData.CreateBalance();
        CombatEngine engine = new(balance);
        Hero hero = CombatTestData.CreateHero(balance, HeroClassId.Warrior, manaPotions: 0);
        hero.Mp = 2;
        Enemy enemy = CombatTestData.CreateEnemy(speed: 1);
        CombatState state = engine.Start(hero, enemy);

        Assert.False(engine.CanUse(state, CombatAction.ManaPotion));
        Assert.DoesNotContain(CombatAction.ManaPotion, engine.GetAvailableHeroActions(state));

        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(
            () => engine.ExecuteHeroAction(state, CombatAction.ManaPotion));

        Assert.Contains("нет зелий", exception.Message);
        Assert.Empty(state.Log);
        Assert.Equal(2, hero.Mp);
        Assert.Equal(0, hero.ManaPotions);
        Assert.Equal(CombatParticipant.Hero, state.CurrentActor);
    }

    [Fact]
    public void ManaPotion_IsUnavailable_WhenManaIsFull()
    {
        BalanceConfig balance = CombatTestData.CreateBalance();
        CombatEngine engine = new(balance);
        Hero hero = CombatTestData.CreateHero(balance, HeroClassId.Warrior, manaPotions: 2);
        Enemy enemy = CombatTestData.CreateEnemy(speed: 1);
        CombatState state = engine.Start(hero, enemy);

        Assert.False(engine.CanUse(state, CombatAction.ManaPotion));
        Assert.DoesNotContain(CombatAction.ManaPotion, engine.GetAvailableHeroActions(state));

        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(
            () => engine.ExecuteHeroAction(state, CombatAction.ManaPotion));

        Assert.Contains("максимуме", exception.Message);
        Assert.Empty(state.Log);
        Assert.Equal(8, hero.Mp);
        Assert.Equal(2, hero.ManaPotions);
        Assert.Equal(CombatParticipant.Hero, state.CurrentActor);
    }
}
