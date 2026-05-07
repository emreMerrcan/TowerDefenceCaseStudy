using UnityEngine;

namespace TowerDefense
{
    public class GridOccupant : MonoBehaviour
    {
        private GridPlacementManager grid;
        private Vector2Int           cell;
        private bool                 isInitialized;

        public void Initialize(GridPlacementManager configuredGrid, Vector2Int configuredCell)
        {
            grid          = configuredGrid;
            cell          = configuredCell;
            isInitialized = true;
        }

        private void OnDestroy()
        {
            if (isInitialized && grid != null)
                grid.Release(cell, gameObject);
        }
    }
}
