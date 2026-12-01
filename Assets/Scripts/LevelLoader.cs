using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelLoader : MonoBehaviour
{
    public PrismController prism;

    private static int currentLevelIndex;

    private HashSet<Vector2Int> floorCells = new HashSet<Vector2Int>();
    private Vector2Int goalCell = new Vector2Int(-999, -999);
    private int levelCount;

    private void Start()
    {
        TextAsset[] levels = Resources.LoadAll<TextAsset>("")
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

                if (symbol == '.' || symbol == 'S')
                {
                    floorCells.Add(new Vector2Int(column, z));
                    CreateTile(column, z);
                }

                if (symbol == 'S')
                {
                    prism.transform.position = new Vector3(column, 1f, z);
                }

                if (symbol == 'G')
                {
                    goalCell = new Vector2Int(column, z);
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

    private void CreateTile(int x, int z)
    {
        GameObject tile = GameObject.CreatePrimitive(PrimitiveType.Cube);

        tile.name = "Tile";
        tile.transform.SetParent(transform);
        tile.transform.position = new Vector3(x, -0.5f, z);
    }
}