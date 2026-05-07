using UnityEngine;

namespace TowerDefense
{
    public class SpawnPointGizmo : MonoBehaviour
    {
        [SerializeField] private float radius = 0.25f;
        [SerializeField] private Color color  = new(1f, 0.4f, 0.2f, 0.9f);

        private void OnDrawGizmos()
        {
            Gizmos.color = color;
            Gizmos.DrawSphere(transform.position, radius);
        }
    }
}
