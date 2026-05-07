using UnityEngine;

namespace TowerDefense
{
    public class BuildingAnimator : MonoBehaviour
    {
        [SerializeField] private Animator animator;

        private void Awake()
        {
            if (animator == null)
                animator = GetComponent<Animator>();

            var health = GetComponent<BuildingHealth>();
            if (health != null)
            {
                health.OnHit      += PlayTakeDamage;
                health.OnCollapse += PlayCollapse;
            }

            var income = GetComponent<BuildingIncome>();
            if (income != null)
            {
                income.OnBecameReady += PlayResourceReady;
            }
        }

        private void OnDestroy()
        {
            var health = GetComponent<BuildingHealth>();
            if (health != null)
            {
                health.OnHit      -= PlayTakeDamage;
                health.OnCollapse -= PlayCollapse;
            }

            var income = GetComponent<BuildingIncome>();
            if (income != null)
            {
                income.OnBecameReady -= PlayResourceReady;
            }
        }

        public void PlayPlaced()
        {
            animator?.Play("BuildingPlaced", 0, 0f);
        }

        private void PlayTakeDamage()
        {
            animator?.Play("BuildingAttack", 0, 0f);
        }

        private void PlayCollapse()
        {
            animator?.Play("BuildingCollapse", 0, 0f);
        }

        private void PlayResourceReady()
        {
            animator?.Play("BuildingResourceReady", 0, 0f);
        }
    }
}
