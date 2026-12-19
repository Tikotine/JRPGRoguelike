using System.Collections.Generic;
using UnityEngine;

// Builds a seeded queue from a weighted pool. Each entry is rolled, then removed, so it cannot appear twice in the same act.
public static class EncounterQueueBuilder
{
    public static List<CombatEncounterData> BuildCombatQueue(List<CombatEncounterEntry> pool, int count, System.Random random, string poolName)
    {
        return BuildCombatQueue(pool, count, random, poolName, null);
    }

    public static List<CombatEncounterData> BuildCombatQueue(List<CombatEncounterEntry> pool, int count, System.Random random, string poolName, HashSet<CombatEncounterData> excluded)
    {
        List<CombatEncounterData> remainingItems = new();
        List<float> remainingWeights = new();
        HashSet<CombatEncounterData> seen = new();

        if (pool != null)
        {
            foreach (CombatEncounterEntry entry in pool)
            {
                if (entry == null || entry.Encounter == null || entry.Weight <= 0f)
                {
                    continue;
                }

                if (excluded != null && excluded.Contains(entry.Encounter))
                {
                    continue;
                }

                if (!seen.Add(entry.Encounter))
                {
                    continue;
                }

                remainingItems.Add(entry.Encounter);
                remainingWeights.Add(entry.Weight);
            }
        }

        return DrawUnique(remainingItems, remainingWeights, count, random, poolName);
    }

    public static List<GameObject> BuildEventQueue(List<EventEncounterEntry> pool, int count, System.Random random, string poolName)
    {
        List<GameObject> remainingItems = new();
        List<float> remainingWeights = new();
        HashSet<GameObject> seen = new();

        if (pool != null)
        {
            foreach (EventEncounterEntry entry in pool)
            {
                if (entry == null || entry.EventPrefab == null || entry.Weight <= 0f)
                {
                    continue;
                }

                if (!seen.Add(entry.EventPrefab))
                {
                    continue;
                }

                remainingItems.Add(entry.EventPrefab);
                remainingWeights.Add(entry.Weight);
            }
        }

        return DrawUnique(remainingItems, remainingWeights, count, random, poolName);
    }

    public static List<PerkData> BuildPerkQueue(List<TreasurePerkEntry> pool, int count, System.Random random, string poolName)
    {
        List<PerkData> remainingItems = new();
        List<float> remainingWeights = new();
        HashSet<PerkData> seen = new();

        if (pool != null)
        {
            foreach (TreasurePerkEntry entry in pool)
            {
                if (entry == null || entry.Perk == null || entry.Weight <= 0f)
                {
                    continue;
                }

                if (!seen.Add(entry.Perk))
                {
                    continue;
                }

                remainingItems.Add(entry.Perk);
                remainingWeights.Add(entry.Weight);
            }
        }

        return DrawUnique(remainingItems, remainingWeights, count, random, poolName);
    }

    // Each draw uses the remaining weights. The chosen entry is taken out so the act never queues it again.
    private static List<T> DrawUnique<T>(List<T> remainingItems, List<float> remainingWeights, int count, System.Random random, string poolName)
    {
        List<T> queue = new();
        if (count <= 0)
        {
            return queue;
        }

        if (remainingItems.Count == 0)
        {
            Debug.LogError(poolName + " has no entries to queue.");
            return queue;
        }

        int draws = count;
        if (draws > remainingItems.Count)
        {
            Debug.LogError(poolName + " has " + remainingItems.Count + " unique entries, but " + count + " rooms need a draw. Extra rooms will have nothing queued.");
            draws = remainingItems.Count;
        }

        for (int draw = 0; draw < draws; draw++)
        {
            int index = PickIndex(remainingWeights, random);
            if (index < 0)
            {
                break;
            }

            queue.Add(remainingItems[index]);
            remainingItems.RemoveAt(index);
            remainingWeights.RemoveAt(index);
        }

        return queue;
    }

    private static int PickIndex(List<float> weights, System.Random random)
    {
        float total = 0f;
        foreach (float weight in weights)
        {
            total += weight;
        }

        if (total <= 0f)
        {
            return -1;
        }

        double cursor = random.NextDouble() * total;
        for (int i = 0; i < weights.Count; i++)
        {
            cursor -= weights[i];
            if (cursor < 0d)
            {
                return i;
            }
        }

        return weights.Count - 1;
    }
}
