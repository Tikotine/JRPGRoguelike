using System.Collections;
using UnityEngine;

public class DamageSystem : MonoBehaviour
{
    [SerializeField] private GameObject damageVFX;

    private void OnEnable()
    {
        ActionSystem.AttachPerformer<DealDamageGA>(DealDamagePerformer);
    }
    private void OnDisable()
    {
        ActionSystem.DetachPerformer<DealDamageGA>();
    }
    private IEnumerator DealDamagePerformer(DealDamageGA dealDamageGA)
    {
        //Loop through each target and deal damage
        int damage = dealDamageGA.Amount;
        if (dealDamageGA.Caster != null)
        {
            damage = dealDamageGA.Caster.GetDamageAfterStrength(damage);
            damage = dealDamageGA.Caster.GetDamageAfterWeak(damage);
        }
        foreach (var target in dealDamageGA.Targets)
        {
            target.Damage(target.GetDamageAfterVulnerable(damage));

            Instantiate(damageVFX, target.transform.position, Quaternion.identity); //HIT MARKERS
            yield return new WaitForSeconds(0.15f); //WAIT AFTER THE ATTACK. CHANGE LATER

            if (target.CurrentHealth <= 0)  //If no health
            {
                if (target is EnemyView enemyView)
                {
                    //Spawn KillEnemyGA
                    KillEnemyGA killEnemyGA = new(enemyView);
                    ActionSystem.Instance.AddReaction(killEnemyGA);
                }

                else if (target is HeroView heroView)
                {
                    //Player hero view death
                    //If no more hero views trigger game over
                    KillHeroGA killHeroGA = new(heroView);
                    ActionSystem.Instance.AddReaction(killHeroGA);
                }
            }
        }
    }
}
