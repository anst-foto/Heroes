namespace Heroes.Core.Models;

/// <summary>Полное описание класса героя: идентификатор, название, роль, статы и навык.</summary>
public sealed record HeroClassDefinition(
    HeroClassId Id,
    string Name,
    string Role,
    string Description,
    StatBlock BaseStats,
    StatGrowth Growth,
    SkillDefinition Skill);
