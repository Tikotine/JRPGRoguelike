using System;
using System.Collections.Generic;
using UnityEngine;

public static class MapLocationAssigner
{
    private static readonly MapLocation[] RollOrder =
    {
        MapLocation.MONSTER,
        MapLocation.EVENT,
        MapLocation.ELITE,
        MapLocation.TOWN,
        MapLocation.SHOP,
        MapLocation.TREASURE
    };

    // All rooms on the monster floor are Monsters. Default is the 1st floor.
    // All rooms on the treasure floor are Treasures. Default is the 9th floor.
    // All rooms on the town floor are Towns. Default is the 15th floor.
    // Those three floors are assigned before the odds, and they are not re-rolled.
    // Town wins if two of those floors are set to the same number, then Treasure, then Monster.
    //
    // Every other room rolls a location from the odds:
    // Monster 45%, Event 22%, Elite 16%, Town 12%, Shop 5%, Treasure 0%.
    // The sliders are weights. A roll uses each value against the total.
    //
    // Elite and Rest Sites (Town) can't be assigned below the 6th floor.
    // Elite, Merchant (Shop), and Rest Site (Town) cannot be consecutive.
    // Two of those locations cannot sit on rooms connected by a path when they are the same location.
    // A room with 2 or more paths going out must have all destinations be unique.
    // Two destinations originating from the same room cannot share the same location.
    // A Rest Site (Town) cannot be on the 14th floor.
    // If a roll breaks one of these rules, roll again from the same odds until the room obeys all of them.
    //
    // Fixed floors are applied first, so two Treasures on the treasure floor may share a parent.
    // The same is true of the monster floor and the town floor. Those rooms are not re-rolled.
    public static void Assign(MapGraph graph, MapLocationRules rules, MapLocationOdds odds, System.Random random)
    {
        foreach (MapRoom room in graph.Rooms)
        {
            if (room.IsBoss)
            {
                continue;
            }

            if (room.Floor == rules.TownFloor)
            {
                room.Assign(MapLocation.TOWN, true);
            }
            else if (room.Floor == rules.TreasureFloor)
            {
                room.Assign(MapLocation.TREASURE, true);
            }
            else if (room.Floor == rules.MonsterFloor)
            {
                room.Assign(MapLocation.MONSTER, true);
            }
        }

        List<MapRoom> pending = new();
        foreach (MapRoom room in graph.Rooms)
        {
            if (!room.IsBoss && !room.IsAssigned)
            {
                pending.Add(room);
            }
        }

        pending.Sort((a, b) =>
        {
            if (a.Floor != b.Floor)
            {
                return a.Floor.CompareTo(b.Floor);
            }

            return a.Column.CompareTo(b.Column);
        });

        foreach (MapRoom room in pending)
        {
            AssignUntilLegal(room, rules, odds, random);
        }
    }

    public static void LogBrokenRules(MapGraph graph, MapLocationRules rules)
    {
        foreach (MapRoom room in graph.Rooms)
        {
            if (room.IsBoss || room.IsFixed)
            {
                continue;
            }

            if (!IsLegal(room, room.Location, rules))
            {
                Debug.LogError("Map room on floor " + room.Floor + " broke a location rule: " + MapLocationNames.Full(room.Location));
            }
        }
    }

    private static void AssignUntilLegal(MapRoom room, MapLocationRules rules, MapLocationOdds odds, System.Random random)
    {
        const int maxRolls = 64;
        for (int roll = 0; roll < maxRolls; roll++)
        {
            MapLocation location = Roll(odds, random);
            if (IsLegal(room, location, rules))
            {
                room.Assign(location, false);
                return;
            }
        }

        // The odds never landed on a legal location. Take the first location that obeys the rules.
        foreach (MapLocation location in RollOrder)
        {
            if (IsLegal(room, location, rules))
            {
                room.Assign(location, false);
                return;
            }
        }

        room.Assign(MapLocation.MONSTER, false);
        Debug.LogError("No legal location for the room on floor " + room.Floor + ". Left it as a Monster.");
    }

    private static MapLocation Roll(MapLocationOdds odds, System.Random random)
    {
        float total = odds.Total;
        if (total <= 0f)
        {
            return MapLocation.MONSTER;
        }

        double cursor = random.NextDouble() * total;
        foreach (MapLocation location in RollOrder)
        {
            cursor -= odds.Weight(location);
            if (cursor < 0d)
            {
                return location;
            }
        }

        return MapLocation.MONSTER;
    }

    // Elite and Rest Sites (Town) can't be assigned below the 6th floor.
    // A Rest Site (Town) cannot be on the 14th floor.
    // Elite, Merchant (Shop), and Rest Site (Town) cannot be consecutive.
    // A room with 2 or more paths going out must have all destinations be unique.
    private static bool IsLegal(MapRoom room, MapLocation location, MapLocationRules rules)
    {
        if (location == MapLocation.BOSS)
        {
            return false;
        }

        if ((location == MapLocation.ELITE || location == MapLocation.TOWN) && room.Floor < rules.EliteAndTownMinFloor)
        {
            return false;
        }

        if (location == MapLocation.TOWN && room.Floor == rules.NoTownFloor)
        {
            return false;
        }

        if (IsPacedLocation(location) && HasSamePacedNeighbor(room, location))
        {
            return false;
        }

        if (SharesDestinationWithSibling(room, location))
        {
            return false;
        }

        return true;
    }

    // Elite, Merchant (Shop), and Rest Site (Town). The example is two Rest Sites joined by a path.
    private static bool IsPacedLocation(MapLocation location)
    {
        return location == MapLocation.ELITE || location == MapLocation.SHOP || location == MapLocation.TOWN;
    }

    private static bool HasSamePacedNeighbor(MapRoom room, MapLocation location)
    {
        foreach (MapRoom previous in room.PreviousRooms)
        {
            if (previous.IsAssigned && previous.Location == location)
            {
                return true;
            }
        }

        foreach (MapRoom next in room.NextRooms)
        {
            if (next.IsAssigned && next.Location == location)
            {
                return true;
            }
        }

        return false;
    }

    // Two destinations originating from the same room cannot share the same location.
    private static bool SharesDestinationWithSibling(MapRoom room, MapLocation location)
    {
        foreach (MapRoom parent in room.PreviousRooms)
        {
            if (parent.NextRooms.Count < 2)
            {
                continue;
            }

            foreach (MapRoom sibling in parent.NextRooms)
            {
                if (sibling == room || !sibling.IsAssigned)
                {
                    continue;
                }

                if (sibling.Location == location)
                {
                    return true;
                }
            }
        }

        return false;
    }
}
