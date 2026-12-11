// The floors that are filled before the random odds, and the floors the placement rules read.
public class MapLocationRules
{
    public int MonsterFloor { get; }
    public int TreasureFloor { get; }
    public int TownFloor { get; }
    public int EliteAndTownMinFloor { get; }
    public int NoTownFloor { get; }

    public MapLocationRules(int monsterFloor, int treasureFloor, int townFloor, int eliteAndTownMinFloor, int noTownFloor)
    {
        MonsterFloor = monsterFloor;
        TreasureFloor = treasureFloor;
        TownFloor = townFloor;
        EliteAndTownMinFloor = eliteAndTownMinFloor;
        NoTownFloor = noTownFloor;
    }

    public bool IsFixedFloor(int floor)
    {
        return floor == MonsterFloor || floor == TreasureFloor || floor == TownFloor;
    }
}
