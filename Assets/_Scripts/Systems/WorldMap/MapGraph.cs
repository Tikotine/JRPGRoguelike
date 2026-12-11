using System.Collections.Generic;

// The rooms and paths left after generation.
public class MapGraph
{
    public int FloorCount { get; set; }
    public int ColumnCount { get; set; }
    public List<MapRoom> Rooms { get; } = new();
    public List<MapPath> Paths { get; } = new();
    public MapRoom BossRoom { get; set; }

    public static void Connect(MapGraph graph, MapRoom from, MapRoom to)
    {
        if (from == null || to == null || from == to)
        {
            return;
        }

        foreach (MapRoom next in from.NextRooms)
        {
            if (next == to)
            {
                return;
            }
        }

        from.NextRooms.Add(to);
        to.PreviousRooms.Add(from);
        graph.Paths.Add(new MapPath(from, to));
    }
}
