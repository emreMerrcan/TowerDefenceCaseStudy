using UnityEngine;
using UnityEngine.EventSystems;

namespace TowerDefense
{
    public class WorldClickHandler : MonoBehaviour
    {
        [SerializeField] private Camera gameCamera;
        [SerializeField] private PlayerEconomy economy;
        [SerializeField] private ResourceCollectionFX collectionFX;
        [SerializeField] private int clickDamage = 100;

        private void Awake()
        {
            if (gameCamera   == null) gameCamera   = Camera.main;
            if (economy      == null) economy      = FindFirstObjectByType<PlayerEconomy>();
            if (collectionFX == null) collectionFX = FindFirstObjectByType<ResourceCollectionFX>();
        }

        private void Update()
        {
            if (!Input.GetMouseButtonDown(0)) return;

            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;

            var ray = gameCamera.ScreenPointToRay(Input.mousePosition);
            if (!Physics.Raycast(ray, out var hit, 1000f)) return;

            var enemyHealth = hit.collider.GetComponentInParent<EnemyHealth>();
            if (enemyHealth != null)
            {
                var worldPos = enemyHealth.transform.position;
                if (enemyHealth.TakeDamage(clickDamage))
                {
                    var goldDrop = Random.Range(10, 21);
                    economy?.Add(goldDrop, 0, 0);
                    collectionFX?.SpawnCollection(worldPos, goldDrop, 0, 0);
                    CameraFollow.Instance?.Shake(0.1f);
                }
                return;
            }

            var buildingHealth = hit.collider.GetComponentInParent<BuildingHealth>();
            if (buildingHealth == null) return;

            var income = buildingHealth.GetComponent<BuildingIncome>();

            if (income != null && income.IsReady)
            {
                var buildingPos = buildingHealth.transform.position;
                var gained      = income.Collect();
                collectionFX?.SpawnCollection(buildingPos, gained.coins, gained.flowers, gained.xp);
            }
            else
            {
                var buildingPos  = buildingHealth.transform.position;
                var refund       = buildingHealth.PlayerDestroyRefund;
                var willDie      = buildingHealth.CurrentHealth <= clickDamage;

                buildingHealth.TakeDamage(clickDamage, fromPlayer: true);

                if (willDie)
                {
                    collectionFX?.SpawnCollection(buildingPos,
                        refund.coins, refund.flowers, refund.xp);
                }
            }
        }
    }
}
