using UnityEngine;

namespace TowerDefense
{
    public class PlayerEconomy : MonoBehaviour
    {
        [SerializeField] private int startingCoins   = 100;
        [SerializeField] private int startingFlowers = 20;
        [SerializeField] private int startingXp      = 0;

        [Header("Caps  (0 = uncapped)")]
        [SerializeField] private int maxCoins   = 600;
        [SerializeField] private int maxFlowers = 100;

        public int CurrentCoins { get; private set; }
        public int CurrentFlowers { get; private set; }
        public int CurrentXp { get; private set; }

        public event System.Action OnCurrencyChanged;

        private void Awake()
        {
            CurrentCoins = startingCoins;
            CurrentFlowers = startingFlowers;
            CurrentXp = startingXp;
        }

        public bool CanAfford(CurrencyCost cost)
        {
            return CurrentCoins >= cost.coins && CurrentFlowers >= cost.flowers && CurrentXp >= cost.xp;
        }

        public bool TrySpend(CurrencyCost cost)
        {
            if (!CanAfford(cost))
            {
                return false;
            }

            CurrentCoins -= Mathf.Max(0, cost.coins);
            CurrentFlowers -= Mathf.Max(0, cost.flowers);
            CurrentXp -= Mathf.Max(0, cost.xp);
            OnCurrencyChanged?.Invoke();
            return true;
        }

        public void Add(int coins, int flowers, int xp)
        {
            CurrentCoins   = Clamp(CurrentCoins   + coins,   maxCoins);
            CurrentFlowers = Clamp(CurrentFlowers + flowers, maxFlowers);
            CurrentXp      = Mathf.Max(0, CurrentXp + xp);
            OnCurrencyChanged?.Invoke();
        }

        private static int Clamp(int value, int cap)
        {
            if (value < 0) return 0;
            if (cap > 0 && value > cap) return cap;
            return value;
        }

        public void Configure(int configuredCoins, int configuredFlowers, int configuredXp)
        {
            startingCoins = Mathf.Max(0, configuredCoins);
            startingFlowers = Mathf.Max(0, configuredFlowers);
            startingXp = Mathf.Max(0, configuredXp);
            CurrentCoins = startingCoins;
            CurrentFlowers = startingFlowers;
            CurrentXp = startingXp;
            OnCurrencyChanged?.Invoke();
        }
    }
}
