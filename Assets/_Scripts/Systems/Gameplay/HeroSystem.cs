using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HeroSystem : Singleton<HeroSystem>
{
    [Header("Values")]
    [SerializeField] private int freshHandCardCount = 5;
    [SerializeField] private HeroBoardView heroBoardView;

    //The hero whose turn is currently being played. Falls back to the first living hero.
    private HeroView activeHero;
    public HeroView HeroView
    {
        get
        {
            if (activeHero != null && activeHero.CurrentHealth > 0)
            {
                return activeHero;
            }

            foreach (HeroView hero in Heroes)
            {
                if (hero != null && hero.CurrentHealth > 0)
                {
                    return hero;
                }
            }

            return null;
        }
    }

    public IReadOnlyList<HeroView> Heroes => heroBoardView.HeroViews;

    private void OnEnable()
    {
        ActionSystem.SubscribeReaction<HeroTurnEndGA>(HeroTurnEndReaction, ReactionTiming.PRE);
        ActionSystem.SubscribeReaction<HeroTurnStartGA>(HeroTurnStartReaction, ReactionTiming.PRE);
        ActionSystem.AttachPerformer<KillHeroGA>(KillHeroPerformer);
    }

    private void OnDisable()
    {
        ActionSystem.UnsubscribeReaction<HeroTurnEndGA>(HeroTurnEndReaction, ReactionTiming.PRE);
        ActionSystem.UnsubscribeReaction<HeroTurnStartGA>(HeroTurnStartReaction, ReactionTiming.PRE);
        ActionSystem.DetachPerformer<KillHeroGA>();
    }

    public void Setup(List<HeroData> heroDatas)
    {
        if (heroDatas == null)
        {
            Debug.Log("No Hero Datas");
            return;
        }

        foreach (HeroData heroData in heroDatas)
        {
            if (heroData == null)
            {
                continue;
            }

            heroBoardView.AddHero(heroData);
        }
    }

    //Reactions
    //Discard when that hero's turn ends. Draw and carry out status effects when their next turn starts.
    private void HeroTurnEndReaction(HeroTurnEndGA heroTurnEndGA)
    {
        Debug.Log("Hero Turn End");
        DiscardAllCardsGA discardAllCardsGA = new();
        ActionSystem.Instance.AddReaction(discardAllCardsGA);
    }

    private void HeroTurnStartReaction(HeroTurnStartGA heroTurnStartGA)
    {
        HeroView hero = heroTurnStartGA.Hero != null ? heroTurnStartGA.Hero : HeroView;
        activeHero = hero;
        CardSystem.Instance.SetActiveHero(hero);

        CheckStartOfTurnStatusEffects(hero);
        EnemySystem.Instance.RefreshAttackTexts();

        Debug.Log("Hero Turn Start");
        DrawCardsGA drawCardsGA = new(freshHandCardCount);
        ActionSystem.Instance.AddReaction(drawCardsGA);
    }

    //Status effects that resolve when this hero's turn starts.
    private void CheckStartOfTurnStatusEffects(HeroView hero)
    {
        int poisonStacks = hero.GetStatusEffectStacks(StatusEffectType.POISON);
        if (poisonStacks > 0)
        { 
            ApplyPoisonGA applyPoisonGA = new(poisonStacks, hero);
            ActionSystem.Instance.AddReaction(applyPoisonGA);
        }

        int bleedStacks = hero.GetStatusEffectStacks(StatusEffectType.BLEED);
        if (bleedStacks > 0)
        {
            hero.RemoveStatusEffect(StatusEffectType.BLEED, 1);
        }

        int weakStacks = hero.GetStatusEffectStacks(StatusEffectType.WEAK);
        if (weakStacks > 0)
        {
            hero.RemoveStatusEffect(StatusEffectType.WEAK, 1);
        }

        int vulnerableStacks = hero.GetStatusEffectStacks(StatusEffectType.VULNERABLE);
        if (vulnerableStacks > 0)
        {
            hero.RemoveStatusEffect(StatusEffectType.VULNERABLE, 1);
        }

        int surgeStacks = hero.GetStatusEffectStacks(StatusEffectType.SURGE);
        if (surgeStacks > 0)
        {
            hero.RemoveStatusEffect(StatusEffectType.SURGE, surgeStacks);
        }

        int reinforceStacks = hero.GetStatusEffectStacks(StatusEffectType.REINFORCE);
        if (reinforceStacks > 0)
        {
            hero.RemoveStatusEffect(StatusEffectType.REINFORCE, reinforceStacks);
        }

        int regenerationStacks = hero.GetStatusEffectStacks(StatusEffectType.REGENERATION);
        if (regenerationStacks > 0)
        {
            ApplyRegenerationGA applyRegenerationGA = new(regenerationStacks, hero);
            ActionSystem.Instance.AddReaction(applyRegenerationGA);
        }

        int platingStacks = hero.GetStatusEffectStacks(StatusEffectType.PLATING);
        if (platingStacks > 0)
        {
            ApplyPlatingGA applyPlatingGA = new(platingStacks, hero);
            ActionSystem.Instance.AddReaction(applyPlatingGA);
        }

        int thornsStacks = hero.GetStatusEffectStacks(StatusEffectType.THORNS);
        if (thornsStacks > 0)
        {
            hero.RemoveStatusEffect(StatusEffectType.THORNS, thornsStacks);
        }

        int swiftStacks = hero.GetStatusEffectStacks(StatusEffectType.SWIFT);
        if (swiftStacks > 0)
        {
            hero.RemoveStatusEffect(StatusEffectType.SWIFT, 1);
            if (hero.GetStatusEffectStacks(StatusEffectType.SWIFT) <= 0)
            {
                ActionBarSystem.Instance.RefreshAfterSwiftEnded();
            }
        }
    }

    private IEnumerator KillHeroPerformer(KillHeroGA killHeroGA)
    {
        if (activeHero == killHeroGA.HeroView)
        {
            activeHero = null;
        }

        EnemySystem.Instance.RefreshAttackTexts();
        yield return heroBoardView.RemoveHero(killHeroGA.HeroView);
    }
}
