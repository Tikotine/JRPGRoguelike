using UnityEngine;

public class ManualTargetSystem : Singleton<ManualTargetSystem>
{
    [SerializeField] private ArrowView arrowView;
    [SerializeField] private LayerMask targetLayerMask;

    //Activate and set positon of arrow
    public void StartTargeting(Vector3 startPosition)
    {
        Debug.Log("Manual Target Start");
        arrowView.gameObject.SetActive(true);
        arrowView.SetupArrow(startPosition);
    }

    public EnemyView EndTargeting()
    {
        Debug.Log("Manual Target End");
        arrowView.gameObject.SetActive(false);

        Camera mainCamera = Camera.main;
        if (mainCamera == null || PlayerInput.Instance == null)
        {
            return null;
        }

        //The cursor is the aim point. A world-forward ray from the drag plane misses once the camera is tilted, so release only landed on the enemy closest to that plane.
        Ray ray = mainCamera.ScreenPointToRay(PlayerInput.Instance.GetPointerScreenPosition());
        if (Physics.Raycast(ray, out RaycastHit hit, 100f, targetLayerMask)
            && hit.collider != null)
        {
            EnemyView enemyView = hit.collider.GetComponentInParent<EnemyView>();
            if (enemyView != null)
            {
                return enemyView;
            }
        }

        return null;
    }
}
