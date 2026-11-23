using UnityEngine;

public class WeakSystem : Singleton<WeakSystem>
{
    [SerializeField] private GameObject weakVFX;

    public void SpawnWeakVFX(Vector3 position)
    {
        if (weakVFX == null)
        {
            return;
        }

        Instantiate(weakVFX, position, Quaternion.identity);
    }
}
