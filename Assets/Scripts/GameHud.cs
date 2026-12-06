using UnityEngine;

public class GameHud : MonoBehaviour
{
    public int levelNumber;
    public int levelCount;

    private GUIStyle style;

    private void Update()
    {
        GameStats.totalTime += Time.deltaTime;
    }

    private void OnGUI()
    {
        if (style == null)
        {
            style = new GUIStyle(GUI.skin.label);
            style.fontStyle = FontStyle.Bold;
        }

        int size = Mathf.RoundToInt(Screen.height * 0.03f);
        float lineHeight = size * 1.5f;

        int minutes = Mathf.FloorToInt(GameStats.totalTime / 60f);
        int seconds = Mathf.FloorToInt(GameStats.totalTime % 60f);

        style.fontSize = size;

        DrawLabel(new Rect(20f, 10f, 500f, lineHeight), "Level " + levelNumber + " / " + levelCount);
        DrawLabel(new Rect(20f, 10f + lineHeight, 500f, lineHeight), "Moves: " + GameStats.levelMoves);
        DrawLabel(new Rect(20f, 10f + lineHeight * 2f, 500f, lineHeight), "Time: " + minutes.ToString("00") + ":" + seconds.ToString("00"));
        DrawLabel(new Rect(20f, 10f + lineHeight * 3f, 500f, lineHeight), "Score: " + GameStats.GetScore());
    }

    private void DrawLabel(Rect rect, string text)
    {
        style.normal.textColor = Color.black;
        GUI.Label(new Rect(rect.x + 2f, rect.y + 2f, rect.width, rect.height), text, style);

        style.normal.textColor = Color.white;
        GUI.Label(rect, text, style);
    }
}