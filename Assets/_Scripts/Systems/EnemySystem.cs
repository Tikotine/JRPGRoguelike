using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySystem : Singleton<EnemySystem>
{
    [SerializeField] private EnemyBoardView enemyBoardView;
    public List<EnemyView> Enemies => enemyBoardView.EnemyViews;

    private void OnEnable()
    {
        ActionSystem.AttachPerformer<EnemyTurnGA>(EnemyTurnPerformer);
        ActionSystem.AttachPerformer<EnemyActGA>(EnemyActPerformer);
        ActionSystem.AttachPerformer<AttackHeroGA>(AttackHeroPerformer);
        ActionSystem.AttachPerformer<KillEnemyGA>(KillEnemyPerformer);
    }

    private void OnDisable()
    {
        ActionSystem.DetachPerformer<EnemyTurnGA>();
        ActionSystem.DetachPerformer<EnemyActGA>();
        ActionSystem.DetachPerformer<AttackHeroGA>();
        ActionSystem.DetachPerformer<KillEnemyGA>();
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

            HeroView target = GetRandomLivingHero();
            if (target != null)
            {
                AttackHeroGA attackHeroGA = new(enemy, target);
                ActionSystem.Instance.AddReaction(attackHeroGA);
            }
        }
        yield return null;
    }

    //The action bar asks one enemy to act. Poison ticks first, then they attack.
    private IEnumerator EnemyActPerformer(EnemyActGA enemyActGA)
    {
        EnemyView enemy = enemyActGA.Enemy;
        CheckStartOfTurnStatusEffects(enemy);

        HeroView target = GetRandomLivingHero();
        if (target != null)
        {
            AttackHeroGA attackHeroGA = new(enemy, target);
            ActionSystem.Instance.AddReaction(attackHeroGA);
        }
        yield return null;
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
            enemy.Heal(regenerationStacks);
            enemy.RemoveStatusEffect(StatusEffectType.REGENERATION, 1);
        }

        int platingStacks = enemy.GetStatusEffectStacks(StatusEffectType.PLATING);
        if (platingStacks > 0)
        {
            enemy.AddStatusEffect(StatusEffectType.ARMOR, platingStacks);
            enemy.RemoveStatusEffect(StatusEffectType.PLATING, 1);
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

        //Animate the attack
        Tween tween = attacker.transform.DOMoveX(attacker.transform.position.x - 1f, 0.15f);    //Move forward
        yield return tween.WaitForCompletion(); //Wait
        attacker.transform.DOMoveX(attacker.transform.position.x + 1f, 0.25f); //Move back

        //Do Damage
        if (attackHeroGA.Target != null && attackHeroGA.Target.CurrentHealth > 0)
        {
            DealDamageGA dealDamageGA = new(attacker.AttackPower, new() { attackHeroGA.Target }, attackHeroGA.Caster);
            ActionSystem.Instance.AddReaction(dealDamageGA);
        }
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
