using UnityEngine;

namespace TowerDefense
{
    public class EnemyHealth : MonoBehaviour
    {
        [SerializeField] private int maxHealth = 100;

        public int  CurrentHealth { get; private set; }
        public bool IsAlive       => CurrentHealth > 0;

        private void Awake()
        {
            CurrentHealth = maxHealth;
        }

        public bool TakeDamage(int amount)
        {
            if (!IsAlive) return false;

            CurrentHealth -= Mathf.Max(0, amount);
            if (CurrentHealth <= 0)
            {
                CurrentHealth = 0;
                GetComponent<EnemyTargeting>()?.OnDeath();
                return true;
            }

            return false;
        }
    }
}
