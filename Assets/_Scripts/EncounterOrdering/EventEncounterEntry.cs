using UnityEngine;

// One event prefab that can be rolled into an act queue. Events are shown from these prefabs later.
[System.Serializable]
public class EventEncounterEntry
{
    [SerializeField] private GameObject eventPrefab;
    [SerializeField] private float weight = 1f;

    public GameObject EventPrefab => eventPrefab;
    public float Weight => weight;
}
