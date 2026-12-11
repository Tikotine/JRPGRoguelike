using UnityEngine;
using UnityEngine.UI;

// The line drawn between two rooms.
public class MapPathView : MonoBehaviour
{
    public void Show(Vector2 from, Vector2 to, float thickness, Color color)
    {
        RectTransform rect = (RectTransform)transform;
        Vector2 delta = to - from;
        float length = delta.magnitude;
        float angle = Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg;

        rect.anchoredPosition = (from + to) * 0.5f;
        rect.sizeDelta = new Vector2(Mathf.Max(length, 1f), thickness);
        rect.localEulerAngles = new Vector3(0f, 0f, angle);

        if (TryGetComponent(out Image image))
        {
            image.color = color;
            image.raycastTarget = false;
        }
    }
}
