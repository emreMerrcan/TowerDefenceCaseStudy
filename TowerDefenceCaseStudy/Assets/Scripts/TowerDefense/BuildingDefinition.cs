using UnityEngine;

namespace TowerDefense
{
    [System.Serializable]
    public class BuildingDefinition
    {
        public string id          = "BasicBuilding";
        public string displayName = "Basic Building";
        public CurrencyCost cost                = new(80, 0, 0);
        public CurrencyCost incomePerInterval   = new(20, 0, 0);
        public float        incomeIntervalSeconds = 5f;
        public int          maxHealth           = 100;
        public Color        menuColor           = Color.white;
        public GameObject   prefab;
    }
}
