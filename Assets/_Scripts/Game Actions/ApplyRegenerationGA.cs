using UnityEngine;

public class ApplyRegenerationGA : GameAction
{
    //THIS WILL NOT APPLY THE STATUS EFFECT BUT ONLY EXECUTE THE REGENERATION EFFECT
    //APPLYING THE STATUS EFFECT WILL BE DONE THROUGH THE ADD STATUS EFFECT GA
    public int HealAmount { get; private set; }
    public CombatantView Target { get; private set; }
    public ApplyRegenerationGA(int healAmount, CombatantView target)
    {
        HealAmount = healAmount;
        Target = target;
    }
}
