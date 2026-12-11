using UnityEngine;

public class ManualTargetSystem : Singleton<ManualTargetSystem>
{
    [SerializeField] private ArrowView arrowView;
    [SerializeField] private LayerMask enemyLayerMask;
    [SerializeField] private LayerMask heroLayerMask;

    //Activate and set positon of arrow
    public void StartTargeting(Vector3 startPosition)
    {
        Debug.Log("Manual Target Start");
        arrowView.gameObject.SetActive(true);
        arrowView.SetupArrow(startPosition);
    }

    public CombatantView EndTargeting(ManualTargetSide manualTargetSide)
    {
        Debug.Log("Manual Target End");
        arrowView.gameObject.SetActive(false);

        Camera mainCamera = Camera.main;
        if (mainCamera == null || PlayerInput.Instance == null)
        {
            return null;
        }

        //The cursor is the aim point. A world-forward ray from the drag plane misses once the camera is tilted, so release only landed on the enemy closest to that plane.
        //The effect's side picks the layer, so a hero card looks through enemies and an enemy card looks through heroes.
        LayerMask mask = manualTargetSide == ManualTargetSide.HERO ? heroLayerMask : enemyLayerMask;
        Ray ray = mainCamera.ScreenPointToRay(PlayerInput.Instance.GetPointerScreenPosition());
        if (Physics.Raycast(ray, out RaycastHit hit, 100f, mask)
            && hit.collider != null)
        {
            CombatantView combatantView = hit.collider.GetComponentInParent<CombatantView>();
            if (manualTargetSide == ManualTargetSide.HERO && combatantView is HeroView)
            {
                return combatantView;
            }

            if (manualTargetSide == ManualTargetSide.ENEMY && combatantView is EnemyView)
            {
                return combatantView;
            }
        }

        return null;
    }
}
