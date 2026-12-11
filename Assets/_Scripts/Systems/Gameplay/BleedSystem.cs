using UnityEngine;

public class BleedSystem : Singleton<BleedSystem>
{
    [SerializeField] private GameObject bleedVFX;

    public void SpawnBleedVFX(Vector3 position)
    {
        if (bleedVFX == null)
        {
            return;
        }

        Instantiate(bleedVFX, position, Quaternion.identity);
    }
}
