using System.Collections.Generic;
using UnityEngine;

public class Level : ILevelQuery, ILevelEvents
{
    private readonly Dictionary<Vector2Int, Tile> tiles = new Dictionary<Vector2Int, Tile>();

    public void Add(Tile tile)
    {
        tiles[tile.Cell] = tile;
    }

    public bool HasFloor(int x, int z)
    {
        Tile tile;

        return tiles.TryGetValue(new Vector2Int(x, z), out tile) && tile.IsFloor;
    }

    public bool IsGoal(int x, int z)
    {
        Tile tile;

        return tiles.TryGetValue(new Vector2Int(x, z), out tile) && tile.IsGoal;
    }

    public void ResetTimers()
    {
        foreach (Tile tile in tiles.Values)
        {
            tile.ResetOccupied();
        }
    }

    public bool UpdateTimers(List<Vector2Int> cells, float deltaTime)
    {
        foreach (Vector2Int cell in cells)
        {
            Tile tile;

            if (tiles.TryGetValue(cell, out tile) && tile.OnOccupied(deltaTime))
            {
                return true;
            }
        }

        return false;
    }

    public void Land(List<Vector2Int> cells)
    {
        foreach (Vector2Int cell in cells)
        {
            Tile tile;

            if (tiles.TryGetValue(cell, out tile))
            {
                tile.OnLanded();
            }
        }
    }

    public bool TryGetTeleportTarget(int x, int z, out Vector2Int target)
    {
        Tile tile;

        if (tiles.TryGetValue(new Vector2Int(x, z), out tile))
        {
            return tile.TryGetTeleportTarget(out target);
        }

        target = Vector2Int.zero;
        return false;
    }
}