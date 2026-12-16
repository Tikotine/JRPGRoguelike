// The whole JSON file. Fields stay public because JsonUtility writes fields, not properties.
[System.Serializable]
public class GameSave
{
    public int Version = 1;
    public MetaSave Meta = new();
    public RunSave Run = new();

    public static GameSave CreateNew()
    {
        GameSave save = new();
        save.Version = 1;
        save.Meta = new MetaSave();
        save.Run = RunSave.CreateNew();
        save.EnsureLists();
        return save;
    }

    public void EnsureLists()
    {
        if (Version == 0)
        {
            Version = 1;
        }

        if (Meta == null)
        {
            Meta = new MetaSave();
        }

        Meta.EnsureLists();

        if (Run == null)
        {
            Run = new RunSave();
        }

        Run.EnsureLists();
    }
}
