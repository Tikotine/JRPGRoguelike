using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Data/Enemy")]
public class EnemyData : ScriptableObject
{
    [field: SerializeField] public Sprite Image { get; private set; }
    [field: SerializeField] public Sprite ActionBarImage { get; private set; }
    [field: SerializeField] public int Health { get; private set; }
    [field: SerializeField] public int MaxHealth { get; private set; }
    [field: SerializeField] public int AttackPower { get; private set; }
    [field: SerializeField] public int Speed { get; private set; }

    //The turns this enemy cycles through. The list is shared. Each EnemyView stores its own place in it.
    [field: SerializeField] public List<EnemyMove> Moves { get; private set; }
}
