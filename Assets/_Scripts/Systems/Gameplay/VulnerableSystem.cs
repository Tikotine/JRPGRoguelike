using UnityEngine;

public class VulnerableSystem : Singleton<VulnerableSystem>
{
    [SerializeField] private GameObject vulnerableVFX;

    public void SpawnVulnerableVFX(Vector3 position)
    {
        if (vulnerableVFX == null)
        {
            return;
        }

        Instantiate(vulnerableVFX, position, Quaternion.identity);
    }
}
