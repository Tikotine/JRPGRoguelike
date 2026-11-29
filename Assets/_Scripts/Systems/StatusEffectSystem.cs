using UnityEngine;
using System.Collections;

public class StatusEffectSystem : MonoBehaviour
{
    private void OnEnable()
    {
        ActionSystem.AttachPerformer<AddStatusEffectGA>(AddStatusEffectPerformer);
    }

    private void OnDisable()
    {
        ActionSystem.DetachPerformer<AddStatusEffectGA>();
    }

    private IEnumerator AddStatusEffectPerformer(AddStatusEffectGA addStatusEffectGA)
    {
        //Go through each target and add the effect to the target
        foreach (var target in addStatusEffectGA.Targets)
        {
            target.AddStatusEffect(addStatusEffectGA.StatusEffectType, addStatusEffectGA.StackCount);
            if (addStatusEffectGA.StatusEffectType == StatusEffectType.WEAK)
            {
                WeakSystem.Instance.SpawnWeakVFX(target.transform.position);
            }
            if (addStatusEffectGA.StatusEffectType == StatusEffectType.VULNERABLE)
            {
                VulnerableSystem.Instance.SpawnVulnerableVFX(target.transform.position);
            }
            if (addStatusEffectGA.StatusEffectType == StatusEffectType.STRENGTH)
            {
                StrengthSystem.Instance.SpawnStrengthVFX(target.transform.position);
            }
            if (addStatusEffectGA.StatusEffectType == StatusEffectType.SURGE)
            {
                SurgeSystem.Instance.SpawnSurgeVFX(target.transform.position);
            }
            if (addStatusEffectGA.StatusEffectType == StatusEffectType.DEXTERITY)
            {
                DexteritySystem.Instance.SpawnDexterityVFX(target.transform.position);
            }
            if (addStatusEffectGA.StatusEffectType == StatusEffectType.REINFORCE)
            {
                ReinforceSystem.Instance.SpawnReinforceVFX(target.transform.position);
            }
            if (addStatusEffectGA.StatusEffectType == StatusEffectType.REGENERATION)
            {
                RegenerationSystem.Instance.SpawnRegenerationVFX(target.transform.position);
            }
            if (addStatusEffectGA.StatusEffectType == StatusEffectType.PLATING)
            {
                PlatingSystem.Instance.SpawnPlatingVFX(target.transform.position);
            }
            if (addStatusEffectGA.StatusEffectType == StatusEffectType.THORNS)
            {
                ThornsSystem.Instance.SpawnThornsVFX(target.transform.position);
            }
            if (addStatusEffectGA.StatusEffectType == StatusEffectType.SWIFT)
            {
                SwiftSystem.Instance.SpawnSwiftVFX(target.transform.position);
            }
            yield return null; //ADD VFX FOR ADDING STATUS EFFECTS HERE
        }
    }
}
