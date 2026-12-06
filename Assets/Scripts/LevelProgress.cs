using UnityEngine.SceneManagement;

public static class LevelProgress
{
    public static int CurrentIndex { get; private set; }

    public static void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public static void Next(int levelCount)
    {
        CurrentIndex++;

        if (CurrentIndex >= levelCount)
        {
            CurrentIndex = 0;
            SceneManager.LoadScene("End");
        }
        else
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}