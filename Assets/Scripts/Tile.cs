using UnityEngine;

public abstract class Tile
{
    public Vector2Int Cell { get; }
    public GameObject View { get; }

    protected Tile(Vector2Int cell, GameObject view)
    {
        Cell = cell;
        View = view;
    }

    public virtual bool IsFloor => true;
    public virtual bool IsGoal => false;

    public virtual void OnLanded()
    {
    }

    public virtual bool OnOccupied(float deltaTime)
    {
        return false;
    }

    public virtual void ResetOccupied()
    {
    }

    public virtual bool TryGetTeleportTarget(out Vector2Int target)
    {
        target = Cell;
        return false;
    }
}