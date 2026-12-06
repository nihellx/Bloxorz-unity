using System.Collections;
using UnityEngine;

public class BreakableTile : Tile
{
    private static readonly Color dangerColor = new Color(0.8f, 0.1f, 0.1f);

    private readonly float breakDelay;
    private readonly MonoBehaviour runner;
    private readonly Renderer viewRenderer;
    private readonly Color normalColor;

    private float timer;
    private bool isBroken;

    public BreakableTile(Vector2Int cell, GameObject view, float breakDelay, MonoBehaviour runner) : base(cell, view)
    {
        this.breakDelay = breakDelay;
        this.runner = runner;

        viewRenderer = view.GetComponent<Renderer>();
        normalColor = viewRenderer.material.color;
    }

    public override bool IsFloor => !isBroken;

    public override bool OnOccupied(float deltaTime)
    {
        if (isBroken)
        {
            return false;
        }

        timer += deltaTime;

        float progress = timer / breakDelay;
        float shake = Mathf.Sin(timer * 60f) * 0.03f * progress;

        View.transform.position = new Vector3(Cell.x + shake, -0.5f, Cell.y);
        viewRenderer.material.color = Color.Lerp(normalColor, dangerColor, progress);

        if (timer >= breakDelay)
        {
            isBroken = true;
            SFX.Play("break");
            runner.StartCoroutine(BreakAnimation());

            return true;
        }

        return false;
    }

    public override void ResetOccupied()
    {
        if (isBroken)
        {
            return;
        }

        timer = 0f;
        View.transform.position = new Vector3(Cell.x, -0.5f, Cell.y);
        viewRenderer.material.color = normalColor;
    }

    private IEnumerator BreakAnimation()
    {
        float elapsed = 0f;
        float duration = 0.6f;
        Vector3 start = View.transform.position;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            View.transform.position = start + Vector3.down * (elapsed * elapsed * 15f);
            View.transform.Rotate(0f, 0f, 180f * Time.deltaTime);
            View.transform.localScale = Vector3.one * Mathf.Max(0f, 1f - elapsed / duration);

            yield return null;
        }

        UnityEngine.Object.Destroy(View);
    }
}