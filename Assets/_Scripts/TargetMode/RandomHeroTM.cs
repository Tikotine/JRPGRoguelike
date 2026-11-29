using System.Collections.Generic;
using UnityEngine;

public class RandomHeroTM : TargetMode
{
    //TAKE A RANDOM HERO AND RETURN IT IN A LIST
    //Always return a list so we get a uniform output of a list
    public override List<CombatantView> GetTargets(CombatantView caster)
    {
        CombatantView target = HeroSystem.Instance.Heroes[Random.Range(0, HeroSystem.Instance.Heroes.Count)];
        return new() { target };
    }
}
