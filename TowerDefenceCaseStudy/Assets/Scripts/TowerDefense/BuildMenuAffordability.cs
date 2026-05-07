using TMPro;
using UnityEngine;

namespace TowerDefense
{
    public class BuildMenuAffordability : MonoBehaviour
    {
        [SerializeField] private PlayerEconomy              economy;
        [SerializeField] private BuildingPlacementController placer;

        [Header("Per-Card UI  (index matches placer's building list)")]
        [SerializeField] private GameObject[]      shadowOverlays;
        [SerializeField] private TextMeshProUGUI[] priceTexts;

        [Header("Text Colors")]
        [SerializeField] private Color availableColor   = Color.white;
        [SerializeField] private Color unavailableColor = new Color(0.9f, 0.2f, 0.2f);

        private void Awake()
        {
            if (economy == null)
                economy = FindFirstObjectByType<PlayerEconomy>();
            if (placer == null)
                placer = FindFirstObjectByType<BuildingPlacementController>();

            if (economy != null)
                economy.OnCurrencyChanged += Refresh;
        }

        private void Start() => Refresh();

        private void OnDestroy()
        {
            if (economy != null)
                economy.OnCurrencyChanged -= Refresh;
        }

        private void Refresh()
        {
            if (economy == null || placer == null) return;

            var definitions = placer.GetAvailableBuildings();
            if (definitions == null) return;

            int count = definitions.Length;
            for (int i = 0; i < count; i++)
            {
                if (definitions[i] == null) continue;

                bool canAfford = CanAfford(definitions[i].cost);


                shadowOverlays[i].SetActive(!canAfford);

                if (priceTexts != null && i < priceTexts.Length && priceTexts[i] != null)
                    priceTexts[i].color = canAfford ? availableColor : unavailableColor;
            }
        }

        public bool CanAffordBuilding(int index)
        {
            if (economy == null) economy = FindFirstObjectByType<PlayerEconomy>();
            if (placer  == null) placer  = FindFirstObjectByType<BuildingPlacementController>();
            if (economy == null || placer == null) return false;

            var defs = placer.GetAvailableBuildings();
            if (defs == null || index < 0 || index >= defs.Length || defs[index] == null) return false;

            return economy.CanAfford(defs[index].cost);
        }

        private bool CanAfford(CurrencyCost cost) => economy.CanAfford(cost);
    }
}
