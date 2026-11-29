using System.Collections.Generic;
using UnityEngine;

public class AllOpponentsTM : TargetMode
{
    //A HERO TARGETS EVERY ENEMY. AN ENEMY TARGETS EVERY HERO.
    public override List<CombatantView> GetTargets(CombatantView caster)
    {
        if (caster is EnemyView)
        {
            return new(HeroSystem.Instance.Heroes);
        }

        return new(EnemySystem.Instance.Enemies);
    }
}
