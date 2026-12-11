using UnityEngine;

// Weights for a random room. The sliders do not have to sum to 100. A roll compares each value to the total.
[System.Serializable]
public class MapLocationOdds
{
    [Range(0f, 100f)] [SerializeField] private float monster = 45f;
    [Range(0f, 100f)] [SerializeField] private float eventRoom = 22f;
    [Range(0f, 100f)] [SerializeField] private float elite = 16f;
    [Range(0f, 100f)] [SerializeField] private float town = 12f;
    [Range(0f, 100f)] [SerializeField] private float shop = 5f;
    [Range(0f, 100f)] [SerializeField] private float treasure = 0f;

    public float Weight(MapLocation location)
    {
        switch (location)
        {
            case MapLocation.MONSTER:
                return monster;
            case MapLocation.EVENT:
                return eventRoom;
            case MapLocation.ELITE:
                return elite;
            case MapLocation.TOWN:
                return town;
            case MapLocation.SHOP:
                return shop;
            case MapLocation.TREASURE:
                return treasure;
            default:
                return 0f;
        }
    }

    public float Total => monster + eventRoom + elite + town + shop + treasure;
}
