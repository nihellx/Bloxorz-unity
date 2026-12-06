using System.Collections.Generic;
using UnityEngine;

public interface ILevelQuery
{
    bool HasFloor(int x, int z);
    bool IsGoal(int x, int z);
}

public interface ILevelEvents
{
    void ResetTimers();
    bool UpdateTimers(List<Vector2Int> cells, float deltaTime);
    void Land(List<Vector2Int> cells);
    bool TryGetTeleportTarget(int x, int z, out Vector2Int target);
}

public interface ILevelFlow
{
    void Complete();
    void Restart();
}