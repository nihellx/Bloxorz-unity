using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelLoader : MonoBehaviour
{
    public PrismController prism;
    public float breakDelay = 1.5f;

    private static int currentLevelIndex;

    private HashSet<Vector2Int> floorCells = new HashSet<Vector2Int>();
    private Dictionary<Vector2Int, GameObject> breakableTiles = new Dictionary<Vector2Int, GameObject>();
    private Dictionary<Vector2Int, float> breakTimers = new Dictionary<Vector2Int, float>();
    private Dictionary<Vector2Int, Vector2Int> teleportTargets = new Dictionary<Vector2Int, Vector2Int>();
    private Dictionary<char, Vector2Int> teleportPending = new Dictionary<char, Vector2Int>();
    private Vector2Int goalCell = new Vector2Int(-999, -999);
    private int levelCount;

    private void Start()
    {
        TextAsset[] levels = Resources.LoadAll<TextAsset>("")
            .Where(level => level.name.StartsWith("Level"))
            .OrderBy(level => level.name)
            .ToArray();

        levelCount = levels.Length;

        string text = levels[currentLevelIndex].text.Replace("\r", "").TrimEnd('\n');
        string[] rows = text.Split('\n');

        for (int row = 0; row < rows.Length; row++)
        {
            for (int column = 0; column < rows[row].Length; column++)
            {
                char symbol = rows[row][column];
                int z = rows.Length - 1 - row;
                Vector2Int cell = new Vector2Int(column, z);

                if (symbol == '.' || symbol == 'S')
                {
                    floorCells.Add(cell);
                    CreateTile(column, z);
                }

                if (symbol == 'K')
                {
                    floorCells.Add(cell);

                    GameObject tile = CreateTile(column, z);
                    tile.GetComponent<Renderer>().material.color = new Color(1f, 0.6f, 0.2f);

                    breakableTiles[cell] = tile;
                }

                if (symbol >= '1' && symbol <= '9')
                {
                    floorCells.Add(cell);

                    GameObject teleportTile = CreateTile(column, z);
                    teleportTile.GetComponent<Renderer>().material.color = new Color(0.3f, 0.6f, 1f);

                    if (teleportPending.ContainsKey(symbol))
                    {
                        teleportTargets[cell] = teleportPending[symbol];
                        teleportTargets[teleportPending[symbol]] = cell;
                    }
                    else
                    {
                        teleportPending[symbol] = cell;
                    }
                }

                if (symbol == 'S')
                {
                    prism.transform.position = new Vector3(column, 1f, z);
                }

                if (symbol == 'G')
                {
                    goalCell = cell;
                }
            }
        }
    }

    public bool HasFloor(int x, int z)
    {
        return floorCells.Contains(new Vector2Int(x, z));
    }

    public bool IsGoal(int x, int z)
    {
        return goalCell == new Vector2Int(x, z);
    }

    public bool TryGetTeleportTarget(int x, int z, out Vector2Int target)
    {
        return teleportTargets.TryGetValue(new Vector2Int(x, z), out target);
    }

    public void ResetBreakTimers()
    {
        breakTimers.Clear();
    }

    public bool UpdateBreakables(List<Vector2Int> occupiedCells, float deltaTime)
    {
        foreach (Vector2Int cell in occupiedCells)
        {
            if (!breakableTiles.ContainsKey(cell))
            {
                continue;
            }

            float time = 0f;
            breakTimers.TryGetValue(cell, out time);

            time += deltaTime;
            breakTimers[cell] = time;

            if (time >= breakDelay)
            {
                Destroy(breakableTiles[cell]);
                breakableTiles.Remove(cell);
                floorCells.Remove(cell);

                return true;
            }
        }

        return false;
    }

    public void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void NextLevel()
    {
        currentLevelIndex++;

        if (currentLevelIndex >= levelCount)
        {
            currentLevelIndex = 0;
            SceneManager.LoadScene("End");
        }
        else
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    private GameObject CreateTile(int x, int z)
    {
        GameObject tile = GameObject.CreatePrimitive(PrimitiveType.Cube);

        tile.name = "Tile";
        tile.transform.SetParent(transform);
        tile.transform.position = new Vector3(x, -0.5f, z);

        return tile;
    }
}