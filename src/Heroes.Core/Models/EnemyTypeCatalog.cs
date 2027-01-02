using Heroes.Core.Balance;

namespace Heroes.Core.Models;

/// <summary>Каталог типов врагов MVP. Названия и роли зафиксированы, числа берутся из баланса.</summary>
public static class EnemyTypeCatalog
{
    /// <summary>Возвращает описания всех трёх типов врагов с числами из баланса.</summary>
    /// <param name="balance">Числовые параметры баланса.</param>
    /// <returns>Список описаний типов врагов.</returns>
    public static IReadOnlyList<EnemyTypeDefinition> All(BalanceConfig balance)
    {
        ArgumentNullException.ThrowIfNull(balance);

        return
        [
            Create(
                balance.Enemies.Skeleton,
                EnemyTypeId.Skeleton,
                "Скелет",
                "Сбалансированный",
                "Средние HP, Атака, Защита и Скорость."),
            Create(
                balance.Enemies.Wolf,
                EnemyTypeId.Wolf,
                "Волк",
                "Быстрый",
                "Высокая Скорость; низкие HP и Защита; средняя Атака."),
            Create(
                balance.Enemies.Golem,
                EnemyTypeId.Golem,
                "Голем",
                "Крепкий",
                "Высокие HP и Защита; повышенная Атака; низкая Скорость.")
        ];
    }

    /// <summary>Возвращает описание типа врага по идентификатору.</summary>
    /// <param name="balance">Числовые параметры баланса.</param>
    /// <param name="id">Идентификатор типа врага.</param>
    /// <returns>Описание найденного типа врага.</returns>
    public static EnemyTypeDefinition Get(BalanceConfig balance, EnemyTypeId id)
    {
        ArgumentNullException.ThrowIfNull(balance);

        return All(balance).Single(t => t.Id == id);
    }

    private static EnemyTypeDefinition Create(
        EnemyTypeBalance enemyBalance,
        EnemyTypeId id,
        string name,
        string role,
        string description)
    {
        return new EnemyTypeDefinition(
            id,
            name,
            role,
            description,
            enemyBalance.BaseStats,
            enemyBalance.Growth,
            enemyBalance.BaseXp,
            enemyBalance.XpPerWave);
    }
}
