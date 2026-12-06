using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class EndScreen : MonoBehaviour
{
    private void Start()
    {
        Camera.main.clearFlags = CameraClearFlags.SolidColor;
        Camera.main.backgroundColor = new Color32(20, 20, 40, 255);

        GameObject canvasObject = new GameObject("Canvas");
        Canvas canvas = canvasObject.AddComponent<Canvas>();

        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();

        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        canvasObject.AddComponent<GraphicRaycaster>();

        int minutes = Mathf.FloorToInt(GameStats.totalTime / 60f);
        int seconds = Mathf.FloorToInt(GameStats.totalTime % 60f);

        Color orange = new Color32(255, 154, 0, 255);
        Color lightGray = new Color32(200, 205, 225, 255);

        CreateText(canvasObject.transform, "Title", "YOU WIN", 150f, orange, new Vector2(0f, 340f), new Vector2(1400f, 220f));
        CreateText(canvasObject.transform, "Score", "Score: " + GameStats.GetScore(), 90f, Color.white, new Vector2(0f, 150f), new Vector2(1400f, 140f));
        CreateText(canvasObject.transform, "Moves", "Moves: " + GameStats.totalMoves, 56f, lightGray, new Vector2(0f, 40f), new Vector2(1400f, 90f));
        CreateText(canvasObject.transform, "Time", "Time: " + minutes.ToString("00") + ":" + seconds.ToString("00"), 56f, lightGray, new Vector2(0f, -40f), new Vector2(1400f, 90f));

        CreateButton(canvasObject.transform, "Play Again", new Color32(232, 90, 12, 255), new Vector2(0f, -190f), PlayAgain);
        CreateButton(canvasObject.transform, "Main Menu", new Color32(30, 36, 64, 255), new Vector2(0f, -340f), BackToMenu);
    }

    public void PlayAgain()
    {
        GameStats.Reset();
        SceneManager.LoadScene("Game");
    }

    public void BackToMenu()
    {
        GameStats.Reset();
        SceneManager.LoadScene("MainMenu");
    }

    private TMP_Text CreateText(Transform parent, string objectName, string content, float size, Color color, Vector2 position, Vector2 dimensions)
    {
        GameObject textObject = new GameObject(objectName);
        textObject.transform.SetParent(parent, false);

        TextMeshProUGUI text = textObject.AddComponent<TextMeshProUGUI>();

        text.text = content;
        text.fontSize = size;
        text.fontStyle = FontStyles.Bold;
        text.alignment = TextAlignmentOptions.Center;
        text.color = color;

        RectTransform rect = text.rectTransform;

        rect.anchoredPosition = position;
        rect.sizeDelta = dimensions;

        return text;
    }

    private void CreateButton(Transform parent, string label, Color color, Vector2 position, UnityAction action)
    {
        GameObject buttonObject = new GameObject(label + " Button");
        buttonObject.transform.SetParent(parent, false);

        Image image = buttonObject.AddComponent<Image>();

        image.color = color;

        Button button = buttonObject.AddComponent<Button>();

        button.targetGraphic = image;
        button.onClick.AddListener(action);

        RectTransform rect = image.rectTransform;

        rect.anchoredPosition = position;
        rect.sizeDelta = new Vector2(480f, 110f);

        CreateText(buttonObject.transform, "Label", label, 52f, Color.white, Vector2.zero, new Vector2(480f, 110f));
    }
}