using System.Collections.Generic;

// Achievements and unlocks stay on the file when a run ends. The ids are not defined yet.
[System.Serializable]
public class MetaSave
{
    public List<string> Achievements = new();
    public List<string> Unlocks = new();

    public void EnsureLists()
    {
        if (Achievements == null)
        {
            Achievements = new();
        }

        if (Unlocks == null)
        {
            Unlocks = new();
        }
    }
}
