using UnityEngine;
using System.Collections.Generic;

public class PerformEffectGA : GameAction
{
    public Effect Effect { get; set; }
    public List<CombatantView> Targets { get; set; }
    public CombatantView Caster { get; private set; }

    //Holds the effect we want to perform, who it hits, and who played it. A card passes the hero. An enemy move passes that enemy.
    public PerformEffectGA(Effect effect, List<CombatantView> targets, CombatantView caster)
    { 
        Effect = effect;
        Targets = targets == null ? null : new(targets);    //From the NoTM set property to null if the list is null
        Caster = caster;
    }
}
