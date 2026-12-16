using System.Collections.Generic;

// One hero in the run party. HeroId and Deck store asset names from the save catalog.
[System.Serializable]
public class HeroSave
{
    public int Slot;
    public string HeroId;
    public int Health;
    public int MaxHealth;
    public int Speed;
    // Level is stored now. Nothing reads it until that system exists.
    public int Level = 1;
    public List<string> Deck = new();

    public void EnsureLists()
    {
        if (Deck == null)
        {
            Deck = new();
        }
    }
}
