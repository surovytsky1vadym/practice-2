using UnityEngine;

public static class MazeData
{
    public static readonly int[,] Grid = {
        {1,1,1,1,1,1,1,1,1,1,1,1,1,1,1},
        {1,0,0,0,0,0,0,1,0,0,0,0,0,0,1},
        {1,0,1,1,0,1,0,1,0,1,0,1,1,0,1},
        {1,0,0,0,0,0,0,0,0,0,0,0,0,0,1},
        {1,0,1,1,0,1,0,1,0,1,0,1,1,0,1},
        {1,0,0,0,0,1,0,0,0,1,0,0,0,0,1},
        {1,1,1,1,0,1,1,0,1,1,0,1,1,1,1},
        {1,0,0,0,0,0,0,0,0,0,0,0,0,0,1},
        {1,1,1,1,0,1,1,0,1,1,0,1,1,1,1},
        {1,0,0,0,0,1,0,0,0,1,0,0,0,0,1},
        {1,0,1,1,0,1,0,1,0,1,0,1,1,0,1},
        {1,0,0,0,0,0,0,0,0,0,0,0,0,0,1},
        {1,0,1,1,0,1,0,1,0,1,0,1,1,0,1},
        {1,0,0,0,0,0,0,1,0,0,0,0,0,0,1},
        {1,1,1,1,1,1,1,1,1,1,1,1,1,1,1},
    };

    public static int Rows => Grid.GetLength(0);
    public static int Cols => Grid.GetLength(1);

    public static bool IsWall(int col, int row)
    {
        if (col < 0 || col >= Cols || row < 0 || row >= Rows) return true;
        return Grid[row, col] == 1;
    }

    public static bool IsWalkable(int col, int row) => !IsWall(col, row);

    public static Vector3 CellToWorld(int col, int row)
    {
        return new Vector3(col, -row, 0);
    }

    public static Vector2Int WorldToCell(Vector3 worldPos)
    {
        return new Vector2Int(Mathf.RoundToInt(worldPos.x), Mathf.RoundToInt(-worldPos.y));
    }

    public static bool CanMoveFrom(int col, int row, Vector2Int worldDir)
    {
        int newCol = col + worldDir.x;
        int newRow = row - worldDir.y;
        return IsWalkable(newCol, newRow);
    }

    public static Vector2Int NextCell(int col, int row, Vector2Int worldDir)
    {
        return new Vector2Int(col + worldDir.x, row - worldDir.y);
    }
}
