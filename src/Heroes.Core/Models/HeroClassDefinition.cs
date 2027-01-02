namespace Heroes.Core.Models;

/// <summary>Полное описание класса героя: идентификатор, название, роль, статы и навык.</summary>
/// <param name="Id">Идентификатор класса героя.</param>
/// <param name="Name">Название класса.</param>
/// <param name="Role">Короткая роль класса.</param>
/// <param name="Description">Текстовое описание класса.</param>
/// <param name="BaseStats">Стартовые характеристики класса.</param>
/// <param name="Growth">Прирост характеристик за каждый уровень.</param>
/// <param name="Skill">Классовый навык героя.</param>
public sealed record HeroClassDefinition(
    HeroClassId Id,
    string Name,
    string Role,
    string Description,
    StatBlock BaseStats,
    StatGrowth Growth,
    SkillDefinition Skill);
