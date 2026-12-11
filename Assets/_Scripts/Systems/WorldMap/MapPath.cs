// A line from one room to a room on the next floor.
public class MapPath
{
    public MapRoom From { get; }
    public MapRoom To { get; }

    public MapPath(MapRoom from, MapRoom to)
    {
        From = from;
        To = to;
    }
}
