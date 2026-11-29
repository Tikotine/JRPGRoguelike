using System.Collections.Generic;
using UnityEngine;

public class AllHeroesTM : TargetMode
{
    //RETURN A LIST OF ALL HEROES
    public override List<CombatantView> GetTargets(CombatantView caster)
    {
        return new(HeroSystem.Instance.Heroes);
    }
}
