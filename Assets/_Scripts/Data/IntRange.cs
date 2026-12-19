using UnityEngine;

// Inclusive min and max. The inspector can set both ends of the range.
[System.Serializable]
public class IntRange
{
    [SerializeField] private int min;
    [SerializeField] private int max;

    public int Min => min;
    public int Max => max;

    // Rolls one value from min to max. If max is below min, the two ends are swapped.
    public int Roll(System.Random random)
    {
        int low = min;
        int high = max;
        if (high < low)
        {
            int swap = low;
            low = high;
            high = swap;
        }

        if (random == null || low == high)
        {
            return low;
        }

        if (high == int.MaxValue)
        {
            return random.Next(low, high);
        }

        return random.Next(low, high + 1);
    }
}
