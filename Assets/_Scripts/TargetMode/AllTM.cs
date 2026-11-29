using System.Collections.Generic;
using UnityEngine;

public class AllTM : TargetMode
{
    //RETURN EVERY HERO AND EVERY ENEMY
    public override List<CombatantView> GetTargets(CombatantView caster)
    {
        List<CombatantView> targets = new();
        targets.AddRange(HeroSystem.Instance.Heroes);
        targets.AddRange(EnemySystem.Instance.Enemies);
        return targets;
    }
}
