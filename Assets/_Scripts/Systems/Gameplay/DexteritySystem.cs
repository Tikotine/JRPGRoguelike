using UnityEngine;

public class DexteritySystem : Singleton<DexteritySystem>
{
    [SerializeField] private GameObject dexterityVFX;

    public void SpawnDexterityVFX(Vector3 position)
    {
        if (dexterityVFX == null)
        {
            return;
        }

        Instantiate(dexterityVFX, position, Quaternion.identity);
    }
}
