using System.Collections;
using UnityEngine;

public class PlatingSystem : Singleton<PlatingSystem>
{
    [SerializeField] private GameObject platingVFX;

    private void OnEnable()
    {
        ActionSystem.AttachPerformer<ApplyPlatingGA>(ApplyPlatingPerformer);
    }

    private void OnDisable()
    {
        ActionSystem.DetachPerformer<ApplyPlatingGA>();
    }

    public void SpawnPlatingVFX(Vector3 position)
    {
        if (platingVFX == null)
        {
            return;
        }

        Instantiate(platingVFX, position, Quaternion.identity);
    }

    private IEnumerator ApplyPlatingPerformer(ApplyPlatingGA applyPlatingGA)
    {
        CombatantView target = applyPlatingGA.Target;
        SpawnPlatingVFX(target.transform.position);
        target.AddStatusEffect(StatusEffectType.ARMOR, applyPlatingGA.ArmorAmount);
        target.RemoveStatusEffect(StatusEffectType.PLATING, 1);
        yield return new WaitForSeconds(1f);
    }
}
