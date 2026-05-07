using UnityEngine;

namespace TowerDefense
{
    public class ParticleEventManager : MonoBehaviour
    {
        public static ParticleEventManager Instance { get; private set; }

        [Header("Building Events")]
        [SerializeField] private GameObject buildingPlacedFx;
        [SerializeField] private GameObject buildingHitFx;
        [SerializeField] private GameObject buildingDestroyedFx;
        [SerializeField] private GameObject buildingCollectedFx;
        [Tooltip("Alternative collection FX used by building types 4 and 5.")]
        [SerializeField] private GameObject buildingSpecialCollectedFx;

        [Header("Enemy Events")]
        [SerializeField] private GameObject goblinDeathFx;

        private void Awake()
        {
            if (Instance == null) Instance = this;
            else Destroy(gameObject);
        }

        public void PlayBuildingPlaced(Vector3 worldPos)         => Play(buildingPlacedFx,         worldPos);
        public void PlayBuildingHit(Vector3 worldPos)            => Play(buildingHitFx,             worldPos);
        public void PlayBuildingDestroyed(Vector3 worldPos)      => Play(buildingDestroyedFx,       worldPos);
        public void PlayBuildingCollected(Vector3 worldPos)      => Play(buildingCollectedFx,       worldPos);
        public void PlayBuildingSpecialCollected(Vector3 worldPos) => Play(buildingSpecialCollectedFx, worldPos);
        public void PlayGoblinDeath(Vector3 worldPos)            => Play(goblinDeathFx,              worldPos);

        private static void Play(GameObject prefab, Vector3 worldPos)
        {
            if (prefab == null) return;

            var instance = Instantiate(prefab, worldPos, Quaternion.Euler(-90f, 0f, 0f));

            var ps = instance.GetComponent<ParticleSystem>();
            if (ps != null)
            {
                var main     = ps.main;
                var lifetime = main.startLifetime;
                var maxLife  = lifetime.mode == ParticleSystemCurveMode.Constant
                    ? lifetime.constant
                    : lifetime.constantMax;
                Destroy(instance, main.duration + maxLife + 0.25f);
            }
            else
            {
                Destroy(instance, 4f);
            }
        }
    }
}
