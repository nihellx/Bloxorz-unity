using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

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
    private HashSet<Vector2Int> buttonCells = new HashSet<Vector2Int>();
    private Dictionary<Vector2Int, GameObject> bridgeTiles = new Dictionary<Vector2Int, GameObject>();
    private bool bridgesActive;
    private Vector2Int goalCell = new Vector2Int(-999, -999);
    private int levelCount;

    private void Start()
    {
        TextAsset[] levels = Resources.LoadAll<TextAsset>("")
            .Where(level => level.name.StartsWith("Level"))
            .OrderBy(level => level.name)
            .ToArray();

        levelCount = levels.Length;
        GameStats.levelMoves = 0;

        GameHud hud = new GameObject("HUD").AddComponent<GameHud>();
        hud.levelNumber = currentLevelIndex + 1;
        hud.levelCount = levelCount;
        float progress = levelCount > 1 ? (float)currentLevelIndex / (levelCount - 1) : 0f;

        float hue = Mathf.Repeat(Mathf.Lerp(0.38f, -0.08f, progress), 1f);
        float saturation = Mathf.Lerp(0.45f, 0.6f, progress);
        float brightness = Mathf.Lerp(0.9f, 0.35f, progress);

        Camera.main.backgroundColor = Color.HSVToRGB(hue, saturation, brightness);

        string text = levels[currentLevelIndex].text.Replace("\r", "").TrimEnd('\n');
        string[] rows = text.Split('\n');

        for (int row = 0; row < rows.Length; row++)
        {
            for (int column = 0; column < rows[row].Length; column++)
            {
                char symbol = rows[row][column];
                int z = rows.Length - 1 - row;
                Vector2Int cell = new Vector2Int(column, z);


                if (symbol == 'B')
                {
                    floorCells.Add(cell);

                    GameObject buttonTile = CreateTile(column, z);
                    buttonTile.GetComponent<Renderer>().material.color = new Color(0.9f, 0.2f, 0.2f);

                    buttonCells.Add(cell);
                }

                if (symbol == '=')
                {
                    GameObject bridgeTile = CreateTile(column, z);
                    bridgeTile.GetComponent<Renderer>().material.color = new Color(0.9f, 0.8f, 0.2f);
                    bridgeTile.SetActive(false);

                    bridgeTiles[cell] = bridgeTile;
                }

                if (symbol == '.' || symbol == 'S')
                {
                    floorCells.Add(cell);

                    GameObject floorTile = CreateTile(column, z);

                    if (symbol == 'S')
                    {
                        floorTile.GetComponent<Renderer>().material.color = new Color(0.5f, 0.9f, 0.6f);
                    }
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

                    GameObject goalTile = CreateTile(column, z);
                    goalTile.transform.localScale = new Vector3(1f, 0.05f, 1f);
                    goalTile.transform.position = new Vector3(column, -0.5f, z);
                    goalTile.GetComponent<Renderer>().material.color = new Color(0.05f, 0.05f, 0.1f);
                }
            }
        }
        int maxWidth = 0;

        foreach (string mapRow in rows)
        {
            maxWidth = Mathf.Max(maxWidth, mapRow.Length);
        }

        Vector3 center = new Vector3((maxWidth - 1) / 2f, 0f, (rows.Length - 1) / 2f);
        float distance = Mathf.Max(maxWidth * 0.8f, rows.Length * 1.2f) + 5f;

        Camera.main.transform.rotation = Quaternion.Euler(60f, 0f, 0f);
        Camera.main.transform.position = center - Camera.main.transform.forward * distance;
        prism.PlayIntro();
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
        foreach (Vector2Int cell in breakTimers.Keys)
        {
            if (breakableTiles.ContainsKey(cell))
            {
                breakableTiles[cell].transform.position = new Vector3(cell.x, -0.5f, cell.y);
                breakableTiles[cell].GetComponent<Renderer>().material.color = new Color(1f, 0.6f, 0.2f);
            }
        }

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

            GameObject tile = breakableTiles[cell];

            float shake = Mathf.Sin(time * 60f) * 0.03f * (time / breakDelay);
            tile.transform.position = new Vector3(cell.x + shake, -0.5f, cell.y);
            tile.GetComponent<Renderer>().material.color = Color.Lerp(
                new Color(1f, 0.6f, 0.2f),
                new Color(0.8f, 0.1f, 0.1f),
                time / breakDelay
            );

            if (time >= breakDelay)
            {
                SFX.Play("break");
                StartCoroutine(BreakTile(tile));
                breakableTiles.Remove(cell);
                floorCells.Remove(cell);

                return true;
            }
        }

        return false;
    }

    private IEnumerator BreakTile(GameObject tile)
    {
        float elapsed = 0f;
        float duration = 0.6f;
        Vector3 start = tile.transform.position;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            tile.transform.position = start + Vector3.down * (elapsed * elapsed * 15f);
            tile.transform.Rotate(0f, 0f, 180f * Time.deltaTime);
            tile.transform.localScale = Vector3.one * Mathf.Max(0f, 1f - elapsed / duration);

            yield return null;
        }

        Destroy(tile);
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

        Color baseColor = (x + z) % 2 == 0
            ? new Color(0.85f, 0.88f, 0.95f)
            : new Color(0.7f, 0.75f, 0.88f);

        tile.GetComponent<Renderer>().material.color = baseColor;

        return tile;
    }

    public void ActivateButtons(List<Vector2Int> occupiedCells)
    {
        if (bridgesActive)
        {
            return;
        }

        foreach (Vector2Int cell in occupiedCells)
        {
            if (buttonCells.Contains(cell))
            {
                bridgesActive = true;
                SFX.Play("button");
                foreach (KeyValuePair<Vector2Int, GameObject> bridge in bridgeTiles)
                {
                    bridge.Value.SetActive(true);
                    floorCells.Add(bridge.Key);
                }

                return;
            }
        }
    }
}