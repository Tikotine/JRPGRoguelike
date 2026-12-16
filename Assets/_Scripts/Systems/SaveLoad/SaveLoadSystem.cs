using System.Collections.Generic;
using UnityEngine;

// Holds the open save and writes it to one of three JSON files.
// LoadSlot1, LoadSlot2, and LoadSlot3 are the main menu button hooks.
public class SaveLoadSystem : Singleton<SaveLoadSystem>
{
    [Header("Catalog")]
    [Tooltip("Heroes, cards, and perks the save can name. JSON stores the asset name.")]
    [SerializeField] private SaveCatalog catalog;

    public GameSave Current { get; private set; }
    public int ActiveSlot { get; private set; }
    public bool HasLoadedSlot => ActiveSlot != 0 && Current != null;
    public int Money => HasLoadedSlot ? Current.Run.Money : 0;
    public int RunSeed => HasLoadedSlot ? Current.Run.Seed : 0;
    public int CurrentFloor => HasLoadedSlot ? Current.Run.CurrentFloor : 1;

    public IReadOnlyList<HeroSave> Party => HasLoadedSlot ? Current.Run.Party : System.Array.Empty<HeroSave>();
    public IReadOnlyList<string> Achievements => HasLoadedSlot ? Current.Meta.Achievements : System.Array.Empty<string>();
    public IReadOnlyList<string> Unlocks => HasLoadedSlot ? Current.Meta.Unlocks : System.Array.Empty<string>();

    // Leaves === SYSTEMS === at runtime. DontDestroyOnLoad keeps the root, so this object has to be the root or the whole group would persist into the next scene.
    protected override void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        transform.SetParent(null);
        base.Awake();
        DontDestroyOnLoad(gameObject);
    }

    // Button hook for save file 1.
    public void LoadSlot1()
    {
        LoadSlot(1);
    }

    // Button hook for save file 2.
    public void LoadSlot2()
    {
        LoadSlot(2);
    }

    // Button hook for save file 3.
    public void LoadSlot3()
    {
        LoadSlot(3);
    }

    // A missing file starts a new run and writes it. Achievements and unlocks on an existing file are left as they are.
    public void LoadSlot(int slot)
    {
        if (!SaveFileStore.IsValidSlot(slot))
        {
            Debug.LogError("Save slot " + slot + " is not valid. Use 1, 2, or 3.");
            return;
        }

        string path = SaveFileStore.GetPath(slot);
        if (!SaveFileStore.Exists(slot))
        {
            Current = GameSave.CreateNew();
            ActiveSlot = slot;
            SaveFileStore.Write(slot, Current);
            Debug.Log("Started a new run in save slot " + slot + ". " + path);
            return;
        }

        try
        {
            GameSave loaded = SaveFileStore.Read(slot);
            if (loaded == null)
            {
                Debug.LogError("Save slot " + slot + " could not be read. " + path);
                return;
            }

            Current = loaded;
            ActiveSlot = slot;
            Debug.Log("Loaded save slot " + slot + ". " + path);
        }
        catch (System.Exception exception)
        {
            Debug.LogError("Save slot " + slot + " could not be read. " + exception.Message);
        }
    }

    public bool HasSaveFile(int slot)
    {
        if (!SaveFileStore.IsValidSlot(slot))
        {
            return false;
        }

        return SaveFileStore.Exists(slot);
    }

    // Writes the open slot. Call this after changing Current by hand.
    public void SaveActiveSlot()
    {
        if (!HasLoadedSlot)
        {
            Debug.LogError("Load a save slot before saving.");
            return;
        }

        SaveFileStore.Write(ActiveSlot, Current);
    }

    // Call this when a run ends. Achievements and unlocks stay. The run starts over with a new seed.
    public void ResetRun()
    {
        if (!HasLoadedSlot)
        {
            Debug.LogError("Load a save slot before resetting the run.");
            return;
        }

        Current.Run = RunSave.CreateNew();
        SaveActiveSlot();
    }

    public void SetMoney(int amount)
    {
        if (!RequireSlot())
        {
            return;
        }

        Current.Run.Money = amount;
        SaveActiveSlot();
    }

    public void SetCurrentFloor(int floor)
    {
        if (!RequireSlot())
        {
            return;
        }

        Current.Run.CurrentFloor = floor;
        SaveActiveSlot();
    }

    public void SetSeed(int seed)
    {
        if (!RequireSlot())
        {
            return;
        }

        Current.Run.Seed = seed;
        SaveActiveSlot();
    }

    // Copies health, max health, speed, and the deck from the hero asset. Level starts at 1 until that system exists.
    public void SetHero(int slot, HeroData hero)
    {
        if (!RequireSlot())
        {
            return;
        }

        if (hero == null)
        {
            Debug.LogError("SetHero was given no hero.");
            return;
        }

        RemoveHeroFromParty(slot);

        HeroSave heroSave = new();
        heroSave.Slot = slot;
        heroSave.HeroId = hero.name;
        heroSave.Health = hero.Health;
        heroSave.MaxHealth = hero.MaxHealth;
        heroSave.Speed = hero.Speed;
        heroSave.Level = 1;
        heroSave.Deck = CopyDeckIds(hero.Deck);
        Current.Run.Party.Add(heroSave);
        Current.Run.Party.Sort(CompareSlots);
        SaveActiveSlot();
    }

    public void RemoveHero(int slot)
    {
        if (!RequireSlot())
        {
            return;
        }

        RemoveHeroFromParty(slot);
        SaveActiveSlot();
    }

    public HeroSave GetPartyHeroSave(int slot)
    {
        if (!HasLoadedSlot)
        {
            return null;
        }

        foreach (HeroSave heroSave in Current.Run.Party)
        {
            if (heroSave != null && heroSave.Slot == slot)
            {
                return heroSave;
            }
        }

        return null;
    }

    public void AddPerk(PerkData perk)
    {
        if (!RequireSlot())
        {
            return;
        }

        if (perk == null)
        {
            Debug.LogError("AddPerk was given no perk.");
            return;
        }

        Current.Run.PerkIds.Add(perk.name);
        SaveActiveSlot();
    }

    public void RemovePerk(PerkData perk)
    {
        if (!HasLoadedSlot || perk == null)
        {
            return;
        }

        Current.Run.PerkIds.Remove(perk.name);
        SaveActiveSlot();
    }

    public void AddAchievement(string id)
    {
        if (!RequireSlot() || string.IsNullOrEmpty(id))
        {
            return;
        }

        if (Current.Meta.Achievements.Contains(id))
        {
            return;
        }

        Current.Meta.Achievements.Add(id);
        SaveActiveSlot();
    }

    public void AddUnlock(string id)
    {
        if (!RequireSlot() || string.IsNullOrEmpty(id))
        {
            return;
        }

        if (Current.Meta.Unlocks.Contains(id))
        {
            return;
        }

        Current.Meta.Unlocks.Add(id);
        SaveActiveSlot();
    }

    public bool HasAchievement(string id)
    {
        return HasLoadedSlot && !string.IsNullOrEmpty(id) && Current.Meta.Achievements.Contains(id);
    }

    public bool HasUnlock(string id)
    {
        return HasLoadedSlot && !string.IsNullOrEmpty(id) && Current.Meta.Unlocks.Contains(id);
    }

    public HeroData GetHero(string heroId)
    {
        if (catalog == null)
        {
            Debug.LogError("SaveLoadSystem is missing the save catalog.");
            return null;
        }

        HeroData hero = catalog.FindHero(heroId);
        if (hero == null && !string.IsNullOrEmpty(heroId))
        {
            Debug.LogError("Save catalog has no hero named " + heroId + ".");
        }

        return hero;
    }

    public CardData GetCard(string cardId)
    {
        if (catalog == null)
        {
            Debug.LogError("SaveLoadSystem is missing the save catalog.");
            return null;
        }

        CardData card = catalog.FindCard(cardId);
        if (card == null && !string.IsNullOrEmpty(cardId))
        {
            Debug.LogError("Save catalog has no card named " + cardId + ".");
        }

        return card;
    }

    public PerkData GetPerk(string perkId)
    {
        if (catalog == null)
        {
            Debug.LogError("SaveLoadSystem is missing the save catalog.");
            return null;
        }

        PerkData perk = catalog.FindPerk(perkId);
        if (perk == null && !string.IsNullOrEmpty(perkId))
        {
            Debug.LogError("Save catalog has no perk named " + perkId + ".");
        }

        return perk;
    }

    public List<CardData> GetDeck(HeroSave heroSave)
    {
        List<CardData> deck = new();
        if (heroSave == null || heroSave.Deck == null)
        {
            return deck;
        }

        foreach (string cardId in heroSave.Deck)
        {
            CardData card = GetCard(cardId);
            if (card != null)
            {
                deck.Add(card);
            }
        }

        return deck;
    }

    public List<PerkData> GetPerks()
    {
        List<PerkData> perks = new();
        if (!HasLoadedSlot)
        {
            return perks;
        }

        foreach (string perkId in Current.Run.PerkIds)
        {
            PerkData perk = GetPerk(perkId);
            if (perk != null)
            {
                perks.Add(perk);
            }
        }

        return perks;
    }

    private void RemoveHeroFromParty(int slot)
    {
        if (Current.Run.Party == null)
        {
            return;
        }

        for (int i = Current.Run.Party.Count - 1; i >= 0; i--)
        {
            HeroSave heroSave = Current.Run.Party[i];
            if (heroSave != null && heroSave.Slot == slot)
            {
                Current.Run.Party.RemoveAt(i);
            }
        }
    }

    private bool RequireSlot()
    {
        if (HasLoadedSlot)
        {
            return true;
        }

        Debug.LogError("Load a save slot before changing save data.");
        return false;
    }

    private static int CompareSlots(HeroSave a, HeroSave b)
    {
        int slotA = a != null ? a.Slot : 0;
        int slotB = b != null ? b.Slot : 0;
        return slotA.CompareTo(slotB);
    }

    private static List<string> CopyDeckIds(List<CardData> deck)
    {
        List<string> ids = new();
        if (deck == null)
        {
            return ids;
        }

        foreach (CardData card in deck)
        {
            if (card != null)
            {
                ids.Add(card.name);
            }
        }

        return ids;
    }
}
