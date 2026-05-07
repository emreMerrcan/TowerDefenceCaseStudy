using UnityEngine;

namespace TowerDefense
{
    public class BuildingIncome : MonoBehaviour
    {
        [SerializeField] private PlayerEconomy economy;
        [SerializeField] private int   coinsPerInterval;
        [SerializeField] private int   flowersPerInterval;
        [SerializeField] private int   xpPerInterval;
        [SerializeField] private float intervalSeconds = 5f;

        [Header("Collection Indicator")]
        [Tooltip("Child GameObject shown/hidden when resources are ready. " +
                 "If it has an Animator, the 'IndicatorPop' trigger is fired on show.")]
        [SerializeField] private GameObject readyIndicator;

        public event System.Action OnBecameReady;
        public event System.Action OnCollected;

        private static readonly int IndicatorPopHash = Animator.StringToHash("IndicatorPop");

        private float         timer;
        private BuildingHealth health;
        private Animator       indicatorAnimator;
        private int            buildingTypeIndex;

        public bool IsReady { get; private set; }

        private void Awake()
        {
            if (economy == null)
                economy = FindFirstObjectByType<PlayerEconomy>();

            health = GetComponent<BuildingHealth>();
            if (health != null)
                health.OnCollapse += HideIndicator;

            if (readyIndicator != null)
            {
                readyIndicator.SetActive(false);
                indicatorAnimator = readyIndicator.GetComponent<Animator>();
            }

            timer = intervalSeconds;
        }

        private void OnDestroy()
        {
            if (health != null)
                health.OnCollapse -= HideIndicator;
        }

        public void Initialize(PlayerEconomy configuredEconomy, CurrencyCost income, float interval, int typeIndex = 0)
        {
            economy            = configuredEconomy;
            coinsPerInterval   = income.coins;
            flowersPerInterval = income.flowers;
            xpPerInterval      = income.xp;
            intervalSeconds    = Mathf.Max(0.1f, interval);
            buildingTypeIndex  = typeIndex;
            ResetCycle();
        }

        private void Update()
        {
            if (health != null && !health.IsAlive) return;
            if (IsReady) return;

            timer -= Time.deltaTime;
            if (timer <= 0f)
            {
                IsReady = true;

                if (readyIndicator != null)
                {
                    readyIndicator.SetActive(true);
                    indicatorAnimator?.SetTrigger(IndicatorPopHash);
                }

                OnBecameReady?.Invoke();
            }
        }

        public CurrencyCost Collect()
        {
            if (!IsReady || economy == null) return default;

            var income = new CurrencyCost(coinsPerInterval, flowersPerInterval, xpPerInterval);
            economy.Add(coinsPerInterval, flowersPerInterval, xpPerInterval);

            if (buildingTypeIndex >= 3)
                ParticleEventManager.Instance?.PlayBuildingSpecialCollected(transform.position);
            else
                ParticleEventManager.Instance?.PlayBuildingCollected(transform.position);
            OnCollected?.Invoke();

            ResetCycle();
            return income;
        }

        private void HideIndicator()
        {
            if (readyIndicator != null) readyIndicator.SetActive(false);
        }

        private void ResetCycle()
        {
            IsReady = false;
            timer   = intervalSeconds;
            if (readyIndicator != null) readyIndicator.SetActive(false);
        }
    }
}
