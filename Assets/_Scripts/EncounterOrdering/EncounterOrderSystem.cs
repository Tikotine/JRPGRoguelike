using System.Collections.Generic;
using UnityEngine;

// Builds the act queues when the map is generated, then hands out the next entry when a room is confirmed.
// Monster, Elite, Event, and Treasure rooms draw from these queues. The same seed that builds the map also builds the queues.
public class EncounterOrderSystem : Singleton<EncounterOrderSystem>
{
    [Header("Monster Easy Pool")]
    [Tooltip("The first monster encounters of the act are drawn from this pool.")]
    [SerializeField] private List<CombatEncounterEntry> easyMonsterPool = new();

    [Header("Monster Hard Pool")]
    [Tooltip("Every monster encounter after the easy draws comes from this pool.")]
    [SerializeField] private List<CombatEncounterEntry> hardMonsterPool = new();

    [Header("Elite Pool")]
    [SerializeField] private List<CombatEncounterEntry> elitePool = new();

    [Header("Event Pool")]
    [Tooltip("Event rooms queue prefabs. The event screen is not shown yet.")]
    [SerializeField] private List<EventEncounterEntry> eventPool = new();

    [Header("Treasure Pool")]
    [Tooltip("Treasure rooms queue perks. The perk is given to the player later.")]
    [SerializeField] private List<TreasurePerkEntry> treasurePool = new();

    [Header("Monster Draws")]
    [Tooltip("How many monster encounters at the start of the act come from the easy pool. Default is 3.")]
    [SerializeField] private int easyMonsterEncounterCount = 3;

    private readonly Queue<CombatEncounterData> easyMonsterQueue = new();
    private readonly Queue<CombatEncounterData> hardMonsterQueue = new();
    private readonly Queue<CombatEncounterData> eliteQueue = new();
    private readonly Queue<GameObject> eventQueue = new();
    private readonly Queue<PerkData> treasureQueue = new();

    public CombatEncounterData CurrentCombatEncounter { get; private set; }
    public GameObject CurrentEventPrefab { get; private set; }
    public PerkData CurrentTreasurePerk { get; private set; }
    // Rolled once when the encounter is drawn. Reward screens can read these after combat.
    public int CurrentXpReward { get; private set; }
    public int CurrentGoldReward { get; private set; }

    private System.Random rewardRandom;

    // Leaves === SYSTEMS === at runtime so the drawn encounter can still be read after the combat scene loads.
    protected override void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        transform.SetParent(null);
        base.Awake();
        DontDestroyOnLoad(gameObject);
    }

    // Monster, Elite, Event, and Treasure rooms draw from queues built with the map seed.
    // Each pool entry has a weight. A roll compares each weight to the remaining total.
    // An encounter, event, or perk cannot be queued more than once in an act.
    // The first easyMonsterEncounterCount monster draws come from the easy pool. Default is 3.
    // Later monster draws come from the hard pool.
    // Event rooms queue prefabs. Those prefabs are not shown yet.
    // Treasure rooms queue perks. The perk is given later.
    public void BuildQueues(MapGraph map, System.Random random)
    {
        easyMonsterQueue.Clear();
        hardMonsterQueue.Clear();
        eliteQueue.Clear();
        eventQueue.Clear();
        treasureQueue.Clear();
        CurrentCombatEncounter = null;
        CurrentEventPrefab = null;
        CurrentTreasurePerk = null;
        CurrentXpReward = 0;
        CurrentGoldReward = 0;
        rewardRandom = random;

        if (map == null || random == null)
        {
            Debug.LogError("EncounterOrderSystem cannot build queues without a map and a seed.");
            return;
        }

        int monsterRooms = CountRooms(map, MapLocation.MONSTER);
        int eliteRooms = CountRooms(map, MapLocation.ELITE);
        int eventRooms = CountRooms(map, MapLocation.EVENT);
        int treasureRooms = CountRooms(map, MapLocation.TREASURE);

        int easyCount = easyMonsterEncounterCount < 0 ? 0 : easyMonsterEncounterCount;
        if (easyCount > monsterRooms)
        {
            easyCount = monsterRooms;
        }

        int hardCount = monsterRooms - easyCount;

        List<CombatEncounterData> easyMonsters = EncounterQueueBuilder.BuildCombatQueue(easyMonsterPool, easyCount, random, "Easy monster pool");
        HashSet<CombatEncounterData> usedMonsters = new(easyMonsters);
        FillQueue(easyMonsterQueue, easyMonsters);
        FillQueue(hardMonsterQueue, EncounterQueueBuilder.BuildCombatQueue(hardMonsterPool, hardCount, random, "Hard monster pool", usedMonsters));
        FillQueue(eliteQueue, EncounterQueueBuilder.BuildCombatQueue(elitePool, eliteRooms, random, "Elite pool"));

        // Event prefabs are authored later. An empty pool is left unused until those prefabs exist.
        if (HasEventEntries())
        {
            FillQueue(eventQueue, EncounterQueueBuilder.BuildEventQueue(eventPool, eventRooms, random, "Event pool"));
        }

        FillQueue(treasureQueue, EncounterQueueBuilder.BuildPerkQueue(treasurePool, treasureRooms, random, "Treasure pool"));

        Debug.Log("Encounter queues built. Easy monsters: " + easyMonsterQueue.Count + ", hard monsters: " + hardMonsterQueue.Count + ", elites: " + eliteQueue.Count + ", events: " + eventQueue.Count + ", treasures: " + treasureQueue.Count + ".");
    }

    // The first monster rooms confirmed in the act take the easy queue. After that the hard queue is used.
    public CombatEncounterData DrawMonsterEncounter()
    {
        CombatEncounterData encounter = null;
        if (easyMonsterQueue.Count > 0)
        {
            encounter = easyMonsterQueue.Dequeue();
        }
        else if (hardMonsterQueue.Count > 0)
        {
            encounter = hardMonsterQueue.Dequeue();
        }

        CurrentCombatEncounter = encounter;
        RollCombatRewards(encounter);
        if (encounter == null)
        {
            Debug.LogError("No monster encounter is left in the act queues.");
        }

        return encounter;
    }

    public CombatEncounterData DrawEliteEncounter()
    {
        CombatEncounterData encounter = eliteQueue.Count > 0 ? eliteQueue.Dequeue() : null;
        CurrentCombatEncounter = encounter;
        RollCombatRewards(encounter);
        if (encounter == null)
        {
            Debug.LogError("No elite encounter is left in the act queue.");
        }

        return encounter;
    }

    // Rolls XP and gold from the encounter ranges. Later systems read CurrentXpReward and CurrentGoldReward.
    private void RollCombatRewards(CombatEncounterData encounter)
    {
        CurrentXpReward = 0;
        CurrentGoldReward = 0;
        if (encounter == null)
        {
            return;
        }

        if (encounter.XpRewardRange != null)
        {
            CurrentXpReward = encounter.XpRewardRange.Roll(rewardRandom);
        }

        if (encounter.GoldRewardRange != null)
        {
            CurrentGoldReward = encounter.GoldRewardRange.Roll(rewardRandom);
        }
    }

    public GameObject DrawEventPrefab()
    {
        GameObject eventPrefab = eventQueue.Count > 0 ? eventQueue.Dequeue() : null;
        CurrentEventPrefab = eventPrefab;
        if (eventPrefab == null)
        {
            Debug.Log("No event prefab is queued yet.");
        }

        return eventPrefab;
    }

    public PerkData DrawTreasurePerk()
    {
        PerkData perk = treasureQueue.Count > 0 ? treasureQueue.Dequeue() : null;
        CurrentTreasurePerk = perk;
        if (perk == null)
        {
            Debug.LogError("No treasure perk is left in the act queue.");
        }

        return perk;
    }

    private bool HasEventEntries()
    {
        if (eventPool == null)
        {
            return false;
        }

        foreach (EventEncounterEntry entry in eventPool)
        {
            if (entry != null && entry.EventPrefab != null && entry.Weight > 0f)
            {
                return true;
            }
        }

        return false;
    }

    private static void FillQueue<T>(Queue<T> queue, List<T> items)
    {
        foreach (T item in items)
        {
            queue.Enqueue(item);
        }
    }

    private static int CountRooms(MapGraph map, MapLocation location)
    {
        int count = 0;
        foreach (MapRoom room in map.Rooms)
        {
            if (room != null && room.Location == location)
            {
                count++;
            }
        }

        return count;
    }
}
