using UnityEngine;

public class PlatingSystem : Singleton<PlatingSystem>
{
    [SerializeField] private GameObject platingVFX;

    public void SpawnPlatingVFX(Vector3 position)
    {
        if (platingVFX == null)
        {
            return;
        }

        Instantiate(platingVFX, position, Quaternion.identity);
    }
}
