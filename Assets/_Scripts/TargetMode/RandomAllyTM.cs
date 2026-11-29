using System.Collections.Generic;
using UnityEngine;

public class RandomAllyTM : TargetMode
{
    //A HERO TARGETS A RANDOM HERO. AN ENEMY TARGETS A RANDOM ENEMY.
    //Always return a list so we get a uniform output of a list
    public override List<CombatantView> GetTargets(CombatantView caster)
    {
        if (caster is EnemyView)
        {
            CombatantView target = EnemySystem.Instance.Enemies[Random.Range(0, EnemySystem.Instance.Enemies.Count)];
            return new() { target };
        }

        CombatantView ally = HeroSystem.Instance.Heroes[Random.Range(0, HeroSystem.Instance.Heroes.Count)];
        return new() { ally };
    }
}
