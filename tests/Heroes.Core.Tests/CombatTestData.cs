using Heroes.Core.Balance;
using Heroes.Core.Models;

namespace Heroes.Core.Tests;

internal static class CombatTestData
{
    public static BalanceConfig CreateBalance(
        double attackFactor = 1.0,
        double defenseFactor = 1.0,
        int minDamage = 2,
        int manaRestore = 6,
        int startingStock = 3,
        int maxStock = 3)
    {
        return new BalanceConfig
        {
            Classes = new ClassesBalance
            {
                Warrior = CreateClass(
                    hp: 40,
                    mp: 8,
                    attack: 10,
                    defense: 4,
                    speed: 5,
                    manaCost: 2,
                    powerMultiplier: 1.5,
                    defenseIgnoreFraction: 0,
                    healFraction: 0),
                Mage = CreateClass(
                    hp: 25,
                    mp: 20,
                    attack: 8,
                    defense: 2,
                    speed: 6,
                    manaCost: 3,
                    powerMultiplier: 1.75,
                    defenseIgnoreFraction: 0.25,
                    healFraction: 0),
                Priest = CreateClass(
                    hp: 30,
                    mp: 18,
                    attack: 5,
                    defense: 3,
                    speed: 4,
                    manaCost: 4,
                    powerMultiplier: 0,
                    defenseIgnoreFraction: 0,
                    healFraction: 0.3)
            },
            Combat = new CombatBalance
            {
                AttackFactor = attackFactor,
                DefenseFactor = defenseFactor,
                MinDamage = minDamage
            },
            Potions = new PotionsBalance
            {
                ManaRestore = manaRestore,
                StartingStock = startingStock,
                MaxStock = maxStock
            }
        };
    }

    public static Hero CreateHero(BalanceConfig balance, HeroClassId classId, int manaPotions = 2)
    {
        HeroClassDefinition heroClass = HeroClassCatalog.All(balance).Single(c => c.Id == classId);

        return new Hero(heroClass, manaPotions);
    }

    public static Enemy CreateEnemy(
        int hp = 30,
        int attack = 7,
        int defense = 3,
        int speed = 5,
        string name = "Волк")
    {
        return new Enemy(name, new StatBlock(hp, 0, attack, defense, speed));
    }

    public static HeroClassDefinition CreateCustomClass(
        int hpMax,
        int mpMax,
        int attack,
        int defense,
        int speed,
        SkillKind skillKind,
        int manaCost,
        double powerMultiplier = 0,
        double defenseIgnoreFraction = 0,
        double healFraction = 0)
    {
        return new HeroClassDefinition(
            HeroClassId.Priest,
            "Жрец",
            "Тестовый класс",
            "Класс для проверки формул",
            new StatBlock(hpMax, mpMax, attack, defense, speed),
            new StatGrowth(0, 0, 0, 0, 0),
            new SkillDefinition(
                "Исцеление",
                skillKind,
                manaCost,
                powerMultiplier,
                defenseIgnoreFraction,
                healFraction));
    }

    private static ClassBalance CreateClass(
        int hp,
        int mp,
        int attack,
        int defense,
        int speed,
        int manaCost,
        double powerMultiplier,
        double defenseIgnoreFraction,
        double healFraction)
    {
        return new ClassBalance
        {
            BaseStats = new StatBlock(hp, mp, attack, defense, speed),
            Growth = new StatGrowth(0, 0, 0, 0, 0),
            Skill = new SkillBalance
            {
                ManaCost = manaCost,
                PowerMultiplier = powerMultiplier,
                DefenseIgnoreFraction = defenseIgnoreFraction,
                HealFraction = healFraction
            }
        };
    }
}
