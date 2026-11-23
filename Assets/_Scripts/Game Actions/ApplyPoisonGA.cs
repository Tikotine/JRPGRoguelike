using UnityEngine;

public class ApplyPoisonGA : GameAction
{
    //THIS WILL NOT APPLY THE STATUS EFFECT BUT ONLY EXECUTE THE POISON EFFECT
    //APPLYING THE STATUS EFFECT WILL BE DONE THROUGH THE ADD STATUS EFFECT GA
    public int PoisonDamage { get; private set; }
    public CombatantView Target { get; private set; }
    public ApplyPoisonGA(int poisonDamage, CombatantView target)
    {
        PoisonDamage = poisonDamage;
        Target = target;
    }
}
