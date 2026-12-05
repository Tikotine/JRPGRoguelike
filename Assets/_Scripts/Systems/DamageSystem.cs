using DG.Tweening;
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
        if (dealDamageGA.Caster is EnemyView attacker)
        {
            //Animate the attack
            Tween tween = attacker.transform.DOMoveX(attacker.transform.position.x - 1f, 0.15f);    //Move forward
            yield return tween.WaitForCompletion(); //Wait
            attacker.transform.DOMoveX(attacker.transform.position.x + 1f, 0.25f); //Move back
        }

        //Loop through each target and deal damage
        foreach (var target in dealDamageGA.Targets)
        {
            int damage = CombatantView.GetDamageAfterStatusEffects(dealDamageGA.Amount, dealDamageGA.Caster, target);
            target.Damage(damage);

            //Thorns deflects its stack count back to the attacker. This is not a new attack, so it does not deflect again.
            int thornsStacks = target.GetStatusEffectStacks(StatusEffectType.THORNS);
            CombatantView opponent = dealDamageGA.Caster;
            bool thornsDamagedAttacker = false;
            if (thornsStacks > 0 && opponent != null && opponent != target && opponent.CurrentHealth > 0)
            {
                opponent.Damage(thornsStacks);
                thornsDamagedAttacker = true;
            }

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

            if (thornsDamagedAttacker && opponent.CurrentHealth <= 0)
            {
                if (opponent is EnemyView thornsEnemy)
                {
                    KillEnemyGA killEnemyGA = new(thornsEnemy);
                    ActionSystem.Instance.AddReaction(killEnemyGA);
                }
                else if (opponent is HeroView thornsHero)
                {
                    KillHeroGA killHeroGA = new(thornsHero);
                    ActionSystem.Instance.AddReaction(killHeroGA);
                }
            }
        }
    }
}
