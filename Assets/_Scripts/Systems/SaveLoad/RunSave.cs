using System.Collections.Generic;

// Cleared at the end of a run. Money and level are stored so later systems can read them.
[System.Serializable]
public class RunSave
{
    public int Money;
    public List<string> PerkIds = new();
    public List<HeroSave> Party = new();
    // 0 rolls a new map each time the world map is built. A new run stores a non-zero seed.
    public int Seed;
    public int CurrentFloor = 1;

    public static RunSave CreateNew()
    {
        RunSave run = new();
        run.Seed = new System.Random().Next(1, int.MaxValue);
        run.CurrentFloor = 1;
        return run;
    }

    public void EnsureLists()
    {
        if (PerkIds == null)
        {
            PerkIds = new();
        }

        if (Party == null)
        {
            Party = new();
        }

        foreach (HeroSave hero in Party)
        {
            if (hero != null)
            {
                hero.EnsureLists();
            }
        }
    }
}
