using TMPro;
using UnityEngine;

public class EnemyView : CombatantView
{
    [SerializeField] private TMP_Text attackText;
    public int AttackPower { get; set; }
    public EnemyData Data { get; private set; }
    private Mesh targetMesh;

    public void Setup(EnemyData enemyData)
    {
        Data = enemyData;
        AttackPower = enemyData.AttackPower;
        UpdateAttackText();
        SetupBase(enemyData.Health, enemyData.MaxHealth, enemyData.Image, enemyData.Speed, enemyData.ActionBarImage);
        MatchTargetColliderToSprite();
    }

    private void OnDestroy()
    {
        if (targetMesh == null)
        {
            return;
        }

        if (spriteRenderer != null && spriteRenderer.TryGetComponent(out MeshCollider meshCollider))
        {
            meshCollider.sharedMesh = null;
        }

        Destroy(targetMesh);
    }

    //The old box sits on the pivot and these sprites are drawn off to the side of a large texture. A mesh from the sprite follows the character you can see, and it stays with the sprite when a billboard turns it toward the camera.
    private void MatchTargetColliderToSprite()
    {
        if (!TryGetComponent(out BoxCollider boxCollider))
        {
            return;
        }

        Sprite sprite = spriteRenderer != null ? spriteRenderer.sprite : null;
        if (sprite == null)
        {
            return;
        }

        if (TryBuildSpriteMeshCollider(sprite))
        {
            boxCollider.enabled = false;
            return;
        }

        boxCollider.enabled = true;
        boxCollider.center = sprite.bounds.center;
        boxCollider.size = new Vector3(sprite.bounds.size.x, sprite.bounds.size.y, 0.05f);
    }

    private bool TryBuildSpriteMeshCollider(Sprite sprite)
    {
        Vector2[] spriteVertices = sprite.vertices;
        ushort[] spriteTriangles = sprite.triangles;
        if (spriteVertices == null || spriteTriangles == null || spriteVertices.Length == 0 || spriteTriangles.Length < 3)
        {
            return false;
        }

        int vertexCount = spriteVertices.Length;
        Vector3[] vertices = new Vector3[vertexCount * 2];
        for (int i = 0; i < vertexCount; i++)
        {
            Vector3 point = spriteVertices[i];
            vertices[i] = point + new Vector3(0f, 0f, -0.02f);
            vertices[vertexCount + i] = point + new Vector3(0f, 0f, 0.02f);
        }

        int[] triangles = new int[spriteTriangles.Length * 2];
        for (int i = 0; i < spriteTriangles.Length; i++)
        {
            triangles[i] = spriteTriangles[i];
        }

        for (int i = 0; i < spriteTriangles.Length; i += 3)
        {
            int flipped = spriteTriangles.Length + i;
            triangles[flipped] = spriteTriangles[i] + vertexCount;
            triangles[flipped + 1] = spriteTriangles[i + 2] + vertexCount;
            triangles[flipped + 2] = spriteTriangles[i + 1] + vertexCount;
        }

        if (targetMesh != null)
        {
            Destroy(targetMesh);
        }

        targetMesh = new Mesh();
        targetMesh.name = "EnemyTargetMesh";
        targetMesh.vertices = vertices;
        targetMesh.triangles = triangles;
        targetMesh.RecalculateBounds();

        //Keep the hit volume on the sprite. A billboard on this character then turns the hitbox with the drawing.
        spriteRenderer.gameObject.layer = gameObject.layer;
        MeshCollider meshCollider = spriteRenderer.GetComponent<MeshCollider>();
        if (meshCollider == null)
        {
            meshCollider = spriteRenderer.gameObject.AddComponent<MeshCollider>();
        }

        meshCollider.sharedMesh = null;
        meshCollider.sharedMesh = targetMesh;
        return true;
    }

    public void UpdateAttackText()
    {
        HeroView hero = HeroSystem.Instance != null ? HeroSystem.Instance.HeroView : null;
        int damage = GetDamageAfterStatusEffects(AttackPower, this, hero);

        attackText.text = "ATK: " + damage;
    }
}
