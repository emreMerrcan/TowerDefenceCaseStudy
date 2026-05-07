using UnityEngine;

namespace TowerDefense
{
    public class GridVignetteMask : MonoBehaviour
    {
        [SerializeField] private Camera gameCamera;
        [SerializeField] private float groundY = 0f;

        private Plane groundPlane;

        private void Awake()
        {
            if (gameCamera == null) gameCamera = Camera.main;
            groundPlane = new Plane(Vector3.up, Vector3.up * groundY);
            gameObject.SetActive(false);
        }

        private void Update()
        {
            if (gameCamera == null) return;

            var ray = gameCamera.ScreenPointToRay(Input.mousePosition);
            if (groundPlane.Raycast(ray, out var enter))
            {
                transform.position = ray.GetPoint(enter);
            }
        }

        public void Show()
        {
            gameObject.SetActive(true);
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }
    }
}
