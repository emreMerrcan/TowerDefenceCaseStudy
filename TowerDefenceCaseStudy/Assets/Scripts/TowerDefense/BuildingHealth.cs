using UnityEngine;
using UnityEngine.Events;

namespace TowerDefense
{
    public class BuildingHealth : MonoBehaviour
    {
        [SerializeField] private int maxHealth = 100;
        [SerializeField] private UnityEvent onDestroyed;

        [Header("Collapse")]
        [Tooltip("Seconds between triggering the collapse animation and actually destroying the GameObject. " +
                 "Set to 0 for instant destruction.")]
        [SerializeField] private float collapseDelay = 0f;

        [Header("Camera Shake")]
        [SerializeField] private float hitShakeIntensity      = 0.04f;
        [SerializeField] private float collapseShakeIntensity = 0.08f;

        public event System.Action OnHit;
        public event System.Action OnCollapse;

        public int  CurrentHealth { get; private set; }
        public int  MaxHealth     => maxHealth;
        public bool IsAlive       => CurrentHealth > 0;

        private PlayerEconomy refundEconomy;
        private CurrencyCost  playerDestroyRefund;

        public CurrencyCost PlayerDestroyRefund => playerDestroyRefund;

        private bool collapseStarted;

        private void Awake()
        {
            CurrentHealth = maxHealth;
        }

        private void OnEnable()
        {
            BuildingRegistry.Register(this);
        }

        private void OnDisable()
        {
            BuildingRegistry.Unregister(this);
        }

        public void Initialize(int health)
        {
            maxHealth     = Mathf.Max(1, health);
            CurrentHealth = maxHealth;
        }

        public void SetPlayerDestroyRefund(PlayerEconomy eco, CurrencyCost refund)
        {
            refundEconomy       = eco;
            playerDestroyRefund = refund;
        }

        public void TakeDamage(int amount, bool fromPlayer = false)
        {
            if (!IsAlive || collapseStarted) return;

            CurrentHealth -= Mathf.Max(0, amount);

            if (CurrentHealth > 0)
            {
                OnHit?.Invoke();
                ParticleEventManager.Instance?.PlayBuildingHit(transform.position);
                CameraFollow.Instance?.Shake(hitShakeIntensity);
            }
            else
            {
                CurrentHealth  = 0;
                collapseStarted = true;

                BuildingRegistry.Unregister(this);

                if (fromPlayer && refundEconomy != null)
                {
                    refundEconomy.Add(
                        playerDestroyRefund.coins,
                        playerDestroyRefund.flowers,
                        playerDestroyRefund.xp);
                }

                OnCollapse?.Invoke();
                ParticleEventManager.Instance?.PlayBuildingDestroyed(transform.position);
                CameraFollow.Instance?.Shake(collapseShakeIntensity, collapseDelay * 0.5f);

                onDestroyed?.Invoke();
                Destroy(gameObject, collapseDelay);
            }
        }
    }
}
