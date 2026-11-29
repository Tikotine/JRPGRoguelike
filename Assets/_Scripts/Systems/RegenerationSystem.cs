using UnityEngine;

public class RegenerationSystem : Singleton<RegenerationSystem>
{
    [SerializeField] private GameObject regenerationVFX;

    public void SpawnRegenerationVFX(Vector3 position)
    {
        if (regenerationVFX == null)
        {
            return;
        }

        Instantiate(regenerationVFX, position, Quaternion.identity);
    }
}
