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
        SetupBase(enemyData.Health, enemyData.Image, enemyData.Speed, enemyData.ActionBarImage);
    }

    public void UpdateAttackText()
    {
        int damage = GetDamageAfterWeak(GetDamageAfterStrength(AttackPower));
        HeroView hero = HeroSystem.Instance != null ? HeroSystem.Instance.HeroView : null;
        if (hero != null)
        {
            damage = hero.GetDamageAfterVulnerable(damage);
        }

        attackText.text = "ATK: " + damage;
    }
}
