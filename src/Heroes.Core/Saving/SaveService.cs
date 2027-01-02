using Heroes.Core.Arena;
using Heroes.Core.Balance;
using Heroes.Core.Models;

namespace Heroes.Core.Saving;

/// <summary>Формирует снимки состояния забега и восстанавливает из них героя и бой.</summary>
public sealed class SaveService
{
    private readonly ArenaService _arena;
    private readonly IReadOnlyList<HeroClassDefinition> _classes;

    public SaveService(BalanceConfig balance)
    {
        ArgumentNullException.ThrowIfNull(balance);
        _arena = new ArenaService(balance);
        _classes = HeroClassCatalog.All(balance);
    }

    public SaveData CreatePreBattleData(
        Hero hero,
        int wave,
        int defeatedWaves,
        BattleEncounter encounter,
        DateTimeOffset savedAtUtc)
    {
        ArgumentNullException.ThrowIfNull(hero);
        ArgumentNullException.ThrowIfNull(encounter);

        return new SaveData
        {
            SchemaVersion = SaveFormat.SchemaVersion,
            SavedAtUtc = savedAtUtc,
            GameVersion = SaveFormat.GameVersion,
            Run = CreateRunData(hero, wave, defeatedWaves),
            Battle = new BattleSaveData
            {
                EnemyTypeId = encounter.EnemyTypeId,
                RngSeed = encounter.RngSeed
            }
        };
    }

    public SaveData CreatePostBattleData(Hero hero, int nextWave, int defeatedWaves, DateTimeOffset savedAtUtc)
    {
        ArgumentNullException.ThrowIfNull(hero);

        return new SaveData
        {
            SchemaVersion = SaveFormat.SchemaVersion,
            SavedAtUtc = savedAtUtc,
            GameVersion = SaveFormat.GameVersion,
            Run = CreateRunData(hero, nextWave, defeatedWaves),
            Battle = null
        };
    }

    public Hero RestoreHero(SaveData data)
    {
        ArgumentNullException.ThrowIfNull(data);

        if (data.Run is null)
        {
            throw new InvalidOperationException("В сохранении отсутствуют данные забега.");
        }

        RunSaveData run = data.Run;
        HeroClassDefinition definition = _classes.Single(c => c.Id == run.ClassId);

        return new Hero(definition, run.ManaPotions)
        {
            Level = run.Level,
            Xp = run.Xp,
            XpToNext = run.XpToNext,
            Stats = new StatBlock(run.HpMax, run.MpMax, run.Atk, run.Def, run.Speed),
            Hp = run.Hp,
            Mp = run.Mp
        };
    }

    public BattleEncounter? RestoreEncounter(SaveData data)
    {
        ArgumentNullException.ThrowIfNull(data);

        if (data.Run is null || data.Battle is null)
        {
            return null;
        }

        return _arena.CreateEncounter(data.Run.Wave, data.Battle.EnemyTypeId, data.Battle.RngSeed);
    }

    private static RunSaveData CreateRunData(Hero hero, int wave, int defeatedWaves)
    {
        return new RunSaveData
        {
            ClassId = hero.Class.Id,
            Level = hero.Level,
            Xp = hero.Xp,
            XpToNext = hero.XpToNext,
            Hp = hero.Hp,
            HpMax = hero.Stats.HpMax,
            Mp = hero.Mp,
            MpMax = hero.Stats.MpMax,
            ManaPotions = hero.ManaPotions,
            Atk = hero.Stats.Attack,
            Def = hero.Stats.Defense,
            Speed = hero.Stats.Speed,
            Wave = wave,
            DefeatedWaves = defeatedWaves
        };
    }
}
