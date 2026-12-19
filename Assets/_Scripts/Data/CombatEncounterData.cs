using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Data/Combat Encounter")]
public class CombatEncounterData : ScriptableObject
{
    //Enemies loaded into the combat scene for this encounter. Order is the board slot order.
    [field: SerializeField] public List<EnemyData> EnemyDatas { get; private set; }

    // Inclusive XP given after this combat is won. The rolled value is stored on EncounterOrderSystem.
    [field: SerializeField] public IntRange XpRewardRange { get; private set; } = new();
    // Inclusive gold given after this combat is won. The rolled value is stored on EncounterOrderSystem.
    [field: SerializeField] public IntRange GoldRewardRange { get; private set; } = new();
}
