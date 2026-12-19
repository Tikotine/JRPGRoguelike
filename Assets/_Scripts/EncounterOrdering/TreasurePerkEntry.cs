using UnityEngine;

// One perk that can be rolled into the treasure queue. The perk is given to the player later.
[System.Serializable]
public class TreasurePerkEntry
{
    [SerializeField] private PerkData perk;
    [SerializeField] private float weight = 1f;

    public PerkData Perk => perk;
    public float Weight => weight;
}
