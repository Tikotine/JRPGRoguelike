using System.Collections;
using UnityEngine;

public class EffectSystem : MonoBehaviour
{
    private void OnEnable()
    {
        ActionSystem.AttachPerformer<PerformEffectGA>(PerformEffectPerformer);
    }

    private void OnDisable()
    {
        ActionSystem.DetachPerformer<PerformEffectGA>();
    }

    //Performers
    private IEnumerator PerformEffectPerformer(PerformEffectGA performEffectGA)
    { 
        //Create a GameAction from the effects with the GetGameAction method
        //Caster is whoever played the effect, so an enemy move is not credited to the hero.
        CombatantView caster = performEffectGA.Caster != null ? performEffectGA.Caster : HeroSystem.Instance.HeroView;
        GameAction effectAction = performEffectGA.Effect.GetGameAction(performEffectGA.Targets, caster);
        ActionSystem.Instance.AddReaction(effectAction);
        yield return null;
    }
}
