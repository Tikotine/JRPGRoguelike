using System.Collections.Generic;
using UnityEngine;

// The grid of positions where a room may be generated. A closed cell never receives a room.
public class MapTemplate
{
    public int FloorCount { get; }
    public int ColumnCount { get; }
    private readonly List<Vector2Int> closedCells;

    public MapTemplate(int floorCount, int columnCount, List<Vector2Int> closedCells)
    {
        FloorCount = Mathf.Max(1, floorCount);
        ColumnCount = Mathf.Max(1, columnCount);
        this.closedCells = closedCells;
    }

    // Floor is 1-based. Column 0 is the left side of the grid.
    public bool CanGenerateRoom(int floor, int column)
    {
        if (floor < 1 || floor > FloorCount || column < 0 || column >= ColumnCount)
        {
            return false;
        }

        if (closedCells == null)
        {
            return true;
        }

        foreach (Vector2Int cell in closedCells)
        {
            if (cell.x == column && cell.y == floor)
            {
                return false;
            }
        }

        return true;
    }
}
