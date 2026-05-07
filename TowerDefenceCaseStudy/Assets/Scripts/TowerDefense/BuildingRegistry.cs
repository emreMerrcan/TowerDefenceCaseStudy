using System.Collections.Generic;
using UnityEngine;

namespace TowerDefense
{
    public static class BuildingRegistry
    {
        private static readonly List<BuildingHealth> Buildings = new();
        private static bool hasHadBuildings;

        public static IReadOnlyList<BuildingHealth> All => Buildings;

        public static event System.Action OnAllBuildingsDestroyed;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            Buildings.Clear();
            hasHadBuildings         = false;
            OnAllBuildingsDestroyed = null;
        }

        public static void Register(BuildingHealth building)
        {
            if (building != null && !Buildings.Contains(building))
            {
                Buildings.Add(building);
                hasHadBuildings = true;
            }
        }

        public static void Unregister(BuildingHealth building)
        {
            if (building == null) return;

            if (Buildings.Remove(building) && hasHadBuildings && Buildings.Count == 0)
                OnAllBuildingsDestroyed?.Invoke();
        }
    }
}
