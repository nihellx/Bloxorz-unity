using UnityEngine;

public static class GameStats
{
    public static int totalMoves;
    public static int levelMoves;
    public static float totalTime;

    public static void Reset()
    {
        totalMoves = 0;
        levelMoves = 0;
        totalTime = 0f;
    }

    public static int GetScore()
    {
        return Mathf.Max(0, 10000 - totalMoves * 20 - Mathf.RoundToInt(totalTime) * 5);
    }
}