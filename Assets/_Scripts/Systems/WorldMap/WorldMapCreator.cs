using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// Builds the room and path views inside the horizontal map scroll.
public class WorldMapCreator : Singleton<WorldMapCreator>
{
    [Header("Scroll")]
    [SerializeField] private ScrollRect mapScroll;
    [SerializeField] private RectTransform mapContent;

    [Header("Layout")]
    [SerializeField] private float floorSpacing = 170f;
    [SerializeField] private float columnSpacing = 80f;
    [SerializeField] private float sidePadding = 90f;
    [SerializeField] private float roomSize = 58f;
    [SerializeField] private float pathThickness = 5f;

    [Header("Location Sprites")]
    [SerializeField] private Sprite monsterSprite;
    [SerializeField] private Sprite eliteSprite;
    [SerializeField] private Sprite bossSprite;
    [SerializeField] private Sprite treasureSprite;
    [SerializeField] private Sprite townSprite;
    [SerializeField] private Sprite shopSprite;
    [SerializeField] private Sprite eventSprite;

    [Header("Paths")]
    [SerializeField] private Color pathColor = new(0.72f, 0.66f, 0.5f, 0.95f);
    [SerializeField] private Color selectedColor = new(0.95f, 0.86f, 0.45f, 1f);

    private RectTransform generatedRoot;
    private Sprite circleSprite;
    private Sprite whiteSprite;

    public void Show(MapGraph map)
    {
        if (mapContent == null || mapScroll == null)
        {
            Debug.LogError("WorldMapCreator is missing the map scroll or the map content.");
            return;
        }

        if (generatedRoot != null)
        {
            Destroy(generatedRoot.gameObject);
        }

        generatedRoot = CreateRect("GeneratedMap", mapContent);
        Stretch(generatedRoot);

        RectTransform pathRoot = CreateRect("Paths", generatedRoot);
        Stretch(pathRoot);
        RectTransform roomRoot = CreateRect("Rooms", generatedRoot);
        Stretch(roomRoot);

        int furthestFloor = 1;
        foreach (MapRoom room in map.Rooms)
        {
            if (room.Floor > furthestFloor)
            {
                furthestFloor = room.Floor;
            }
        }

        float width = sidePadding * 2f + (furthestFloor - 1) * floorSpacing + roomSize;
        mapContent.sizeDelta = new Vector2(width, 0f);

        foreach (MapPath path in map.Paths)
        {
            CreatePath(pathRoot, map, path);
        }

        foreach (MapRoom room in map.Rooms)
        {
            CreateRoom(roomRoot, map, room);
        }

        pathRoot.SetAsFirstSibling();
        StartCoroutine(ShowFloorOne());
    }

    // The content width changes on the same frame it is built. Wait a frame so the scroll starts on floor 1.
    private IEnumerator ShowFloorOne()
    {
        yield return null;
        Canvas.ForceUpdateCanvases();
        mapScroll.StopMovement();
        mapScroll.horizontalNormalizedPosition = 0f;
    }

    private void CreatePath(RectTransform parent, MapGraph map, MapPath path)
    {
        GameObject pathObject = new("Path " + path.From.Floor + "-" + path.From.Column + " to " + path.To.Floor + "-" + path.To.Column, typeof(RectTransform));
        pathObject.transform.SetParent(parent, false);
        pathObject.AddComponent<CanvasRenderer>();
        Image image = pathObject.AddComponent<Image>();
        image.sprite = WhiteSprite();
        image.raycastTarget = false;
        MapPathView view = pathObject.AddComponent<MapPathView>();

        RectTransform rect = (RectTransform)pathObject.transform;
        rect.anchorMin = new Vector2(0f, 0.5f);
        rect.anchorMax = new Vector2(0f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        view.Show(PositionFor(map, path.From), PositionFor(map, path.To), pathThickness, pathColor);
    }

    private void CreateRoom(RectTransform parent, MapGraph map, MapRoom room)
    {
        GameObject roomObject = new(room.IsBoss ? "Boss Room" : "Room " + room.Floor + "-" + room.Column, typeof(RectTransform));
        roomObject.transform.SetParent(parent, false);

        RectTransform rect = (RectTransform)roomObject.transform;
        rect.anchorMin = new Vector2(0f, 0.5f);
        rect.anchorMax = new Vector2(0f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(roomSize, roomSize);
        rect.anchoredPosition = PositionFor(map, room);

        roomObject.AddComponent<CanvasRenderer>();
        Image hit = roomObject.AddComponent<Image>();
        hit.color = new Color(1f, 1f, 1f, 0f);
        hit.raycastTarget = true;

        Button button = roomObject.AddComponent<Button>();
        button.transition = Selectable.Transition.None;

        GameObject ringObject = CreateCircle("Ring", rect, roomSize + 16f, selectedColor, false);
        GameObject iconObject = CreateIcon(rect, room.Location);

        MapRoomView view = roomObject.AddComponent<MapRoomView>();
        button.targetGraphic = iconObject.GetComponent<Image>();
        view.Setup(room, ringObject, ClickRoom);
    }

    // Generated at runtime, so the click cannot be listed on a scene button. Confirm stays on the inspector button.
    private void ClickRoom(MapRoomView view)
    {
        if (WorldMapUI.Instance == null)
        {
            return;
        }

        WorldMapUI.Instance.SelectRoom(view);
    }

    private GameObject CreateCircle(string name, RectTransform parent, float size, Color color, bool raycast)
    {
        GameObject circleObject = new(name, typeof(RectTransform));
        circleObject.transform.SetParent(parent, false);
        RectTransform rect = (RectTransform)circleObject.transform;
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(size, size);
        rect.anchoredPosition = Vector2.zero;

        circleObject.AddComponent<CanvasRenderer>();
        Image image = circleObject.AddComponent<Image>();
        image.sprite = CircleSprite();
        image.color = color;
        image.raycastTarget = raycast;
        return circleObject;
    }

    // The assigned sprite is the room. It is not tinted, so the art stays the color it was drawn.
    private GameObject CreateIcon(RectTransform parent, MapLocation location)
    {
        Sprite sprite = SpriteFor(location);
        if (sprite == null)
        {
            Debug.LogError("WorldMapCreator is missing a sprite for " + MapLocationNames.Full(location) + ".");
        }

        GameObject iconObject = new("Icon", typeof(RectTransform));
        iconObject.transform.SetParent(parent, false);
        RectTransform rect = (RectTransform)iconObject.transform;
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(roomSize, roomSize);
        rect.anchoredPosition = Vector2.zero;

        iconObject.AddComponent<CanvasRenderer>();
        Image image = iconObject.AddComponent<Image>();
        image.sprite = sprite;
        image.color = Color.white;
        image.preserveAspect = true;
        image.raycastTarget = true;
        return iconObject;
    }

    // Floor 1 is the leftmost column. Later floors sit further right, inside the horizontal scroll.
    // Rooms that share a floor are stacked on Y so the row fits in the window.
    private Vector2 PositionFor(MapGraph map, MapRoom room)
    {
        float x = sidePadding + (room.Floor - 1) * floorSpacing;
        float y = (room.Column - (map.ColumnCount - 1) * 0.5f) * columnSpacing;
        return new Vector2(x, y);
    }

    private Sprite SpriteFor(MapLocation location)
    {
        switch (location)
        {
            case MapLocation.MONSTER:
                return monsterSprite;
            case MapLocation.ELITE:
                return eliteSprite;
            case MapLocation.BOSS:
                return bossSprite;
            case MapLocation.TREASURE:
                return treasureSprite;
            case MapLocation.TOWN:
                return townSprite;
            case MapLocation.SHOP:
                return shopSprite;
            case MapLocation.EVENT:
                return eventSprite;
            default:
                return monsterSprite;
        }
    }

    private Sprite WhiteSprite()
    {
        if (whiteSprite != null)
        {
            return whiteSprite;
        }

        Texture2D texture = new(4, 4, TextureFormat.RGBA32, false);
        texture.hideFlags = HideFlags.HideAndDontSave;
        Color[] pixels = new Color[16];
        for (int i = 0; i < pixels.Length; i++)
        {
            pixels[i] = Color.white;
        }

        texture.SetPixels(pixels);
        texture.Apply();
        whiteSprite = Sprite.Create(texture, new Rect(0f, 0f, 4f, 4f), new Vector2(0.5f, 0.5f), 100f);
        whiteSprite.hideFlags = HideFlags.HideAndDontSave;
        return whiteSprite;
    }

    private Sprite CircleSprite()
    {
        if (circleSprite != null)
        {
            return circleSprite;
        }

        const int size = 64;
        Texture2D texture = new(size, size, TextureFormat.RGBA32, false);
        texture.hideFlags = HideFlags.HideAndDontSave;
        float radius = (size - 1) * 0.5f;
        Vector2 center = new(radius, radius);
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float distance = Vector2.Distance(new Vector2(x, y), center);
                float alpha = 0f;
                if (distance <= radius)
                {
                    alpha = Mathf.Clamp01(radius - distance + 0.5f);
                }

                texture.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
            }
        }

        texture.Apply();
        circleSprite = Sprite.Create(texture, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), 100f);
        circleSprite.hideFlags = HideFlags.HideAndDontSave;
        return circleSprite;
    }

    private static RectTransform CreateRect(string name, Transform parent)
    {
        GameObject rectObject = new(name, typeof(RectTransform));
        rectObject.transform.SetParent(parent, false);
        return (RectTransform)rectObject.transform;
    }

    private static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        rect.pivot = new Vector2(0f, 0.5f);
    }
}
