using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public abstract class Effect
{
    //Able to be editted in the inspector and hold data for things like the targeting model
    //Creates a gameaction to perform the effect
    //Used when this effect is the card's manual target. HERO only hits heroes. ENEMY only hits enemies.
    [SerializeField] private ManualTargetSide manualTargetSide = ManualTargetSide.ENEMY;
    public ManualTargetSide ManualTargetSide => manualTargetSide;

    public abstract GameAction GetGameAction(List<CombatantView> targets, CombatantView caster);

}
