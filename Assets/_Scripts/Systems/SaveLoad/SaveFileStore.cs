using System.IO;
using UnityEngine;

// Reads and writes the three slot files. It does not know about heroes, cards, or the map.
public static class SaveFileStore
{
    public const int SlotCount = 3;

    public static bool IsValidSlot(int slot)
    {
        return slot >= 1 && slot <= SlotCount;
    }

    public static bool Exists(int slot)
    {
        return File.Exists(GetPath(slot));
    }

    public static string GetPath(int slot)
    {
        return Path.Combine(Application.persistentDataPath, "Saves", "slot" + slot + ".json");
    }

    public static GameSave Read(int slot)
    {
        string path = GetPath(slot);
        string json = File.ReadAllText(path);
        GameSave save = JsonUtility.FromJson<GameSave>(json);
        if (save == null)
        {
            return null;
        }

        save.EnsureLists();
        return save;
    }

    public static void Write(int slot, GameSave save)
    {
        save.EnsureLists();
        string path = GetPath(slot);
        string folder = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(folder) && !Directory.Exists(folder))
        {
            Directory.CreateDirectory(folder);
        }

        File.WriteAllText(path, JsonUtility.ToJson(save, true));
    }
}
