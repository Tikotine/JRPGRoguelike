using DG.Tweening;
using SerializeReferenceEditor;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Audio.ControlContext;

public class CardViewCreator : Singleton<CardViewCreator>
{
    [Header("References")]
    [SerializeField] private CardView cardViewPrefab;

    [Header("Tweens")]
    [SerializeField] private Vector3 overshootScale = new Vector3(1.1f, 1.1f, 1.1f);

    [Header("Description Text")]
    //Words printed for <Status>, <TargetSide>, and <TargetMode>.
    [SerializeField] private List<StatusPrint> statusPrints = new();
    [SerializeField] private List<TargetSidePrint> targetSidePrints = new();
    [SerializeField] private List<TargetModePrint> targetModePrints = new();

    //Method to create the card views
    public CardView CreateCardView(Card card, Vector3 position, Quaternion rotation)
    { 
        CardView cardView = Instantiate(cardViewPrefab, position, rotation, Camera.main.transform);

        cardView.transform.localScale = Vector3.zero;
        cardView.transform.DOScale(overshootScale, 0.2f);
        cardView.transform.DOScale(Vector3.one, 0.3f);

        cardView.Setup(card);

        return cardView;
    }

    //Replaces tokens in the card description with this card's data before the card view shows it
    //ALL PARSER SHORTCUTS
    //<Mana> The card's mana cost
    //<StackCount> The status effect's stack count
    //<DrawAmount> The draw effect's draw amount
    //<Status> The status the card applies
    //<TargetSide> The manual target side
    //<TargetMode> The first other effect's target mode
    public string ParseDescription(Card card)
    {
        if (card == null || string.IsNullOrEmpty(card.Desciption))
        {
            return string.Empty;
        }

        string description = card.Desciption;
        description = description.Replace("<Mana>", card.Mana.ToString());

        AddStatusEffectEffect statusEffect = FindStatusEffect(card);
        if (statusEffect != null)
        {
            description = description.Replace("<StackCount>", statusEffect.StackCount.ToString());
            if (TryGetStatusText(statusEffect.StatusEffectType, out string statusText))
            {
                description = description.Replace("<Status>", statusText);
            }
        }

        if (card.ManualTargetEffect != null && TryGetTargetSideText(card.ManualTargetEffect.ManualTargetSide, out string sideText))
        {
            description = description.Replace("<TargetSide>", sideText);
        }

        DrawCardsEffect drawEffect = FindDrawEffect(card);
        if (drawEffect != null)
        {
            description = description.Replace("<DrawAmount>", drawEffect.DrawAmount.ToString());
        }

        TargetMode targetMode = FindOtherTargetMode(card);
        if (targetMode != null && TryGetTargetModeText(targetMode, out string targetModeText))
        {
            description = description.Replace("<TargetMode>", targetModeText);
        }

        return description;
    }

    //Manual effect wins when the card has one. Otherwise the first other effect of this type is used.
    private AddStatusEffectEffect FindStatusEffect(Card card)
    {
        if (card.ManualTargetEffect is AddStatusEffectEffect manualStatus)
        {
            return manualStatus;
        }

        if (card.OtherEffects == null)
        {
            return null;
        }

        foreach (AutoTargetEffect effectWrapper in card.OtherEffects)
        {
            if (effectWrapper != null && effectWrapper.Effect is AddStatusEffectEffect statusEffect)
            {
                return statusEffect;
            }
        }

        return null;
    }

    private DrawCardsEffect FindDrawEffect(Card card)
    {
        if (card.ManualTargetEffect is DrawCardsEffect manualDraw)
        {
            return manualDraw;
        }

        if (card.OtherEffects == null)
        {
            return null;
        }

        foreach (AutoTargetEffect effectWrapper in card.OtherEffects)
        {
            if (effectWrapper != null && effectWrapper.Effect is DrawCardsEffect drawEffect)
            {
                return drawEffect;
            }
        }

        return null;
    }

    //The first other effect supplies <TargetMode>.
    private TargetMode FindOtherTargetMode(Card card)
    {
        if (card.OtherEffects == null)
        {
            return null;
        }

        foreach (AutoTargetEffect effectWrapper in card.OtherEffects)
        {
            if (effectWrapper != null && effectWrapper.TargetMode != null)
            {
                return effectWrapper.TargetMode;
            }
        }

        return null;
    }

    private bool TryGetStatusText(StatusEffectType statusEffectType, out string printedText)
    {
        if (statusPrints != null)
        {
            foreach (StatusPrint statusPrint in statusPrints)
            {
                if (statusPrint != null && statusPrint.StatusEffectType == statusEffectType)
                {
                    printedText = statusPrint.PrintedText ?? string.Empty;
                    return true;
                }
            }
        }

        printedText = null;
        return false;
    }

    private bool TryGetTargetSideText(ManualTargetSide manualTargetSide, out string printedText)
    {
        if (targetSidePrints != null)
        {
            foreach (TargetSidePrint targetSidePrint in targetSidePrints)
            {
                if (targetSidePrint != null && targetSidePrint.ManualTargetSide == manualTargetSide)
                {
                    printedText = targetSidePrint.PrintedText ?? string.Empty;
                    return true;
                }
            }
        }

        printedText = null;
        return false;
    }

    private bool TryGetTargetModeText(TargetMode targetMode, out string printedText)
    {
        if (targetModePrints != null)
        {
            foreach (TargetModePrint targetModePrint in targetModePrints)
            {
                if (targetModePrint == null || targetModePrint.TargetMode == null)
                {
                    continue;
                }

                if (targetModePrint.TargetMode.GetType() == targetMode.GetType())
                {
                    printedText = targetModePrint.PrintedText ?? string.Empty;
                    return true;
                }
            }
        }

        printedText = null;
        return false;
    }

    [System.Serializable]
    public class StatusPrint
    {
        [SerializeField] private StatusEffectType statusEffectType;
        [SerializeField] private string printedText;

        public StatusEffectType StatusEffectType => statusEffectType;
        public string PrintedText => printedText;
    }

    [System.Serializable]
    public class TargetSidePrint
    {
        [SerializeField] private ManualTargetSide manualTargetSide;
        [SerializeField] private string printedText;

        public ManualTargetSide ManualTargetSide => manualTargetSide;
        public string PrintedText => printedText;
    }

    [System.Serializable]
    public class TargetModePrint
    {
        [SerializeReference, SR] private TargetMode targetMode;
        [SerializeField] private string printedText;

        public TargetMode TargetMode => targetMode;
        public string PrintedText => printedText;
    }
}
