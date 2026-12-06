using System.Linq;
using UnityEngine;

public static class LevelParser
{
    public static TextAsset[] LoadAll()
    {
        return Resources.LoadAll<TextAsset>("")
            .Where(level => level.name.StartsWith("Level"))
            .OrderBy(level => level.name)
            .ToArray();
    }

    public static string[] ParseRows(TextAsset levelFile)
    {
        string text = levelFile.text.Replace("\r", "").TrimEnd('\n');

        return text.Split('\n');
    }
}