using UnityEngine;

public static class LevelPresentation
{
    public static void ApplyBackground(int levelIndex, int levelCount)
    {
        float progress = levelCount > 1 ? (float)levelIndex / (levelCount - 1) : 0f;

        float hue = Mathf.Repeat(Mathf.Lerp(0.38f, -0.08f, progress), 1f);
        float saturation = Mathf.Lerp(0.45f, 0.6f, progress);
        float brightness = Mathf.Lerp(0.9f, 0.35f, progress);

        Camera.main.backgroundColor = Color.HSVToRGB(hue, saturation, brightness);
    }

    public static void FrameCamera(int width, int height)
    {
        Vector3 center = new Vector3((width - 1) / 2f, 0f, (height - 1) / 2f);
        float distance = Mathf.Max(width * 0.8f, height * 1.2f) + 5f;

        Camera.main.transform.rotation = Quaternion.Euler(60f, 0f, 0f);
        Camera.main.transform.position = center - Camera.main.transform.forward * distance;
    }
}