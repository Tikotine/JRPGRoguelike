using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySystem : Singleton<EnemySystem>
{
    [SerializeField] private EnemyBoardView enemyBoardView;
    [SerializeField] private float moveEffectDelay = 1f;
    public List<EnemyView> Enemies => enemyBoardView.EnemyViews;

    private void OnEnable()
    {
        ActionSystem.AttachPerformer<EnemyTurnGA>(EnemyTurnPerformer);
        ActionSystem.AttachPerformer<EnemyActGA>(EnemyActPerformer);
        ActionSystem.AttachPerformer<AttackHeroGA>(AttackHeroPerformer);
        ActionSystem.AttachPerformer<KillEnemyGA>(KillEnemyPerformer);
        ActionSystem.AttachPerformer<WaitGA>(WaitPerformer);
    }

    private void OnDisable()
    {
        ActionSystem.DetachPerformer<EnemyTurnGA>();
        ActionSystem.DetachPerformer<EnemyActGA>();
        ActionSystem.DetachPerformer<AttackHeroGA>();
        ActionSystem.DetachPerformer<KillEnemyGA>();
        ActionSystem.DetachPerformer<WaitGA>();
    }

    public void Setup(List<EnemyData> enemyDatas)
    {
        foreach (var enemyData in enemyDatas)
        {
            enemyBoardView.AddEnemy(enemyData);
        }
    }

    //Performers
    private IEnumerator EnemyTurnPerformer(EnemyTurnGA enemuTurnGA)
    {
        foreach (var enemy in enemyBoardView.EnemyViews)    //Create a GA for each enemy we have
        {
            CheckStartOfTurnStatusEffects(enemy);
            QueueCurrentMove(enemy);
        }
        yield return null;
    }

    //The action bar asks one enemy to act. Poison ticks first, then they play their current move.
    private IEnumerator EnemyActPerformer(EnemyActGA enemyActGA)
    {
        EnemyView enemy = enemyActGA.Enemy;
        CheckStartOfTurnStatusEffects(enemy);
        QueueCurrentMove(enemy);
        yield return null;
    }

    //Play this view's current move from the shared EnemyData list, then step only this view forward.
    //An enemy with no moves still hits a random living hero.
    private void QueueCurrentMove(EnemyView enemy)
    {
        if (enemy == null)
        {
            return;
        }

        if (!enemy.HasMoves)
        {
            QueueBasicAttack(enemy);
            return;
        }

        EnemyMove move = enemy.CurrentMove;
        enemy.AdvanceMove();

        if (move == null || move.Effects == null)
        {
            return;
        }

        bool queuedEffect = false;
        foreach (AutoTargetEffect effectWrapper in move.Effects)
        {
            if (effectWrapper == null || effectWrapper.Effect == null || effectWrapper.TargetMode == null)
            {
                continue;
            }

            if (queuedEffect)
            {
                WaitGA waitGA = new(moveEffectDelay);
                ActionSystem.Instance.AddReaction(waitGA);
            }

            List<CombatantView> targets = effectWrapper.TargetMode.GetTargets(enemy);
            PerformEffectGA performEffectGA = new(effectWrapper.Effect, targets, enemy);
            //DO NOT USE THE PERFORM METHOD BECAUSE WE ARE IN ANOTHER PERFORMER
            //If we want to perform a GameAction inside another GameAction's performer, we must always use the AddReaction method
            ActionSystem.Instance.AddReaction(performEffectGA);
            queuedEffect = true;
        }
    }

    private IEnumerator WaitPerformer(WaitGA waitGA)
    {
        yield return new WaitForSeconds(waitGA.Duration);
    }

    private void QueueBasicAttack(EnemyView enemy)
    {
        HeroView target = GetRandomLivingHero();
        if (target != null)
        {
            AttackHeroGA attackHeroGA = new(enemy, target);
            ActionSystem.Instance.AddReaction(attackHeroGA);
        }
    }

    //Status effects that resolve when this enemy's turn starts.
    private void CheckStartOfTurnStatusEffects(EnemyView enemy)
    {
        int poisonStacks = enemy.GetStatusEffectStacks(StatusEffectType.POISON);
        if (poisonStacks > 0)
        {
            ApplyPoisonGA applyPoisonGA = new(poisonStacks, enemy);
            ActionSystem.Instance.AddReaction(applyPoisonGA);
        }

        int bleedStacks = enemy.GetStatusEffectStacks(StatusEffectType.BLEED);
        if (bleedStacks > 0)
        {
            enemy.RemoveStatusEffect(StatusEffectType.BLEED, 1);
        }

        int weakStacks = enemy.GetStatusEffectStacks(StatusEffectType.WEAK);
        if (weakStacks > 0)
        {
            enemy.RemoveStatusEffect(StatusEffectType.WEAK, 1);
        }

        int vulnerableStacks = enemy.GetStatusEffectStacks(StatusEffectType.VULNERABLE);
        if (vulnerableStacks > 0)
        {
            enemy.RemoveStatusEffect(StatusEffectType.VULNERABLE, 1);
        }

        int surgeStacks = enemy.GetStatusEffectStacks(StatusEffectType.SURGE);
        if (surgeStacks > 0)
        {
            enemy.RemoveStatusEffect(StatusEffectType.SURGE, surgeStacks);
        }

        int reinforceStacks = enemy.GetStatusEffectStacks(StatusEffectType.REINFORCE);
        if (reinforceStacks > 0)
        {
            enemy.RemoveStatusEffect(StatusEffectType.REINFORCE, reinforceStacks);
        }

        int regenerationStacks = enemy.GetStatusEffectStacks(StatusEffectType.REGENERATION);
        if (regenerationStacks > 0)
        {
            ApplyRegenerationGA applyRegenerationGA = new(regenerationStacks, enemy);
            ActionSystem.Instance.AddReaction(applyRegenerationGA);
        }

        int armorStacks = enemy.GetStatusEffectStacks(StatusEffectType.ARMOR);
        if (armorStacks > 0)
        {
            enemy.RemoveStatusEffect(StatusEffectType.ARMOR, armorStacks);
        }

        int platingStacks = enemy.GetStatusEffectStacks(StatusEffectType.PLATING);
        if (platingStacks > 0)
        {
            ApplyPlatingGA applyPlatingGA = new(platingStacks, enemy);
            ActionSystem.Instance.AddReaction(applyPlatingGA);
        }

        int thornsStacks = enemy.GetStatusEffectStacks(StatusEffectType.THORNS);
        if (thornsStacks > 0)
        {
            enemy.RemoveStatusEffect(StatusEffectType.THORNS, thornsStacks);
        }

        int swiftStacks = enemy.GetStatusEffectStacks(StatusEffectType.SWIFT);
        if (swiftStacks > 0)
        {
            enemy.RemoveStatusEffect(StatusEffectType.SWIFT, 1);
            if (enemy.GetStatusEffectStacks(StatusEffectType.SWIFT) <= 0)
            {
                ActionBarSystem.Instance.RefreshAfterSwiftEnded();
            }
        }
    }

    public void RefreshAttackTexts()
    {
        foreach (EnemyView enemy in Enemies)
        {
            if (enemy != null)
            {
                enemy.UpdateAttackText();
            }
        }
    }

    private IEnumerator AttackHeroPerformer(AttackHeroGA attackHeroGA)
    {
        EnemyView attacker = attackHeroGA.Attacker;

        //Do Damage. The lunge plays inside DealDamageGA so a scripted hit uses the same swing.
        if (attackHeroGA.Target != null && attackHeroGA.Target.CurrentHealth > 0)
        {
            DealDamageGA dealDamageGA = new(attacker.AttackPower, new() { attackHeroGA.Target }, attackHeroGA.Caster);
            ActionSystem.Instance.AddReaction(dealDamageGA);
        }

        yield return null;
    }

    //Pick one hero who is still alive. Returns null when the party is already defeated.
    private HeroView GetRandomLivingHero()
    {
        List<HeroView> livingHeroes = new();
        foreach (HeroView hero in HeroSystem.Instance.Heroes)
        {
            if (hero != null && hero.CurrentHealth > 0)
            {
                livingHeroes.Add(hero);
            }
        }

        if (livingHeroes.Count == 0)
        {
            return null;
        }

        return livingHeroes[Random.Range(0, livingHeroes.Count)];
    }

    private IEnumerator KillEnemyPerformer(KillEnemyGA killEnemyGA)
    {
        yield return enemyBoardView.RemoveEnemy(killEnemyGA.EnemyView);
    }
}
