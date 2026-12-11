using UnityEngine;

public class SwiftSystem : Singleton<SwiftSystem>
{
    [SerializeField] private GameObject swiftVFX;
    //50 means the character acts 50% faster, so the action value they wait is divided by 1.5.
    [SerializeField] private float turnSpeedIncreasePercent = 50f;

    public void SpawnSwiftVFX(Vector3 position)
    {
        if (swiftVFX == null)
        {
            return;
        }

        Instantiate(swiftVFX, position, Quaternion.identity);
    }

    public float GetTurnActionValue(float baseActionValue, CombatantView combatant)
    {
        if (combatant == null || combatant.GetStatusEffectStacks(StatusEffectType.SWIFT) <= 0)
        {
            return baseActionValue;
        }

        float speedMultiplier = 1f + turnSpeedIncreasePercent / 100f;
        if (speedMultiplier <= 0f)
        {
            return baseActionValue;
        }

        return baseActionValue / speedMultiplier;
    }
}
