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
    }

    public void UpdateAttackText()
    {
        HeroView hero = HeroSystem.Instance != null ? HeroSystem.Instance.HeroView : null;
        int damage = GetDamageAfterStatusEffects(AttackPower, this, hero);

        attackText.text = "ATK: " + damage;
    }
}
