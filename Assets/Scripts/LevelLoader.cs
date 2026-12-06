using UnityEngine;

public class LevelLoader : MonoBehaviour, ILevelFlow
{
    public PrismController prism;
    public float breakDelay = 1.5f;

    private int levelCount;

    private void Start()
    {
        TextAsset[] levels = LevelParser.LoadAll();
        levelCount = levels.Length;

        int index = LevelProgress.CurrentIndex;
        string[] rows = LevelParser.ParseRows(levels[index]);

        LevelBuilder builder = new LevelBuilder(transform, this, breakDelay);
        Level level = builder.Build(rows);

        LevelPresentation.ApplyBackground(index, levelCount);
        LevelPresentation.FrameCamera(builder.Width, builder.Height);

        GameStats.levelMoves = 0;

        GameHud hud = new GameObject("HUD").AddComponent<GameHud>();
        hud.levelNumber = index + 1;
        hud.levelCount = levelCount;

        prism.transform.position = new Vector3(builder.StartCell.x, 1f, builder.StartCell.y);
        prism.Initialize(level, level, this);
        prism.PlayIntro();
    }

    public void Complete()
    {
        LevelProgress.Next(levelCount);
    }

    public void Restart()
    {
        LevelProgress.Restart();
    }
}