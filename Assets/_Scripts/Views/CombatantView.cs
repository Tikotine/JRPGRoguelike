using DG.Tweening;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CombatantView : MonoBehaviour
{
    [SerializeField] private TMP_Text healthText;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private StatusEffectsUI statusEffectsUI;
    public int MaxHealth { get; private set; }
    public int CurrentHealth { get; private set; }
    public int Speed { get; private set; }
    public Sprite ActionBarImage { get; private set; }
    //Honkai Star Rail base action value. Higher speed means a smaller value and an earlier turn.
    public float BaseActionValue => 10000f / Mathf.Max(Speed, 1);
    private Dictionary<StatusEffectType, int> statusEffects = new();

    protected void SetupBase(int health, int maxHealth, Sprite image, int speed, Sprite actionBarImage)
    {
        MaxHealth = maxHealth;
        CurrentHealth = health;
        if (CurrentHealth > MaxHealth)
        {
            CurrentHealth = MaxHealth;
        }
        Speed = speed;
        ActionBarImage = actionBarImage;
        spriteRenderer.sprite = image;
        UpdateHealthText();
        MatchTargetColliderToSprite();
    }

    //The prefab box is a small square on the pivot. These sprites are drawn away from that center, so size the box to the sprite's bounds.
    private void MatchTargetColliderToSprite()
    {
        if (!TryGetComponent(out BoxCollider boxCollider))
        {
            return;
        }

        Sprite sprite = spriteRenderer != null ? spriteRenderer.sprite : null;
        if (sprite == null)
        {
            return;
        }

        boxCollider.enabled = true;
        boxCollider.center = sprite.bounds.center;
        boxCollider.size = new Vector3(sprite.bounds.size.x, sprite.bounds.size.y, 0.05f);
    }

    private void UpdateHealthText()
    { 
        healthText.text = "HP: " + CurrentHealth;
    }

    public void Damage(int damageAmount)
    {
        //Armor Calculations
        int remainingDamage = damageAmount;
        int currentArmor = GetStatusEffectStacks(StatusEffectType.ARMOR);
        if (currentArmor > 0)
        {
            //Block Damage
            if (currentArmor >= damageAmount)
            {
                RemoveStatusEffect(StatusEffectType.ARMOR, remainingDamage);
                remainingDamage = 0;
            }

            //Calculate remaining damage
            else if (currentArmor < damageAmount)
            {
                RemoveStatusEffect(StatusEffectType.ARMOR, currentArmor);
                remainingDamage -= currentArmor;
            }
        }

        if (remainingDamage > 0)
        {
            //Health Calculations
            CurrentHealth -= remainingDamage;
            if (CurrentHealth < 0)
            {
                CurrentHealth = 0;
            }
        }

        //Bleed adds damage equal to its stacks whenever this character loses health, then plays its VFX.
        int bleedStacks = GetStatusEffectStacks(StatusEffectType.BLEED);
        if (remainingDamage > 0 && bleedStacks > 0)
        {
            CurrentHealth -= bleedStacks;
            if (CurrentHealth < 0)
            {
                CurrentHealth = 0;
            }

            BleedSystem.Instance.SpawnBleedVFX(transform.position);
        }

        //Game Feel
        transform.DOShakePosition(0.2f, 0.5f);  //Shake sprite on damage taken
        UpdateHealthText();
    }

    public void Heal(int healAmount)
    {
        CurrentHealth += healAmount;
        if (CurrentHealth > MaxHealth)
        {
            CurrentHealth = MaxHealth;
        }

        UpdateHealthText();
    }

    //Add a stack amt to a status type and update the UI
    public void AddStatusEffect(StatusEffectType type, int stackCount) 
    {
        bool gainedSwift = type == StatusEffectType.SWIFT && GetStatusEffectStacks(StatusEffectType.SWIFT) <= 0;

        if (type == StatusEffectType.ARMOR)
        {
            stackCount = GetBlockAfterStatusEffects(stackCount);
        }

        if (statusEffects.ContainsKey(type))
        {
            statusEffects[type] += stackCount;
        }

        else
        { 
            statusEffects.Add(type, stackCount);
        }

        statusEffectsUI.UpdateStatusEffectUI(type, GetStatusEffectStacks(type));
        RefreshEnemyAttackText(type);

        if (gainedSwift && ActionBarSystem.Instance != null)
        {
            ActionBarSystem.Instance.OnSwiftGained(this);
        }
    }

    //Remove a stack amount if we have the status effect type, and remove the type if there are no more stacks
    public void RemoveStatusEffect(StatusEffectType type, int stackCount)
    {
        if (statusEffects.ContainsKey(type))
        {
            statusEffects[type] -= stackCount;

            if (statusEffects[type] <= 0)
            { 
                statusEffects.Remove(type);
            }
        }

        statusEffectsUI.UpdateStatusEffectUI(type, GetStatusEffectStacks(type));
        RefreshEnemyAttackText(type);
    }

    //Dexterity and reinforce add their stack counts to block gained.
    public int GetBlockAfterStatusEffects(int amount)
    {
        return amount + GetStatusEffectStacks(StatusEffectType.DEXTERITY) + GetStatusEffectStacks(StatusEffectType.REINFORCE);
    }

    //Strength and surge add their stack counts. Weak then cuts that damage by 25%. Vulnerable makes the target take 50% more.
    public static int GetDamageAfterStatusEffects(int amount, CombatantView caster, CombatantView target)
    {
        int damage = amount;

        if (caster != null)
        {
            damage += caster.GetStatusEffectStacks(StatusEffectType.STRENGTH);
            damage += caster.GetStatusEffectStacks(StatusEffectType.SURGE);

            if (caster.GetStatusEffectStacks(StatusEffectType.WEAK) > 0)
            {
                damage = (int)System.Math.Round(damage * 0.75f, System.MidpointRounding.AwayFromZero);
            }
        }

        if (target != null && target.GetStatusEffectStacks(StatusEffectType.VULNERABLE) > 0)
        {
            damage = (int)System.Math.Round(damage * 1.5f, System.MidpointRounding.AwayFromZero);
        }

        return damage;
    }

    private void RefreshEnemyAttackText(StatusEffectType type)
    {
        if ((type == StatusEffectType.WEAK || type == StatusEffectType.STRENGTH || type == StatusEffectType.SURGE) && this is EnemyView enemyView)
        {
            enemyView.UpdateAttackText();
        }

        if (type == StatusEffectType.VULNERABLE && this is HeroView && EnemySystem.Instance != null)
        {
            EnemySystem.Instance.RefreshAttackTexts();
        }
    }

    public int GetStatusEffectStacks(StatusEffectType type)
    {
        if (statusEffects.ContainsKey(type))
        {
            return statusEffects[type];
        }

        else 
        {
            return 0;
        }
    }
}
