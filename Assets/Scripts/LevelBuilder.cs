using System.Collections.Generic;
using UnityEngine;

public class LevelBuilder
{
    private readonly Transform parent;
    private readonly MonoBehaviour runner;
    private readonly float breakDelay;

    public int Width { get; private set; }
    public int Height { get; private set; }
    public Vector2Int StartCell { get; private set; }

    public LevelBuilder(Transform parent, MonoBehaviour runner, float breakDelay)
    {
        this.parent = parent;
        this.runner = runner;
        this.breakDelay = breakDelay;
    }

    public Level Build(string[] rows)
    {
        Level level = new Level();

        Dictionary<char, TeleportTile> pendingTeleports = new Dictionary<char, TeleportTile>();
        List<ButtonTile> buttons = new List<ButtonTile>();
        List<BridgeTile> bridges = new List<BridgeTile>();

        Height = rows.Length;

        for (int row = 0; row < rows.Length; row++)
        {
            Width = Mathf.Max(Width, rows[row].Length);

            for (int column = 0; column < rows[row].Length; column++)
            {
                char symbol = rows[row][column];
                Vector2Int cell = new Vector2Int(column, rows.Length - 1 - row);
                Tile tile = CreateTile(symbol, cell);

                if (tile == null)
                {
                    continue;
                }

                level.Add(tile);

                if (symbol == 'S')
                {
                    StartCell = cell;
                }

                TeleportTile teleportTile = tile as TeleportTile;
                ButtonTile buttonTile = tile as ButtonTile;
                BridgeTile bridgeTile = tile as BridgeTile;

                if (teleportTile != null)
                {
                    TeleportTile first;

                    if (pendingTeleports.TryGetValue(symbol, out first))
                    {
                        first.Partner = teleportTile;
                        teleportTile.Partner = first;
                    }
                    else
                    {
                        pendingTeleports[symbol] = teleportTile;
                    }
                }

                if (buttonTile != null)
                {
                    buttons.Add(buttonTile);
                }

                if (bridgeTile != null)
                {
                    bridges.Add(bridgeTile);
                }
            }
        }

        foreach (ButtonTile button in buttons)
        {
            foreach (BridgeTile bridge in bridges)
            {
                button.Link(bridge);
            }
        }

        return level;
    }

    private Tile CreateTile(char symbol, Vector2Int cell)
    {
        if (symbol == '.')
        {
            Color checker = (cell.x + cell.y) % 2 == 0
                ? new Color(0.85f, 0.88f, 0.95f)
                : new Color(0.7f, 0.75f, 0.88f);

            return new FloorTile(cell, CreateCube(cell, checker));
        }

        if (symbol == 'S')
        {
            return new FloorTile(cell, CreateCube(cell, new Color(0.5f, 0.9f, 0.6f)));
        }

        if (symbol == 'G')
        {
            GameObject goalView = CreateCube(cell, new Color(0.05f, 0.05f, 0.1f));
            goalView.transform.localScale = new Vector3(1f, 0.05f, 1f);

            return new GoalTile(cell, goalView);
        }

        if (symbol == 'K')
        {
            return new BreakableTile(cell, CreateCube(cell, new Color(1f, 0.6f, 0.2f)), breakDelay, runner);
        }

        if (symbol >= '1' && symbol <= '9')
        {
            return new TeleportTile(cell, CreateCube(cell, new Color(0.3f, 0.6f, 1f)));
        }

        if (symbol == 'B')
        {
            return new ButtonTile(cell, CreateCube(cell, new Color(0.9f, 0.2f, 0.2f)));
        }

        if (symbol == '=')
        {
            return new BridgeTile(cell, CreateCube(cell, new Color(0.9f, 0.8f, 0.2f)));
        }

        return null;
    }

    private GameObject CreateCube(Vector2Int cell, Color color)
    {
        GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);

        cube.name = "Tile";
        cube.transform.SetParent(parent);
        cube.transform.position = new Vector3(cell.x, -0.5f, cell.y);
        cube.GetComponent<Renderer>().material.color = color;

        return cube;
    }
}