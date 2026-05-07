using UnityEngine;

namespace TowerDefense
{
    [System.Serializable]
    public struct CurrencyCost
    {
        public int coins;
        public int flowers;
        public int xp;

        public CurrencyCost(int configuredCoins, int configuredFlowers, int configuredXp)
        {
            coins   = configuredCoins;
            flowers = configuredFlowers;
            xp      = configuredXp;
        }

        public override string ToString()
        {
            return $"Coins:{coins} Flowers:{flowers} XP:{xp}";
        }
    }
}
