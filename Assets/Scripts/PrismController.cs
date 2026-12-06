using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PrismController : MonoBehaviour
{
    public float rollDuration = 0.2f;

    private ILevelQuery query;
    private ILevelEvents events;
    private ILevelFlow flow;
    private bool isRolling;
    private Renderer prismRenderer;

    private void Awake()
    {
        prismRenderer = GetComponent<Renderer>();
        prismRenderer.material.color = new Color(0.95f, 0.45f, 0.3f);
    }

    public void Initialize(ILevelQuery query, ILevelEvents events, ILevelFlow flow)
    {
        this.query = query;
        this.events = events;
        this.flow = flow;
    }

    private void Update()
    {
        if (flow == null)
        {
            return;
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            flow.Restart();
            return;
        }

        if (isRolling)
        {
            return;
        }

        if (Input.GetKeyDown(KeyCode.W))
        {
            StartCoroutine(Roll(Vector3.forward));
        }
        else if (Input.GetKeyDown(KeyCode.S))
        {
            StartCoroutine(Roll(Vector3.back));
        }
        else if (Input.GetKeyDown(KeyCode.A))
        {
            StartCoroutine(Roll(Vector3.left));
        }
        else if (Input.GetKeyDown(KeyCode.D))
        {
            StartCoroutine(Roll(Vector3.right));
        }

        if (events.UpdateTimers(GetOccupiedCells(), Time.deltaTime))
        {
            StartCoroutine(BreakFall());
        }
    }

    public void PlayIntro()
    {
        StartCoroutine(Intro());
    }

    private IEnumerator Intro()
    {
        isRolling = true;

        Vector3 target = transform.position;
        Vector3 start = target + Vector3.up * 12f;

        float elapsed = 0f;
        float duration = 0.8f;

        transform.position = start;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / duration);

            transform.position = Vector3.Lerp(start, target, t * t);

            yield return null;
        }

        transform.position = target;
        isRolling = false;
    }

    private IEnumerator Roll(Vector3 direction)
    {
        isRolling = true;
        events.ResetTimers();

        GameStats.levelMoves++;
        GameStats.totalMoves++;

        Bounds bounds = prismRenderer.bounds;
        Vector3 extents = bounds.extents;

        Vector3 pivot = bounds.center + new Vector3(
            direction.x * extents.x,
            -extents.y,
            direction.z * extents.z
        );

        Vector3 axis = Vector3.Cross(Vector3.up, direction);

        float elapsed = 0f;
        float previousAngle = 0f;

        while (elapsed < rollDuration)
        {
            elapsed += Time.deltaTime;

            float angle = Mathf.Min(elapsed / rollDuration, 1f) * 90f;

            transform.RotateAround(pivot, axis, angle - previousAngle);
            previousAngle = angle;

            yield return null;
        }

        SnapToGrid();
        SFX.Play("roll", 0.5f, 0.4f);

        yield return StartCoroutine(CheckState());
        isRolling = false;
    }

    private void SnapToGrid()
    {
        Vector3 position = transform.position;

        transform.position = new Vector3(
            Mathf.Round(position.x * 2f) / 2f,
            Mathf.Round(position.y * 2f) / 2f,
            Mathf.Round(position.z * 2f) / 2f
        );

        Vector3 angles = transform.eulerAngles;

        transform.rotation = Quaternion.Euler(
            Mathf.Round(angles.x / 90f) * 90f,
            Mathf.Round(angles.y / 90f) * 90f,
            Mathf.Round(angles.z / 90f) * 90f
        );
    }

    private IEnumerator CheckState()
    {
        List<Vector2Int> cells = GetOccupiedCells();

        events.Land(cells);

        Vector2Int anchor = cells[0];
        bool isStanding = cells.Count == 1;
        bool isOnGoal = isStanding && query.IsGoal(anchor.x, anchor.y);
        bool isSafe = true;

        foreach (Vector2Int cell in cells)
        {
            if (!query.HasFloor(cell.x, cell.y))
            {
                isSafe = false;
            }
        }

        Vector2Int target = Vector2Int.zero;
        bool canTeleport = isStanding && events.TryGetTeleportTarget(anchor.x, anchor.y, out target);

        if (isOnGoal)
        {
            SFX.Play("win");

            yield return StartCoroutine(Fall());
            flow.Complete();
        }
        else if (!isSafe)
        {
            SFX.Play("fall");

            yield return StartCoroutine(Fall());
            flow.Restart();
        }
        else if (canTeleport)
        {
            SFX.Play("teleport");

            transform.position = new Vector3(target.x, 1f, target.y);
        }
    }

    private IEnumerator Fall()
    {
        float elapsed = 0f;
        Vector3 start = transform.position;

        while (elapsed < 0.5f)
        {
            elapsed += Time.deltaTime;
            transform.position = start + Vector3.down * (elapsed * elapsed * 20f);

            yield return null;
        }
    }

    private IEnumerator BreakFall()
    {
        isRolling = true;

        SFX.Play("fall");

        yield return StartCoroutine(Fall());
        flow.Restart();
    }

    private List<Vector2Int> GetOccupiedCells()
    {
        Bounds bounds = prismRenderer.bounds;

        int minX = Mathf.RoundToInt(bounds.center.x - bounds.extents.x + 0.5f);
        int maxX = Mathf.RoundToInt(bounds.center.x + bounds.extents.x - 0.5f);
        int minZ = Mathf.RoundToInt(bounds.center.z - bounds.extents.z + 0.5f);
        int maxZ = Mathf.RoundToInt(bounds.center.z + bounds.extents.z - 0.5f);

        List<Vector2Int> cells = new List<Vector2Int>();

        for (int x = minX; x <= maxX; x++)
        {
            for (int z = minZ; z <= maxZ; z++)
            {
                cells.Add(new Vector2Int(x, z));
            }
        }

        return cells;
    }
}