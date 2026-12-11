using System;
using System.Collections.Generic;

// Traces paths up the map template. Rooms with no path are left out of the graph.
public static class MapPathGenerator
{
    private const int MaxRebuilds = 12;

    public static MapGraph Generate(MapTemplate template, int pathCount, System.Random random)
    {
        MapGraph graph = null;
        int builds = Math.Max(1, MaxRebuilds);
        for (int build = 0; build < builds; build++)
        {
            graph = GenerateOnce(template, pathCount, random);
            if (CountOnFloor(graph, template.FloorCount) > 0)
            {
                return graph;
            }
        }

        return graph;
    }

    // Start on the first floor. Pick one room and connect it to one of the three closest rooms on the next floor.
    // Continue from that room until the last floor. Repeat for each path.
    // The first two rooms chosen on the first floor cannot be the same, so the map always has two ways in when the row allows it.
    // A new path cannot cross a path that is already on the map.
    private static MapGraph GenerateOnce(MapTemplate template, int pathCount, System.Random random)
    {
        MapRoom[,] grid = new MapRoom[template.FloorCount, template.ColumnCount];
        for (int floor = 1; floor <= template.FloorCount; floor++)
        {
            for (int column = 0; column < template.ColumnCount; column++)
            {
                if (template.CanGenerateRoom(floor, column))
                {
                    grid[floor - 1, column] = new MapRoom(floor, column, false);
                }
            }
        }

        MapGraph graph = new();
        graph.FloorCount = template.FloorCount;
        graph.ColumnCount = template.ColumnCount;

        List<int> firstFloor = OpenColumns(grid, 0);
        if (firstFloor.Count == 0 || pathCount <= 0)
        {
            return graph;
        }

        int firstStart = firstFloor[random.Next(firstFloor.Count)];
        Trace(graph, grid, grid[0, firstStart], random);

        if (pathCount >= 2)
        {
            int secondStart = firstStart;
            if (firstFloor.Count >= 2)
            {
                int guard = 0;
                while (secondStart == firstStart && guard < 32)
                {
                    secondStart = firstFloor[random.Next(firstFloor.Count)];
                    guard++;
                }
            }

            Trace(graph, grid, grid[0, secondStart], random);
        }

        for (int pathIndex = 2; pathIndex < pathCount; pathIndex++)
        {
            int start = firstFloor[random.Next(firstFloor.Count)];
            Trace(graph, grid, grid[0, start], random);
        }

        // Pathless rooms are removed. Only rooms that a path touched stay on the map.
        for (int floor = 0; floor < template.FloorCount; floor++)
        {
            for (int column = 0; column < template.ColumnCount; column++)
            {
                MapRoom room = grid[floor, column];
                if (room != null && room.HasPath)
                {
                    graph.Rooms.Add(room);
                }
            }
        }

        return graph;
    }

    private static void Trace(MapGraph graph, MapRoom[,] grid, MapRoom current, System.Random random)
    {
        int floorCount = grid.GetLength(0);
        while (current != null && current.Floor < floorCount)
        {
            int nextFloorIndex = current.Floor;
            List<MapRoom> candidates = ClosestRooms(grid, current, nextFloorIndex);
            for (int i = candidates.Count - 1; i >= 0; i--)
            {
                if (WouldCross(graph, current, candidates[i]))
                {
                    candidates.RemoveAt(i);
                }
            }

            if (candidates.Count == 0)
            {
                return;
            }

            MapRoom next = candidates[random.Next(candidates.Count)];
            MapGraph.Connect(graph, current, next);
            current = next;
        }
    }

    // The three closest open rooms on the next floor. On a full row that is one column left, the same column, and one column right.
    private static List<MapRoom> ClosestRooms(MapRoom[,] grid, MapRoom current, int nextFloorIndex)
    {
        int width = grid.GetLength(1);
        List<MapRoom> open = new();
        for (int column = 0; column < width; column++)
        {
            MapRoom room = grid[nextFloorIndex, column];
            if (room != null)
            {
                open.Add(room);
            }
        }

        open.Sort((a, b) =>
        {
            int distanceA = Math.Abs(a.Column - current.Column);
            int distanceB = Math.Abs(b.Column - current.Column);
            if (distanceA != distanceB)
            {
                return distanceA.CompareTo(distanceB);
            }

            return a.Column.CompareTo(b.Column);
        });

        List<MapRoom> closest = new();
        int take = open.Count < 3 ? open.Count : 3;
        for (int i = 0; i < take; i++)
        {
            closest.Add(open[i]);
        }

        return closest;
    }

    // Two paths between the same floors cross when their columns change order.
    private static bool WouldCross(MapGraph graph, MapRoom from, MapRoom to)
    {
        foreach (MapPath path in graph.Paths)
        {
            if (path.From.Floor != from.Floor || path.To.Floor != to.Floor)
            {
                continue;
            }

            int fromDelta = from.Column - path.From.Column;
            int toDelta = to.Column - path.To.Column;
            if (fromDelta == 0 || toDelta == 0)
            {
                continue;
            }

            if ((fromDelta > 0 && toDelta < 0) || (fromDelta < 0 && toDelta > 0))
            {
                return true;
            }
        }

        return false;
    }

    private static List<int> OpenColumns(MapRoom[,] grid, int floorIndex)
    {
        List<int> columns = new();
        int width = grid.GetLength(1);
        for (int column = 0; column < width; column++)
        {
            if (grid[floorIndex, column] != null)
            {
                columns.Add(column);
            }
        }

        return columns;
    }

    private static int CountOnFloor(MapGraph graph, int floor)
    {
        int count = 0;
        foreach (MapRoom room in graph.Rooms)
        {
            if (room.Floor == floor)
            {
                count++;
            }
        }

        return count;
    }
}
