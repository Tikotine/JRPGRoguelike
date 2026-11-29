using UnityEngine;

public class SurgeSystem : Singleton<SurgeSystem>
{
    [SerializeField] private GameObject surgeVFX;

    public void SpawnSurgeVFX(Vector3 position)
    {
        if (surgeVFX == null)
        {
            return;
        }

        Instantiate(surgeVFX, position, Quaternion.identity);
    }
}
