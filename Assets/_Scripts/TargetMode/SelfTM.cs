using System.Collections.Generic;
using UnityEngine;

public class SelfTM : TargetMode
{
    //THE CASTER IS WHO PLAYED THE EFFECT. A HERO TARGETS THAT HERO. AN ENEMY TARGETS THAT ENEMY.
    public override List<CombatantView> GetTargets(CombatantView caster)
    {
        if (caster == null)
        {
            return new();
        }

        return new() { caster };
    }
}
