using System.Collections.Generic;
using UnityEngine;

//One turn in an enemy's sequence. Uses the same target mode and effect pairing as a card's other effects.
[System.Serializable]
public class EnemyMove
{
    [field: SerializeField] public List<AutoTargetEffect> Effects { get; private set; }
}
