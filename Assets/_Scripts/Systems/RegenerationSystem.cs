using System.Collections;
using UnityEngine;

public class RegenerationSystem : Singleton<RegenerationSystem>
{
    [SerializeField] private GameObject regenerationVFX;

    private void OnEnable()
    {
        ActionSystem.AttachPerformer<ApplyRegenerationGA>(ApplyRegenerationPerformer);
    }

    private void OnDisable()
    {
        ActionSystem.DetachPerformer<ApplyRegenerationGA>();
    }

    public void SpawnRegenerationVFX(Vector3 position)
    {
        if (regenerationVFX == null)
        {
            return;
        }

        Instantiate(regenerationVFX, position, Quaternion.identity);
    }

    private IEnumerator ApplyRegenerationPerformer(ApplyRegenerationGA applyRegenerationGA)
    {
        CombatantView target = applyRegenerationGA.Target;
        SpawnRegenerationVFX(target.transform.position);
        target.Heal(applyRegenerationGA.HealAmount);
        target.RemoveStatusEffect(StatusEffectType.REGENERATION, 1);
        yield return new WaitForSeconds(1f);
    }
}
