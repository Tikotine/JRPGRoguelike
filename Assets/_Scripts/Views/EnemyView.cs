using TMPro;
using UnityEngine;

public class EnemyView : CombatantView
{
    [SerializeField] private TMP_Text attackText;
    public int AttackPower { get; set; }
    public EnemyData Data { get; private set; }

    //Which entry in EnemyData.Moves this copy will play next. Two views can share one asset and still sit on different turns.
    private int moveIndex;

    public void Setup(EnemyData enemyData)
    {
        Data = enemyData;
        AttackPower = enemyData.AttackPower;
        UpdateAttackText();
        SetupBase(enemyData.Health, enemyData.MaxHealth, enemyData.Image, enemyData.Speed, enemyData.ActionBarImage);
        moveIndex = 0;
    }

    public bool HasMoves
    {
        get
        {
            return Data != null && Data.Moves != null && Data.Moves.Count > 0;
        }
    }

    //The move this copy plays on its next turn. Reads the shared list. Does not change it.
    public EnemyMove CurrentMove
    {
        get
        {
            if (!HasMoves)
            {
                return null;
            }

            return Data.Moves[moveIndex];
        }
    }

    //Step forward after this turn commits to CurrentMove. Wraps so the sequence repeats.
    public void AdvanceMove()
    {
        if (!HasMoves)
        {
            return;
        }

        moveIndex = (moveIndex + 1) % Data.Moves.Count;
    }

    public void UpdateAttackText()
    {
        HeroView hero = HeroSystem.Instance != null ? HeroSystem.Instance.HeroView : null;
        int damage = GetDamageAfterStatusEffects(AttackPower, this, hero);

        attackText.text = "ATK: " + damage;
    }
}
