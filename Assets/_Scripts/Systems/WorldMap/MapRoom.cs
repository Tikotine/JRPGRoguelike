using System.Collections.Generic;

// One place on the map. A floor is every room that shares this floor number.
public class MapRoom
{
    public int Floor { get; }
    public int Column { get; }
    public bool IsBoss { get; }
    public MapLocation Location { get; private set; }
    public bool IsAssigned { get; private set; }
    public bool IsFixed { get; private set; }
    public string BossName { get; private set; }
    public List<MapRoom> NextRooms { get; } = new();
    public List<MapRoom> PreviousRooms { get; } = new();

    public MapRoom(int floor, int column, bool isBoss)
    {
        Floor = floor;
        Column = column;
        IsBoss = isBoss;
    }

    public bool HasPath => NextRooms.Count > 0 || PreviousRooms.Count > 0;

    public void Assign(MapLocation location, bool isFixed)
    {
        Location = location;
        IsAssigned = true;
        IsFixed = isFixed;
    }

    public void SetBossName(string bossName)
    {
        BossName = bossName;
    }
}
