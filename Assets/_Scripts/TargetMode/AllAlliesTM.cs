using System.Collections.Generic;
using UnityEngine;

public class AllAlliesTM : TargetMode
{
    //A HERO TARGETS EVERY HERO. AN ENEMY TARGETS EVERY ENEMY.
    public override List<CombatantView> GetTargets(CombatantView caster)
    {
        if (caster is EnemyView)
        {
            return new(EnemySystem.Instance.Enemies);
        }

        return new(HeroSystem.Instance.Heroes);
    }
}
