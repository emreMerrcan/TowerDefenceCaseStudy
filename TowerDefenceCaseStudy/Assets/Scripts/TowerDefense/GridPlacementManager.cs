using System.Collections.Generic;
using UnityEngine;

namespace TowerDefense
{
    public class GridPlacementManager : MonoBehaviour
    {
        [SerializeField] private int width = 10;
        [SerializeField] private int height = 10;
        [SerializeField] private float cellSize = 1f;
        [SerializeField] private Vector3 origin = Vector3.zero;

        private readonly Dictionary<Vector2Int, GameObject> occupiedCells = new();

        public bool TryGetCellFromWorld(Vector3 worldPosition, out Vector2Int cell)
        {
            var local = worldPosition - origin;
            var x = Mathf.FloorToInt(local.x / cellSize);
            var y = Mathf.FloorToInt(local.z / cellSize);
            cell = new Vector2Int(x, y);
            return IsWithinBounds(cell);
        }

        public Vector3 GetCellCenterWorld(Vector2Int cell)
        {
            return origin + new Vector3((cell.x + 0.5f) * cellSize, 0f, (cell.y + 0.5f) * cellSize);
        }

        public bool IsOccupied(Vector2Int cell)
        {
            return occupiedCells.ContainsKey(cell);
        }

        public bool TryOccupy(Vector2Int cell, GameObject building)
        {
            if (!IsWithinBounds(cell) || IsOccupied(cell))
            {
                return false;
            }

            occupiedCells[cell] = building;
            return true;
        }

        public void Release(Vector2Int cell, GameObject occupant)
        {
            if (occupiedCells.TryGetValue(cell, out var current) && current == occupant)
            {
                occupiedCells.Remove(cell);
            }
        }

        private bool IsWithinBounds(Vector2Int cell)
        {
            return cell.x >= 0 && cell.y >= 0 && cell.x < width && cell.y < height;
        }

        public void Configure(int configuredWidth, int configuredHeight, float configuredCellSize, Vector3 configuredOrigin)
        {
            width = Mathf.Max(1, configuredWidth);
            height = Mathf.Max(1, configuredHeight);
            cellSize = Mathf.Max(0.1f, configuredCellSize);
            origin = configuredOrigin;
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = new Color(0.2f, 0.8f, 1f, 0.35f);
            for (var x = 0; x <= width; x++)
            {
                var start = origin + new Vector3(x * cellSize, 0f, 0f);
                var end = origin + new Vector3(x * cellSize, 0f, height * cellSize);
                Gizmos.DrawLine(start, end);
            }

            for (var y = 0; y <= height; y++)
            {
                var start = origin + new Vector3(0f, 0f, y * cellSize);
                var end = origin + new Vector3(width * cellSize, 0f, y * cellSize);
                Gizmos.DrawLine(start, end);
            }

            Gizmos.color = new Color(1f, 0.35f, 0.2f, 0.45f);
            foreach (var cell in occupiedCells.Keys)
            {
                var center = GetCellCenterWorld(cell);
                Gizmos.DrawCube(center + Vector3.up * 0.02f, new Vector3(cellSize * 0.9f, 0.04f, cellSize * 0.9f));
            }
        }
    }
}
