using UnityEngine;

public class ApplyPlatingGA : GameAction
{
    //THIS WILL NOT APPLY THE STATUS EFFECT BUT ONLY EXECUTE THE PLATING EFFECT
    //APPLYING THE STATUS EFFECT WILL BE DONE THROUGH THE ADD STATUS EFFECT GA
    public int ArmorAmount { get; private set; }
    public CombatantView Target { get; private set; }
    public ApplyPlatingGA(int armorAmount, CombatantView target)
    {
        ArmorAmount = armorAmount;
        Target = target;
    }
}
