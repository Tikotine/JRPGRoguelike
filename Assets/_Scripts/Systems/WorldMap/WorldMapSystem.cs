using System.Collections.Generic;
using UnityEngine;

// Builds the act map, then asks the creator to draw it.
public class WorldMapSystem : Singleton<WorldMapSystem>
{
    [Header("Map Template")]
    [SerializeField] private int floorCount = 15;
    [SerializeField] private int columnCount = 5;
    [Tooltip("How many paths are traced from the first floor. Slay the Spire traces six. The first two must start on different rooms.")]
    [SerializeField] private int pathCount = 6;
    [Tooltip("X is the column from the left, starting at 0. Y is the floor, starting at 1. A listed cell never receives a room.")]
    [SerializeField] private List<Vector2Int> closedCells = new();

    [Header("Fixed Floors")]
    [SerializeField] private int monsterFloor = 1;
    [SerializeField] private int treasureFloor = 9;
    [SerializeField] private int townFloor = 15;

    [Header("Location Rules")]
    [Tooltip("Elite and Town cannot be placed below this floor.")]
    [SerializeField] private int eliteAndTownMinFloor = 6;
    [Tooltip("Town cannot be placed on this floor.")]
    [SerializeField] private int noTownFloor = 14;

    [Header("Boss")]
    [Tooltip("Every room left on this floor connects to the boss. 15 on the default map.")]
    [SerializeField] private int bossConnectionFloor = 15;
    [SerializeField] private List<MapBoss> actBosses = new();

    [Header("Location Odds")]
    [SerializeField] private MapLocationOdds locationOdds = new();

    [Header("Seed")]
    [Tooltip("0 rolls a new map each time. Any other number rebuilds the same map.")]
    [SerializeField] private int seed;

    public MapGraph Map { get; private set; }

    private void Start()
    {
        GenerateMap();
    }

    public void GenerateMap()
    {
        int safePathCount = pathCount < 1 ? 1 : pathCount;
        MapTemplate template = new(floorCount, columnCount, closedCells);

        // A loaded save keeps the run on one map. With no slot open, the inspector seed is used.
        int runSeed = seed;
        if (SaveLoadSystem.Instance != null && SaveLoadSystem.Instance.HasLoadedSlot)
        {
            runSeed = SaveLoadSystem.Instance.RunSeed;
        }

        System.Random random = runSeed == 0 ? new System.Random() : new System.Random(runSeed);

        Map = MapPathGenerator.Generate(template, safePathCount, random);
        MapLocationRules rules = new(monsterFloor, treasureFloor, townFloor, eliteAndTownMinFloor, noTownFloor);
        MapLocationAssigner.Assign(Map, rules, locationOdds, random);
        AttachBoss(template, random);
        MapLocationAssigner.LogBrokenRules(Map, rules);

        // The same seed that built the map also builds the encounter queues for this act.
        if (EncounterOrderSystem.Instance == null)
        {
            Debug.LogError("EncounterOrderSystem is missing.");
        }
        else
        {
            EncounterOrderSystem.Instance.BuildQueues(Map, random);
        }

        if (WorldMapCreator.Instance == null)
        {
            Debug.LogError("WorldMapCreator is missing.");
            return;
        }

        WorldMapCreator.Instance.Show(Map);
    }

    // The boss is an extra room added after the paths and the locations. A random boss is taken from this act's list.
    // Every room still on the boss floor is connected to it.
    private void AttachBoss(MapTemplate template, System.Random random)
    {
        string bossName = "Boss";
        if (actBosses != null && actBosses.Count > 0)
        {
            MapBoss boss = actBosses[random.Next(actBosses.Count)];
            if (boss != null)
            {
                bossName = boss.BossName;
            }
        }

        int sourceFloor = bossConnectionFloor;
        if (sourceFloor < 1 || sourceFloor > template.FloorCount)
        {
            sourceFloor = template.FloorCount;
        }

        int bossColumn = (template.ColumnCount - 1) / 2;
        MapRoom bossRoom = new(sourceFloor + 1, bossColumn, true);
        bossRoom.Assign(MapLocation.BOSS, true);
        bossRoom.SetBossName(bossName);
        Map.BossRoom = bossRoom;
        Map.Rooms.Add(bossRoom);

        foreach (MapRoom room in Map.Rooms)
        {
            if (room != bossRoom && room.Floor == sourceFloor)
            {
                MapGraph.Connect(Map, room, bossRoom);
            }
        }

        Debug.Log("World map generated. Boss: " + bossName);
    }
}
