using UnityEngine;

// One boss that can be rolled for this act.
[System.Serializable]
public class MapBoss
{
    [SerializeField] private string bossName = "Boss";

    public string BossName => string.IsNullOrWhiteSpace(bossName) ? "Boss" : bossName;
}
