using Heroes.Core.Balance;
using Heroes.Core.Models;

namespace Heroes.Core.Combat;

/// <summary>Правила боя один на один: инициатива, действия, урон, мана, зелья и лог.</summary>
public sealed class CombatEngine
{
    private readonly BalanceConfig _balance;

    /// <summary>Создаёт движок боя с указанными параметрами баланса.</summary>
    /// <param name="balance">Числовые параметры баланса.</param>
    public CombatEngine(BalanceConfig balance)
    {
        ArgumentNullException.ThrowIfNull(balance);
        _balance = balance;
    }

    /// <summary>Начинает бой: первым ходит участник с большей Скоростью, при равенстве — герой.</summary>
    /// <param name="hero">Герой — участник боя.</param>
    /// <param name="enemy">Враг — противник героя.</param>
    /// <returns>Начальное состояние боя.</returns>
    public CombatState Start(Hero hero, Enemy enemy)
    {
        ArgumentNullException.ThrowIfNull(hero);
        ArgumentNullException.ThrowIfNull(enemy);

        CombatParticipant firstActor = hero.Stats.Speed >= enemy.Stats.Speed
            ? CombatParticipant.Hero
            : CombatParticipant.Enemy;

        return new CombatState(hero, enemy, firstActor, _balance);
    }

    /// <summary>Сейчас ход героя и бой ещё идёт.</summary>
    /// <param name="state">Состояние боя.</param>
    /// <returns><c>true</c>, если герой может действовать.</returns>
    public bool CanHeroAct(CombatState state)
    {
        ArgumentNullException.ThrowIfNull(state);

        return !state.IsFinished && state.CurrentActor == CombatParticipant.Hero;
    }

    /// <summary>Доступно ли действие герою прямо сейчас.</summary>
    /// <param name="state">Состояние боя.</param>
    /// <param name="action">Проверяемое действие.</param>
    /// <returns><c>true</c>, если герой может выполнить действие.</returns>
    public bool CanUse(CombatState state, CombatAction action)
    {
        ArgumentNullException.ThrowIfNull(state);

        if (!CanHeroAct(state))
        {
            return false;
        }

        return action switch
        {
            CombatAction.Attack => true,
            CombatAction.Skill => state.Hero.Mp >= state.Hero.Skill.ManaCost,
            CombatAction.ManaPotion => state.Hero.ManaPotions > 0 && state.Hero.Mp < state.Hero.MaxMp,
            _ => false
        };
    }

    /// <summary>Доступные герою действия; пуст, если сейчас не его ход или бой завершён.</summary>
    /// <param name="state">Состояние боя.</param>
    /// <returns>Список доступных действий героя.</returns>
    public IReadOnlyList<CombatAction> GetAvailableHeroActions(CombatState state)
    {
        ArgumentNullException.ThrowIfNull(state);

        if (!CanHeroAct(state))
        {
            return [];
        }

        List<CombatAction> actions = [CombatAction.Attack];

        if (state.Hero.Mp >= state.Hero.Skill.ManaCost)
        {
            actions.Add(CombatAction.Skill);
        }

        if (state.Hero.ManaPotions > 0 && state.Hero.Mp < state.Hero.MaxMp)
        {
            actions.Add(CombatAction.ManaPotion);
        }

        return actions;
    }

    /// <summary>Выполняет выбранное действие героя: Атака, Навык или Зелье маны.</summary>
    /// <param name="state">Состояние боя.</param>
    /// <param name="action">Выполняемое действие героя.</param>
    /// <returns>Результат действия с записью лога и состоянием боя.</returns>
    /// <exception cref="InvalidOperationException">Бой завершён, сейчас не ход героя или действие недоступно.</exception>
    public ActionResult ExecuteHeroAction(CombatState state, CombatAction action)
    {
        ArgumentNullException.ThrowIfNull(state);

        if (state.IsFinished)
        {
            throw new InvalidOperationException("Бой уже завершён.");
        }

        if (state.CurrentActor != CombatParticipant.Hero)
        {
            throw new InvalidOperationException("Сейчас ход врага.");
        }

        if (!CanUse(state, action))
        {
            throw new InvalidOperationException(GetUnavailableReason(state, action));
        }

        CombatLogEntry entry = action switch
        {
            CombatAction.Attack => ExecuteHeroAttack(state),
            CombatAction.Skill => ExecuteHeroSkill(state),
            CombatAction.ManaPotion => ExecuteHeroManaPotion(state),
            _ => throw new ArgumentOutOfRangeException(nameof(action), action, "Неизвестное действие.")
        };

        state.AddLog(entry);

        if (state.Enemy.Hp <= 0)
        {
            state.Enemy.Hp = 0;
            state.Status = CombatStatus.Victory;
        }
        else
        {
            state.CurrentActor = CombatParticipant.Enemy;
        }

        return new ActionResult([entry], state.IsFinished, state.Status);
    }

    /// <summary>Выполняет ход врага: базовая атака по герою.</summary>
    /// <param name="state">Состояние боя.</param>
    /// <returns>Результат действия врага с записью лога и состоянием боя.</returns>
    /// <exception cref="InvalidOperationException">Бой завершён или сейчас не ход врага.</exception>
    public ActionResult ExecuteEnemyTurn(CombatState state)
    {
        ArgumentNullException.ThrowIfNull(state);

        if (state.IsFinished)
        {
            throw new InvalidOperationException("Бой уже завершён.");
        }

        if (state.CurrentActor != CombatParticipant.Enemy)
        {
            throw new InvalidOperationException("Сейчас ход героя.");
        }

        Hero hero = state.Hero;
        Enemy enemy = state.Enemy;

        int damage = CalculateDamage(enemy.Stats, hero.Stats, 1.0, 0.0);
        hero.Hp = Math.Max(0, hero.Hp - damage);

        CombatLogEntry entry = new()
        {
            Actor = CombatParticipant.Enemy,
            Action = CombatAction.Attack,
            Description = $"{enemy.Name} атакует: {hero.Name} получает {damage} урона. HP героя: {hero.Hp}/{hero.MaxHp}.",
            Damage = damage,
            HeroHpAfter = hero.Hp,
            HeroMpAfter = hero.Mp,
            EnemyHpAfter = enemy.Hp,
            ManaPotionsAfter = hero.ManaPotions
        };

        state.AddLog(entry);

        if (hero.Hp <= 0)
        {
            state.Status = CombatStatus.Defeat;
        }
        else
        {
            state.CurrentActor = CombatParticipant.Hero;
        }

        return new ActionResult([entry], state.IsFinished, state.Status);
    }

    private CombatLogEntry ExecuteHeroAttack(CombatState state)
    {
        Hero hero = state.Hero;
        Enemy enemy = state.Enemy;

        int damage = CalculateDamage(hero.Stats, enemy.Stats, 1.0, 0.0);
        enemy.Hp = Math.Max(0, enemy.Hp - damage);

        return new CombatLogEntry
        {
            Actor = CombatParticipant.Hero,
            Action = CombatAction.Attack,
            Description = $"{hero.Name} атакует: {enemy.Name} получает {damage} урона. HP врага: {enemy.Hp}/{enemy.MaxHp}.",
            Damage = damage,
            HeroHpAfter = hero.Hp,
            HeroMpAfter = hero.Mp,
            EnemyHpAfter = enemy.Hp,
            ManaPotionsAfter = hero.ManaPotions
        };
    }

    private CombatLogEntry ExecuteHeroSkill(CombatState state)
    {
        Hero hero = state.Hero;
        Enemy enemy = state.Enemy;
        SkillDefinition skill = hero.Skill;

        hero.Mp -= skill.ManaCost;

        if (skill.Kind == SkillKind.Heal)
        {
            int healing = CalculateHealing(hero, skill);
            hero.Hp = Math.Min(hero.MaxHp, hero.Hp + healing);

            return new CombatLogEntry
            {
                Actor = CombatParticipant.Hero,
                Action = CombatAction.Skill,
                Description = $"{hero.Name} использует «{skill.Name}» (−{skill.ManaCost} MP) и восстанавливает {healing} HP. HP героя: {hero.Hp}/{hero.MaxHp}, MP героя: {hero.Mp}/{hero.MaxMp}.",
                Healing = healing,
                ManaSpent = skill.ManaCost,
                HeroHpAfter = hero.Hp,
                HeroMpAfter = hero.Mp,
                EnemyHpAfter = enemy.Hp,
                ManaPotionsAfter = hero.ManaPotions
            };
        }

        int damage = CalculateDamage(hero.Stats, enemy.Stats, skill.PowerMultiplier, skill.DefenseIgnoreFraction);
        enemy.Hp = Math.Max(0, enemy.Hp - damage);

        return new CombatLogEntry
        {
            Actor = CombatParticipant.Hero,
            Action = CombatAction.Skill,
            Description = $"{hero.Name} использует «{skill.Name}» (−{skill.ManaCost} MP): {enemy.Name} получает {damage} урона. HP врага: {enemy.Hp}/{enemy.MaxHp}, MP героя: {hero.Mp}/{hero.MaxMp}.",
            Damage = damage,
            ManaSpent = skill.ManaCost,
            HeroHpAfter = hero.Hp,
            HeroMpAfter = hero.Mp,
            EnemyHpAfter = enemy.Hp,
            ManaPotionsAfter = hero.ManaPotions
        };
    }

    private CombatLogEntry ExecuteHeroManaPotion(CombatState state)
    {
        Hero hero = state.Hero;
        Enemy enemy = state.Enemy;

        int restore = Math.Max(0, _balance.Potions.ManaRestore);
        int restored = Math.Min(restore, Math.Max(0, hero.MaxMp - hero.Mp));
        hero.Mp += restored;
        hero.ManaPotions--;

        return new CombatLogEntry
        {
            Actor = CombatParticipant.Hero,
            Action = CombatAction.ManaPotion,
            Description = $"{hero.Name} пьёт зелье маны: +{restored} MP (осталось зелий: {hero.ManaPotions}). MP героя: {hero.Mp}/{hero.MaxMp}.",
            ManaRestored = restored,
            HeroHpAfter = hero.Hp,
            HeroMpAfter = hero.Mp,
            EnemyHpAfter = enemy.Hp,
            ManaPotionsAfter = hero.ManaPotions
        };
    }

    private int CalculateDamage(StatBlock attacker, StatBlock target, double powerMultiplier, double defenseIgnoreFraction)
    {
        double ignore = Math.Clamp(defenseIgnoreFraction, 0.0, 1.0);
        double raw = attacker.Attack * _balance.Combat.AttackFactor * powerMultiplier
                     - target.Defense * _balance.Combat.DefenseFactor * (1.0 - ignore);

        double clamped = Math.Max(raw, _balance.Combat.MinDamage);
        int rounded = (int)Math.Round(clamped, MidpointRounding.AwayFromZero);

        return Math.Max(0, rounded);
    }

    private static int CalculateHealing(Hero hero, SkillDefinition skill)
    {
        double raw = hero.MaxHp * skill.HealFraction;
        int rounded = (int)Math.Round(raw, MidpointRounding.AwayFromZero);
        int missing = Math.Max(0, hero.MaxHp - hero.Hp);

        return Math.Clamp(rounded, 0, missing);
    }

    private static string GetUnavailableReason(CombatState state, CombatAction action)
    {
        return action switch
        {
            CombatAction.Skill => $"Недостаточно MP для навыка «{state.Hero.Skill.Name}»: нужно {state.Hero.Skill.ManaCost}, есть {state.Hero.Mp}.",
            CombatAction.ManaPotion => state.Hero.ManaPotions <= 0
                ? "В запасе нет зелий маны."
                : "MP уже на максимуме.",
            _ => "Действие сейчас недоступно."
        };
    }
}
