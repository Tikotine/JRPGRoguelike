using System.Collections.Generic;
using UnityEngine;

// Every hero, card, and perk a save is allowed to name. JSON stores the asset name. Add new assets here.
[CreateAssetMenu(menuName = "Data/Save Catalog")]
public class SaveCatalog : ScriptableObject
{
    [Header("Heroes")]
    [SerializeField] private List<HeroData> heroes = new();

    [Header("Cards")]
    [SerializeField] private List<CardData> cards = new();

    [Header("Perks")]
    [SerializeField] private List<PerkData> perks = new();

    public HeroData FindHero(string id)
    {
        if (heroes == null || string.IsNullOrEmpty(id))
        {
            return null;
        }

        foreach (HeroData hero in heroes)
        {
            if (hero != null && hero.name == id)
            {
                return hero;
            }
        }

        return null;
    }

    public CardData FindCard(string id)
    {
        if (cards == null || string.IsNullOrEmpty(id))
        {
            return null;
        }

        foreach (CardData card in cards)
        {
            if (card != null && card.name == id)
            {
                return card;
            }
        }

        return null;
    }

    public PerkData FindPerk(string id)
    {
        if (perks == null || string.IsNullOrEmpty(id))
        {
            return null;
        }

        foreach (PerkData perk in perks)
        {
            if (perk != null && perk.name == id)
            {
                return perk;
            }
        }

        return null;
    }
}
