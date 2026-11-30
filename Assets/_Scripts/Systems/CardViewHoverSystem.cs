using UnityEngine;

public class CardViewHoverSystem : Singleton<CardViewHoverSystem>
{
    //Specifically for the hover only
    [SerializeField] private CardView cardViewHover;
    private CardView shownBy;

    protected override void Awake()
    {
        base.Awake();

        //The preview sits in front of the hand card. Leave its collider off so the pointer ray stays on the card underneath.
        if (cardViewHover.TryGetComponent(out Collider collider))
        {
            collider.enabled = false;
        }
    }

    //Enables the card view and sets it up
    public void Show(Card card, Vector3 position, CardView source)
    {
        shownBy = source;
        cardViewHover.gameObject.SetActive(true);
        cardViewHover.Setup(card);
        cardViewHover.transform.SetPositionAndRotation(position, source.transform.rotation);
    }

    public void Hide()
    {
        shownBy = null;
        cardViewHover.gameObject.SetActive(false);
    }

    //The card we leave and the card we enter both update on the same frame. Only the card that opened the preview may close it, or the one we leave hides it after the next card has shown it.
    public void Hide(CardView source)
    {
        if (source != shownBy)
        {
            return;
        }

        Hide();
    }
}
