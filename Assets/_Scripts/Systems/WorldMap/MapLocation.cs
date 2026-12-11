public enum MapLocation
{
    // Regular combat.
    MONSTER,
    // Elite combat.
    ELITE,
    // Boss combat. Only the room added after the paths are built.
    BOSS,
    TREASURE,
    // Rest site.
    TOWN,
    // Merchant.
    SHOP,
    EVENT
}

public static class MapLocationNames
{
    public static string Full(MapLocation location)
    {
        switch (location)
        {
            case MapLocation.MONSTER:
                return "Monster";
            case MapLocation.ELITE:
                return "Elite";
            case MapLocation.BOSS:
                return "Boss";
            case MapLocation.TREASURE:
                return "Treasure";
            case MapLocation.TOWN:
                return "Town";
            case MapLocation.SHOP:
                return "Shop";
            case MapLocation.EVENT:
                return "Event";
            default:
                return "Monster";
        }
    }

    // Short enough to sit inside the room circle.
    public static string Short(MapLocation location)
    {
        switch (location)
        {
            case MapLocation.MONSTER:
                return "Mon";
            case MapLocation.ELITE:
                return "Elite";
            case MapLocation.BOSS:
                return "Boss";
            case MapLocation.TREASURE:
                return "Loot";
            case MapLocation.TOWN:
                return "Town";
            case MapLocation.SHOP:
                return "Shop";
            case MapLocation.EVENT:
                return "?";
            default:
                return "Mon";
        }
    }
}
