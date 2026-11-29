using System.Collections.Generic;
using UnityEngine;

public class RandomOpponentTM : TargetMode
{
    //A HERO TARGETS A RANDOM ENEMY. AN ENEMY TARGETS A RANDOM HERO.
    //Always return a list so we get a uniform output of a list
    public override List<CombatantView> GetTargets(CombatantView caster)
    {
        if (caster is EnemyView)
        {
            CombatantView target = HeroSystem.Instance.Heroes[Random.Range(0, HeroSystem.Instance.Heroes.Count)];
            return new() { target };
        }

        CombatantView opponent = EnemySystem.Instance.Enemies[Random.Range(0, EnemySystem.Instance.Enemies.Count)];
        return new() { opponent };
    }
}
