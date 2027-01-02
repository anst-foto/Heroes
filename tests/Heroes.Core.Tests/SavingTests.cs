using Heroes.Core.Arena;
using Heroes.Core.Balance;
using Heroes.Core.Models;
using Heroes.Core.Progression;
using Heroes.Core.Saving;

namespace Heroes.Core.Tests;

public class SavingTests
{
    private static readonly DateTimeOffset Now = new(2027, 1, 2, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public void SaveRepository_WriteReadAndDelete_RoundTripsPreAndPostBattle()
    {
        using TempDirectory dir = new();
        BalanceConfig balance = CreateBalance();
        SaveRepository repository = new(Path.Combine(dir.Path, "saves"));
        SaveService service = new(balance);
        Hero hero = CreateHero(balance);
        BattleEncounter encounter = new ArenaService(balance).CreateEncounter(1, 42);

        SaveData pre = service.CreatePreBattleData(hero, 1, 0, encounter, Now);
        repository.Write(SaveSlot.AutoPreBattle, pre);

        SlotInfo readPre = repository.ReadSlot(SaveSlot.AutoPreBattle);
        Assert.True(readPre.HasData);
        Assert.Null(readPre.Error);
        Assert.Equal(1, readPre.Data!.Run.Wave);
        Assert.Equal(0, readPre.Data.Run.DefeatedWaves);
        Assert.Equal(EnemyTypeId.Skeleton, readPre.Data.Battle!.EnemyTypeId);
        Assert.Equal(42, readPre.Data.Battle.RngSeed);
        string prePath = repository.GetPath(SaveSlot.AutoPreBattle);
        Assert.Equal("autosave-pre-battle.json", Path.GetFileName(prePath));
        Assert.True(File.Exists(prePath));
        Assert.False(File.Exists(prePath + ".tmp"));

        SaveData post = service.CreatePostBattleData(hero, 2, 1, Now);
        repository.Write(SaveSlot.AutoPostBattle, post);

        SlotInfo readPost = repository.ReadSlot(SaveSlot.AutoPostBattle);
        Assert.True(readPost.HasData);
        Assert.Null(readPost.Data!.Battle);
        string postJson = File.ReadAllText(repository.GetPath(SaveSlot.AutoPostBattle));
        Assert.DoesNotContain("\"battle\"", postJson);

        Assert.True(repository.Delete(SaveSlot.AutoPreBattle));
        Assert.False(repository.Exists(SaveSlot.AutoPreBattle));
        Assert.False(repository.Delete(SaveSlot.AutoPreBattle));
    }

    [Fact]
    public void SaveRepository_MissingCorruptedAndSchemaMismatchSlots_AreReportedSafely()
    {
        using TempDirectory dir = new();
        SaveRepository repository = new(Path.Combine(dir.Path, "saves"));

        SlotInfo missing = repository.ReadSlot(SaveSlot.Manual1);
        Assert.True(missing.IsEmpty);
        Assert.Null(missing.Error);

        Directory.CreateDirectory(repository.SavesDirectory);
        File.WriteAllText(repository.GetPath(SaveSlot.Manual1), "{");
        SlotInfo corrupted = repository.ReadSlot(SaveSlot.Manual1);
        Assert.True(corrupted.IsCorrupted);
        Assert.False(corrupted.HasData);
        Assert.NotNull(corrupted.Error);

        File.WriteAllText(repository.GetPath(SaveSlot.Manual2), """{ "schemaVersion": 99 }""");
        SlotInfo mismatch = repository.ReadSlot(SaveSlot.Manual2);
        Assert.True(mismatch.IsCorrupted);
        Assert.Contains("версия", mismatch.Error);
    }

    [Fact]
    public void SaveRepository_ValidatesSlotSpecificBattleSection()
    {
        using TempDirectory dir = new();
        BalanceConfig balance = CreateBalance();
        SaveRepository repository = new(Path.Combine(dir.Path, "saves"));
        SaveService service = new(balance);
        Hero hero = CreateHero(balance);
        BattleEncounter encounter = new ArenaService(balance).CreateEncounter(1, 7);
        SaveData pre = service.CreatePreBattleData(hero, 1, 0, encounter, Now);
        SaveData post = service.CreatePostBattleData(hero, 2, 1, Now);

        repository.Write(SaveSlot.AutoPreBattle, post);
        Assert.True(repository.ReadSlot(SaveSlot.AutoPreBattle).IsCorrupted);

        repository.Write(SaveSlot.Manual1, pre);
        Assert.True(repository.ReadSlot(SaveSlot.Manual1).IsCorrupted);
    }

    [Fact]
    public void SaveService_RestoresHeroAndFixedEncounter()
    {
        using TempDirectory dir = new();
        BalanceConfig balance = CreateBalance();
        SaveService service = new(balance);
        ProgressionService progression = new(balance);
        ArenaService arena = new(balance);
        Hero hero = CreateHero(balance);
        progression.ApplyVictory(hero, 10);
        BattleEncounter encounter = arena.CreateEncounter(2, EnemyTypeId.Wolf, 77);
        SaveData data = service.CreatePreBattleData(hero, 2, 1, encounter, Now);

        Hero restored = service.RestoreHero(data);

        Assert.Equal(hero.Class.Id, restored.Class.Id);
        Assert.Equal(hero.Level, restored.Level);
        Assert.Equal(hero.Xp, restored.Xp);
        Assert.Equal(hero.XpToNext, restored.XpToNext);
        Assert.Equal(hero.Stats, restored.Stats);
        Assert.Equal(hero.Hp, restored.Hp);
        Assert.Equal(hero.Mp, restored.Mp);
        Assert.Equal(hero.ManaPotions, restored.ManaPotions);

        BattleEncounter? restoredEncounter = service.RestoreEncounter(data);
        Assert.NotNull(restoredEncounter);
        Assert.Equal(2, restoredEncounter!.Wave);
        Assert.Equal(EnemyTypeId.Wolf, restoredEncounter.EnemyTypeId);
        Assert.Equal(77, restoredEncounter.RngSeed);
        Assert.Equal("Волк", restoredEncounter.Enemy.Name);
        Assert.Equal(arena.GetScaledStats(EnemyTypeId.Wolf, 2), restoredEncounter.Enemy.Stats);
        Assert.Equal(arena.GetXpReward(EnemyTypeId.Wolf, 2), restoredEncounter.XpReward);

        SaveData post = service.CreatePostBattleData(hero, 3, 2, Now);
        Assert.Null(service.RestoreEncounter(post));
    }

    [Fact]
    public void ArenaService_CreateEncounterWithFixedType_KeepsTypeAndSeed()
    {
        BalanceConfig balance = CreateBalance();
        ArenaService arena = new(balance);

        BattleEncounter encounter = arena.CreateEncounter(3, EnemyTypeId.Golem, 5);

        Assert.Equal(3, encounter.Wave);
        Assert.Equal(EnemyTypeId.Golem, encounter.EnemyTypeId);
        Assert.Equal(5, encounter.RngSeed);
        Assert.Equal("Голем", encounter.Enemy.Name);
        Assert.Equal(arena.GetScaledStats(EnemyTypeId.Golem, 3), encounter.Enemy.Stats);
    }

    [Fact]
    public void RecordService_UpdatesOnlyOnStrictlyBetterResult_AndPersists()
    {
        using TempDirectory dir = new();
        RecordRepository repository = new(Path.Combine(dir.Path, "records.json"));
        RecordService service = new(repository);

        Assert.Null(service.ReadBest().Error);
        Assert.Null(service.ReadBest().Best);

        RecordUpdateResult first = service.UpdateIfBest(2, HeroClassId.Warrior, Now);
        Assert.True(first.IsNewRecord);
        Assert.Null(first.Error);
        Assert.Equal(2, first.Best!.DefeatedWaves);
        Assert.True(File.Exists(repository.RecordsPath));

        RecordUpdateResult equal = service.UpdateIfBest(2, HeroClassId.Mage, Now.AddMinutes(1));
        Assert.False(equal.IsNewRecord);
        Assert.Equal(HeroClassId.Warrior, equal.Best!.ClassId);

        RecordUpdateResult better = service.UpdateIfBest(3, HeroClassId.Priest, Now.AddMinutes(2));
        Assert.True(better.IsNewRecord);

        BestRecord? saved = service.ReadBest().Best;
        Assert.NotNull(saved);
        Assert.Equal(3, saved!.DefeatedWaves);
        Assert.Equal(HeroClassId.Priest, saved.ClassId);
        Assert.Equal(Now.AddMinutes(2), saved.AchievedAtUtc);
    }

    [Fact]
    public void RecordService_CorruptedFile_DoesNotThrowAndCanBeReplaced()
    {
        using TempDirectory dir = new();
        string path = Path.Combine(dir.Path, "records.json");
        File.WriteAllText(path, "{");
        RecordService service = new(new RecordRepository(path));

        Assert.NotNull(service.ReadBest().Error);

        RecordUpdateResult update = service.UpdateIfBest(4, HeroClassId.Mage, Now);

        Assert.True(update.IsNewRecord);
        Assert.Null(update.Error);
        Assert.Equal(4, service.ReadBest().Best!.DefeatedWaves);
    }

    private static Hero CreateHero(BalanceConfig balance)
    {
        return new ProgressionService(balance).CreateHero(HeroClassId.Warrior);
    }

    private static BalanceConfig CreateBalance()
    {
        return new BalanceConfig
        {
            Classes = new ClassesBalance
            {
                Warrior = new ClassBalance
                {
                    BaseStats = new StatBlock(40, 8, 10, 4, 5),
                    Growth = new StatGrowth(5, 1, 2, 1, 1),
                    Skill = new SkillBalance { ManaCost = 2, PowerMultiplier = 1.5 }
                }
            },
            Combat = new CombatBalance
            {
                AttackFactor = 1.0,
                DefenseFactor = 1.0,
                MinDamage = 2
            },
            Potions = new PotionsBalance
            {
                ManaRestore = 6,
                StartingStock = 2,
                MaxStock = 3
            },
            Experience = new ExperienceBalance
            {
                BaseXp = 10,
                StepXp = 5
            },
            Enemies = new EnemiesBalance
            {
                FirstKWavesSkeletonOnly = 2,
                SkeletonWeight = 1,
                WolfWeight = 1,
                GolemWeight = 1,
                Skeleton = new EnemyTypeBalance
                {
                    BaseStats = new StatBlock(15, 0, 4, 2, 3),
                    Growth = new EnemyStatGrowth(5, 1, 1, 0),
                    BaseXp = 10,
                    XpPerWave = 5
                },
                Wolf = new EnemyTypeBalance
                {
                    BaseStats = new StatBlock(10, 0, 6, 1, 10),
                    Growth = new EnemyStatGrowth(3, 1, 0, 1),
                    BaseXp = 12,
                    XpPerWave = 4
                },
                Golem = new EnemyTypeBalance
                {
                    BaseStats = new StatBlock(30, 0, 8, 5, 1),
                    Growth = new EnemyStatGrowth(8, 1, 1, 0),
                    BaseXp = 15,
                    XpPerWave = 5
                }
            }
        };
    }

    private sealed class TempDirectory : IDisposable
    {
        public TempDirectory()
        {
            Path = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "heroes-core-tests-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(Path);
        }

        public string Path { get; }

        public void Dispose()
        {
            try
            {
                if (Directory.Exists(Path))
                {
                    Directory.Delete(Path, true);
                }
            }
            catch
            {
                // Уборка временного каталога не должна влиять на результат теста.
            }
        }
    }
}
