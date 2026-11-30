using TMPro;
using UnityEngine;

public class EnemyView : CombatantView
{
    [SerializeField] private TMP_Text attackText;
    public int AttackPower { get; set; }
    public EnemyData Data { get; private set; }

    public void Setup(EnemyData enemyData)
    {
        Data = enemyData;
        AttackPower = enemyData.AttackPower;
        UpdateAttackText();
        SetupBase(enemyData.Health, enemyData.MaxHealth, enemyData.Image, enemyData.Speed, enemyData.ActionBarImage);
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

    public void UpdateAttackText()
    {
        HeroView hero = HeroSystem.Instance != null ? HeroSystem.Instance.HeroView : null;
        int damage = GetDamageAfterStatusEffects(AttackPower, this, hero);

        attackText.text = "ATK: " + damage;
    }
}
