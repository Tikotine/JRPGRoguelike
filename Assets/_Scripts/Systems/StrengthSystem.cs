using UnityEngine;

public class StrengthSystem : Singleton<StrengthSystem>
{
    [SerializeField] private GameObject strengthVFX;

    public void SpawnStrengthVFX(Vector3 position)
    {
        if (strengthVFX == null)
        {
            return;
        }

        Instantiate(strengthVFX, position, Quaternion.identity);
    }
}
