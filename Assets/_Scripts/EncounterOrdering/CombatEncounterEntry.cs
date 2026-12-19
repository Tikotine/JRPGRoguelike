using UnityEngine;

// One combat encounter that can be rolled into an act queue. A higher weight is rolled more often.
[System.Serializable]
public class CombatEncounterEntry
{
    [SerializeField] private CombatEncounterData encounter;
    [SerializeField] private float weight = 1f;

    public CombatEncounterData Encounter => encounter;
    public float Weight => weight;
}
