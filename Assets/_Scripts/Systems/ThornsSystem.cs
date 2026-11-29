using UnityEngine;

public class ThornsSystem : Singleton<ThornsSystem>
{
    [SerializeField] private GameObject thornsVFX;

    public void SpawnThornsVFX(Vector3 position)
    {
        if (thornsVFX == null)
        {
            return;
        }

        Instantiate(thornsVFX, position, Quaternion.identity);
    }
}
