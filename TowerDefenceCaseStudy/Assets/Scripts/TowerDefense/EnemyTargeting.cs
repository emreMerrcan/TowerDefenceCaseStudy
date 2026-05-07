using UnityEngine;

namespace TowerDefense
{
    public class EnemyTargeting : MonoBehaviour
    {
        [SerializeField] private float moveSpeed = 2.5f;
        [SerializeField] private float attackRange = 1.2f;
        [SerializeField] private int damagePerHit = 10;
        [SerializeField] private float attackInterval = 1f;
        [SerializeField] private float deathAnimDuration = 2f;
        [SerializeField] private Animator animator;

        private BuildingHealth currentTarget;
        private float nextAttackTime;
        private bool isDead;

        private static readonly int IsRunningHash  = Animator.StringToHash("IsRunning");
        private static readonly int IsAttackingHash = Animator.StringToHash("IsAttacking");
        private static readonly int DeathHash       = Animator.StringToHash("Death");

        private void Start()
        {
            SetAnimState(running: true, attacking: false);
        }

        private void Update()
        {
            if (isDead) return;

            if (currentTarget == null || !currentTarget.IsAlive)
            {
                currentTarget = FindNearestTarget();
            }

            if (currentTarget == null)
            {
                SetAnimState(running: true, attacking: false);
                return;
            }

            var direction = currentTarget.transform.position - transform.position;
            direction.y = 0f;
            var distance = direction.magnitude;

            if (distance > attackRange)
            {
                SetAnimState(running: true, attacking: false);
                transform.position += direction.normalized * (moveSpeed * Time.deltaTime);
                if (direction.sqrMagnitude > 0.01f)
                {
                    transform.rotation = Quaternion.LookRotation(direction.normalized, Vector3.up);
                }
                return;
            }

            SetAnimState(running: false, attacking: true);
            if (Time.time >= nextAttackTime)
            {
                nextAttackTime = Time.time + attackInterval;
                currentTarget.TakeDamage(damagePerHit);
            }
        }

        public void OnDeath()
        {
            isDead = true;
            enabled = false;

            SetAnimState(running: false, attacking: false);
            if (animator != null)
            {
                animator.SetTrigger(DeathHash);
            }

            ParticleEventManager.Instance?.PlayGoblinDeath(transform.position);
            CameraFollow.Instance?.Shake(0.1f);

            Destroy(gameObject, deathAnimDuration);
        }

        private void SetAnimState(bool running, bool attacking)
        {
            if (animator == null) return;
            animator.SetBool(IsRunningHash, running);
            animator.SetBool(IsAttackingHash, attacking);
        }

        private BuildingHealth FindNearestTarget()
        {
            var all = BuildingRegistry.All;
            BuildingHealth nearest = null;
            var nearestSqr = float.MaxValue;
            var pos = transform.position;

            for (var i = 0; i < all.Count; i++)
            {
                var b = all[i];
                if (b == null || !b.IsAlive) continue;

                var sqr = (b.transform.position - pos).sqrMagnitude;
                if (sqr < nearestSqr)
                {
                    nearestSqr = sqr;
                    nearest = b;
                }
            }

            return nearest;
        }
    }
}
