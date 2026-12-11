using System;
using UnityEngine;
using UnityEngine.UI;

// One clickable room. Generated rooms are wired here because they do not exist in the scene.
public class MapRoomView : MonoBehaviour
{
    private MapRoom room;
    private GameObject ring;
    private Action<MapRoomView> onClicked;

    public MapRoom Room => room;

    public void Setup(MapRoom room, GameObject ring, Action<MapRoomView> onClicked)
    {
        this.room = room;
        this.ring = ring;
        this.onClicked = onClicked;

        if (ring != null)
        {
            ring.SetActive(false);
        }

        Button button = GetComponent<Button>();
        button.onClick.AddListener(Click);
    }

    public void SetSelected(bool selected)
    {
        if (ring != null)
        {
            ring.SetActive(selected);
        }

        transform.localScale = selected ? Vector3.one * 1.12f : Vector3.one;
    }

    private void Click()
    {
        onClicked?.Invoke(this);
    }
}
