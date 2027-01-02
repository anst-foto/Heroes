using Heroes.Core.Balance;
using Heroes.Core.Models;
using Heroes.Core.Randomness;

namespace Heroes.Core.Arena;

/// <summary>Волны арены: выбор типа врага, линейное масштабирование характеристик и опыта.</summary>
public sealed class ArenaService
{
    private readonly BalanceConfig _balance;

    /// <summary>Создаёт сервис арены с указанными параметрами баланса.</summary>
    /// <param name="balance">Числовые параметры баланса.</param>
    public ArenaService(BalanceConfig balance)
    {
        ArgumentNullException.ThrowIfNull(balance);
        _balance = balance;
    }

    /// <summary>Тип врага для волны: первые K волн — «Скелет», далее случайно с весами.</summary>
    /// <param name="wave">Номер волны, начиная с 1.</param>
    /// <param name="random">Источник случайности для выбора типа врага.</param>
    /// <returns>Идентификатор выбранного типа врага.</returns>
    public EnemyTypeId ChooseEnemyType(int wave, IRandom random)
    {
        ValidateWave(wave);
        ArgumentNullException.ThrowIfNull(random);

        int firstKWaves = Math.Max(0, _balance.Enemies.FirstKWavesSkeletonOnly);

        if (wave <= firstKWaves)
        {
            return EnemyTypeId.Skeleton;
        }

        (EnemyTypeId Type, double Weight)[] table =
        [
            (EnemyTypeId.Skeleton, _balance.Enemies.SkeletonWeight),
            (EnemyTypeId.Wolf, _balance.Enemies.WolfWeight),
            (EnemyTypeId.Golem, _balance.Enemies.GolemWeight)
        ];

        double totalWeight = 0;

        foreach ((EnemyTypeId _, double weight) in table)
        {
            if (double.IsNaN(weight) || weight < 0)
            {
                throw new InvalidOperationException("Веса типов врагов должны быть неотрицательными числами.");
            }

            totalWeight += weight;
        }

        if (totalWeight <= 0)
        {
            throw new InvalidOperationException(
                "Сумма весов типов врагов должна быть положительной: проверьте параметры enemies в balance.json.");
        }

        double roll = random.NextDouble() * totalWeight;
        double cumulative = 0;

        foreach ((EnemyTypeId type, double weight) in table)
        {
            cumulative += weight;

            if (roll < cumulative)
            {
                return type;
            }
        }

        for (int i = table.Length - 1; i >= 0; i--)
        {
            if (table[i].Weight > 0)
            {
                return table[i].Type;
            }
        }

        throw new InvalidOperationException("Не удалось выбрать тип врага: веса должны быть положительными.");
    }

    /// <summary>Характеристики врага для волны: стат(N) = база + прирост × (N − 1); MP у врагов нет.</summary>
    /// <param name="typeId">Идентификатор типа врага.</param>
    /// <param name="wave">Номер волны, начиная с 1.</param>
    /// <returns>Характеристики врага с учётом масштабирования.</returns>
    public StatBlock GetScaledStats(EnemyTypeId typeId, int wave)
    {
        ValidateWave(wave);

        EnemyTypeDefinition type = EnemyTypeCatalog.Get(_balance, typeId);
        long steps = wave - 1L;

        int hpMax = Scale(type.BaseStats.HpMax, type.Growth.HpPerWave, steps);
        int attack = Scale(type.BaseStats.Attack, type.Growth.AttackPerWave, steps);
        int defense = Scale(type.BaseStats.Defense, type.Growth.DefensePerWave, steps);
        int speed = Scale(type.BaseStats.Speed, type.Growth.SpeedPerWave, steps);

        return new StatBlock(hpMax, 0, attack, defense, speed);
    }

    /// <summary>Опыт за врага: baseXp + xpPerWave × (N − 1).</summary>
    /// <param name="typeId">Идентификатор типа врага.</param>
    /// <param name="wave">Номер волны, начиная с 1.</param>
    /// <returns>Количество опыта за победу над врагом этой волны.</returns>
    public int GetXpReward(EnemyTypeId typeId, int wave)
    {
        ValidateWave(wave);

        EnemyTypeDefinition type = EnemyTypeCatalog.Get(_balance, typeId);

        return Scale(type.BaseXp, type.XpPerWave, wave - 1L);
    }

    /// <summary>Формирует волну: выбирает тип врага по seed, масштабирует статы и считает награду опытом.</summary>
    /// <param name="wave">Номер волны, начиная с 1.</param>
    /// <param name="seed">Seed генератора случайных чисел для выбора типа врага.</param>
    /// <returns>Сформированная волна с врагом и наградой опытом.</returns>
    public BattleEncounter CreateEncounter(int wave, int seed)
    {
        ValidateWave(wave);

        IRandom random = new SeededRandom(seed);
        EnemyTypeId typeId = ChooseEnemyType(wave, random);
        return CreateEncounter(wave, typeId, seed);
    }

    /// <summary>Формирует волну с заранее зафиксированным типом врага (загрузка снимка «до боя»).</summary>
    /// <param name="wave">Номер волны, начиная с 1.</param>
    /// <param name="typeId">Зафиксированный тип врага.</param>
    /// <param name="seed">Seed, сохраняемый в снимке волны.</param>
    /// <returns>Сформированная волна с врагом и наградой опытом.</returns>
    public BattleEncounter CreateEncounter(int wave, EnemyTypeId typeId, int seed)
    {
        ValidateWave(wave);

        if (!Enum.IsDefined(typeId))
        {
            throw new ArgumentOutOfRangeException(nameof(typeId), typeId, "Неизвестный тип врага.");
        }

        EnemyTypeDefinition type = EnemyTypeCatalog.Get(_balance, typeId);
        StatBlock stats = GetScaledStats(typeId, wave);
        Enemy enemy = new(type.Name, stats);
        int xpReward = GetXpReward(typeId, wave);

        return new BattleEncounter(wave, typeId, seed, xpReward, enemy);
    }

    private static void ValidateWave(int wave)
    {
        if (wave < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(wave), wave, "Номер волны начинается с 1.");
        }
    }

    private static int Scale(int baseValue, int perWave, long steps)
    {
        long value = baseValue + perWave * steps;

        if (value < 0)
        {
            value = 0;
        }

        if (value > int.MaxValue)
        {
            throw new InvalidOperationException("Значение превышает допустимый диапазон.");
        }

        return (int)value;
    }
}
