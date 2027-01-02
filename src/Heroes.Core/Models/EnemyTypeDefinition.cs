namespace Heroes.Core.Models;

/// <summary>Описание типа врага: идентификатор, название, роль, базовые статы, прирост за волну и опыт.</summary>
/// <param name="Id">Идентификатор типа врага.</param>
/// <param name="Name">Название типа врага.</param>
/// <param name="Role">Короткая роль типа врага.</param>
/// <param name="Description">Текстовое описание типа врага.</param>
/// <param name="BaseStats">Базовые характеристики на 1-й волне.</param>
/// <param name="Growth">Прирост характеристик за каждую следующую волну.</param>
/// <param name="BaseXp">Базовое количество опыта за врага на 1-й волне.</param>
/// <param name="XpPerWave">Прирост опыта за врага с каждой следующей волной.</param>
public sealed record EnemyTypeDefinition(
    EnemyTypeId Id,
    string Name,
    string Role,
    string Description,
    StatBlock BaseStats,
    EnemyStatGrowth Growth,
    int BaseXp,
    int XpPerWave);
