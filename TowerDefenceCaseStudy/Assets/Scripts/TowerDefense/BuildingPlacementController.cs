using UnityEngine;
using UnityEngine.Events;

namespace TowerDefense
{
    public class BuildingPlacementController : MonoBehaviour
    {
        [SerializeField] private Camera placementCamera;
        [SerializeField] private GridPlacementManager grid;
        [SerializeField] private PlayerEconomy economy;
        [SerializeField] private BuildingDefinition[] availableBuildings;
        [SerializeField] private UnityEvent onFirstBuildingPlaced;

        private BuildingDefinition selectedDefinition;
        private int  selectedBuildingIndex = -1;
        private bool hasPlacedAnyBuilding;
        private Plane gridPlane;

        private void Awake()
        {
            gridPlane = new Plane(Vector3.up, Vector3.zero);
            if (placementCamera == null) placementCamera = Camera.main;
            if (grid == null) grid = FindFirstObjectByType<GridPlacementManager>();
            if (economy == null) economy = FindFirstObjectByType<PlayerEconomy>();
        }

        public BuildingDefinition SelectedBuilding => selectedDefinition;

        public void SelectBuilding(int index)
        {
            if (availableBuildings == null || index < 0 || index >= availableBuildings.Length)
            {
                selectedDefinition    = null;
                selectedBuildingIndex = -1;
                return;
            }

            selectedDefinition    = availableBuildings[index];
            selectedBuildingIndex = index;
        }

        public void TryPlaceAtScreenPosition(Vector2 screenPosition)
        {
            if (selectedDefinition == null || selectedDefinition.prefab == null
                || placementCamera == null || grid == null || economy == null)
            {
                return;
            }

            var ray = placementCamera.ScreenPointToRay(screenPosition);
            if (!gridPlane.Raycast(ray, out var enter))
            {
                return;
            }

            var worldPoint = ray.GetPoint(enter);
            if (!grid.TryGetCellFromWorld(worldPoint, out var cell))
            {
                return;
            }

            if (grid.IsOccupied(cell) || !economy.TrySpend(selectedDefinition.cost))
            {
                return;
            }

            var spawnPosition = grid.GetCellCenterWorld(cell);
            var spawned = Instantiate(selectedDefinition.prefab, spawnPosition, Quaternion.identity);
            if (!spawned.activeSelf)
            {
                spawned.SetActive(true);
            }

            var health = spawned.GetComponent<BuildingHealth>() ?? spawned.AddComponent<BuildingHealth>();
            health.Initialize(selectedDefinition.maxHealth);
            health.SetPlayerDestroyRefund(economy, new CurrencyCost(
                selectedDefinition.cost.coins / 2,
                selectedDefinition.cost.flowers / 2,
                20));

            var income = spawned.GetComponent<BuildingIncome>() ?? spawned.AddComponent<BuildingIncome>();
            income.Initialize(economy, selectedDefinition.incomePerInterval, selectedDefinition.incomeIntervalSeconds, selectedBuildingIndex);

            if (!grid.TryOccupy(cell, spawned))
            {
                Destroy(spawned);
                economy.Add(selectedDefinition.cost.coins, selectedDefinition.cost.flowers, selectedDefinition.cost.xp);
                return;
            }

            var occupant = spawned.GetComponent<GridOccupant>() ?? spawned.AddComponent<GridOccupant>();
            occupant.Initialize(grid, cell);

            ParticleEventManager.Instance?.PlayBuildingPlaced(spawnPosition);
            CameraFollow.Instance?.Shake(0.05f);
            spawned.GetComponent<BuildingAnimator>()?.PlayPlaced();

            if (!hasPlacedAnyBuilding)
            {
                hasPlacedAnyBuilding = true;
                onFirstBuildingPlaced?.Invoke();
            }
        }

        public void Configure(Camera cam, GridPlacementManager g, PlayerEconomy eco,
            BuildingDefinition[] buildings, UnityEvent onFirstPlaced)
        {
            placementCamera = cam;
            grid = g;
            economy = eco;
            availableBuildings = buildings;
            onFirstBuildingPlaced = onFirstPlaced;
        }

        public BuildingDefinition[] GetAvailableBuildings() => availableBuildings;
    }
}
