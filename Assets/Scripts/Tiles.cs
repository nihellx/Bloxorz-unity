using System.Collections.Generic;
using UnityEngine;

public class FloorTile : Tile
{
    public FloorTile(Vector2Int cell, GameObject view) : base(cell, view)
    {
    }
}

public class GoalTile : Tile
{
    public GoalTile(Vector2Int cell, GameObject view) : base(cell, view)
    {
    }

    public override bool IsFloor => false;
    public override bool IsGoal => true;
}

public class TeleportTile : Tile
{
    public TeleportTile Partner { get; set; }

    public TeleportTile(Vector2Int cell, GameObject view) : base(cell, view)
    {
    }

    public override bool TryGetTeleportTarget(out Vector2Int target)
    {
        if (Partner == null)
        {
            target = Cell;
            return false;
        }

        target = Partner.Cell;
        return true;
    }
}

public class BridgeTile : Tile
{
    private bool isActive;

    public BridgeTile(Vector2Int cell, GameObject view) : base(cell, view)
    {
        view.SetActive(false);
    }

    public override bool IsFloor => isActive;

    public void Activate()
    {
        isActive = true;
        View.SetActive(true);
    }
}

public class ButtonTile : Tile
{
    private readonly List<BridgeTile> bridges = new List<BridgeTile>();
    private bool isPressed;

    public ButtonTile(Vector2Int cell, GameObject view) : base(cell, view)
    {
    }

    public void Link(BridgeTile bridge)
    {
        bridges.Add(bridge);
    }

    public override void OnLanded()
    {
        if (isPressed)
        {
            return;
        }

        isPressed = true;
        SFX.Play("button");

        foreach (BridgeTile bridge in bridges)
        {
            bridge.Activate();
        }
    }
}