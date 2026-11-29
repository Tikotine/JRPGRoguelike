using UnityEngine;

public class ReinforceSystem : Singleton<ReinforceSystem>
{
    [SerializeField] private GameObject reinforceVFX;

    public void SpawnReinforceVFX(Vector3 position)
    {
        if (reinforceVFX == null)
        {
            return;
        }

        Instantiate(reinforceVFX, position, Quaternion.identity);
    }
}
