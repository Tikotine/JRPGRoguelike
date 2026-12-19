using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Data/Combat Encounter")]
public class CombatEncounterData : ScriptableObject
{
    //Enemies loaded into the combat scene for this encounter. Order is the board slot order.
    [field: SerializeField] public List<EnemyData> EnemyDatas { get; private set; }
}
