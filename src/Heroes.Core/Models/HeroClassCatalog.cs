using Heroes.Core.Balance;

namespace Heroes.Core.Models;

/// <summary>
/// Каталог классов героя MVP. Названия, роли и навыки зафиксированы спецификацией,
/// числовые параметры берутся из <see cref="BalanceConfig"/>.
/// </summary>
public static class HeroClassCatalog
{
    /// <summary>Название класса по его идентификатору (фиксированное спецификацией).</summary>
    public static string GetName(HeroClassId id)
    {
        return id switch
        {
            HeroClassId.Warrior => "Воин",
            HeroClassId.Mage => "Маг",
            HeroClassId.Priest => "Жрец",
            _ => "Неизвестный класс"
        };
    }

    /// <summary>Возвращает три класса героя: Воин, Маг, Жрец.</summary>
    public static IReadOnlyList<HeroClassDefinition> All(BalanceConfig balance)
    {
        ArgumentNullException.ThrowIfNull(balance);

        return
        [
            Create(
                balance.Classes.Warrior,
                HeroClassId.Warrior,
                "Воин",
                "Ближний боец",
                "Живучий и надёжный: высокие HP и Защита, средняя Атака, низкая Скорость.",
                "Тяжёлый удар",
                SkillKind.Damage),
            Create(
                balance.Classes.Mage,
                HeroClassId.Mage,
                "Маг",
                "Стеклянная пушка",
                "Сильный магический навык, но низкие HP и Защита; высокий пул MP.",
                "Огненный шар",
                SkillKind.Damage),
            Create(
                balance.Classes.Priest,
                HeroClassId.Priest,
                "Жрец",
                "Выживание за счёт лечения",
                "Восстанавливает HP навыком; урон наносит базовой атакой.",
                "Исцеление",
                SkillKind.Heal)
        ];
    }

    private static HeroClassDefinition Create(
        ClassBalance classBalance,
        HeroClassId id,
        string name,
        string role,
        string description,
        string skillName,
        SkillKind skillKind)
    {
        SkillBalance skill = classBalance.Skill;

        return new HeroClassDefinition(
            id,
            name,
            role,
            description,
            classBalance.BaseStats,
            classBalance.Growth,
            new SkillDefinition(
                skillName,
                skillKind,
                skill.ManaCost,
                skill.PowerMultiplier,
                skill.DefenseIgnoreFraction,
                skill.HealFraction));
    }
}
