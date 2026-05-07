using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace TowerDefense
{
    public class BuildMenuItemDrag : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        [SerializeField] private BuildingPlacementController placementController;
        [SerializeField] private int buildingIndex;

        [Header("Ghost")]
        [Tooltip("Sprite displayed on the drag ghost. If left empty a solid colour is used instead.")]
        [SerializeField] private Sprite ghostSprite;
        [SerializeField] private Color ghostColor = new Color(1f, 1f, 1f, 0.65f);
        [SerializeField] private Vector2 ghostSize = new Vector2(80f, 80f);

        [Header("Grid Vignette")]
        [Tooltip("World-space GridVignetteMask that shows while dragging. Auto-found if left empty.")]
        [SerializeField] private GridVignetteMask gridVignetteMask;

        [Header("Affordability")]
        [Tooltip("Drag the BuildMenuAffordability component here to prevent dragging when too expensive.")]
        [SerializeField] private BuildMenuAffordability affordability;

        private GameObject ghost;
        private Canvas     rootCanvas;
        private Camera     cam;
        private GridPlacementManager grid;
        private Plane      groundPlane;

        private bool isDragging;

        private void Awake()
        {
            if (placementController == null)
                placementController = FindFirstObjectByType<BuildingPlacementController>();

            if (affordability == null)
                affordability = FindFirstObjectByType<BuildMenuAffordability>();

            rootCanvas = GetComponentInParent<Canvas>();
            if (rootCanvas == null)
                rootCanvas = FindFirstObjectByType<Canvas>();

            cam  = Camera.main;
            grid = FindFirstObjectByType<GridPlacementManager>();

            groundPlane = new Plane(Vector3.up, Vector3.zero);

            if (gridVignetteMask == null)
                gridVignetteMask = FindFirstObjectByType<GridVignetteMask>(FindObjectsInactive.Include);
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            if (affordability != null && !affordability.CanAffordBuilding(buildingIndex))
            {
                isDragging = false;
                return;
            }

            isDragging = true;

            placementController?.SelectBuilding(buildingIndex);
            SpawnGhost(GetSnappedScreenPosition(eventData.position));
            gridVignetteMask?.Show();
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (!isDragging || ghost == null) return;
            ghost.transform.position = GetSnappedScreenPosition(eventData.position);
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            if (!isDragging) return;
            isDragging = false;

            DestroyGhost();
            gridVignetteMask?.Hide();

            if (placementController != null)
            {
                placementController.TryPlaceAtScreenPosition(eventData.position);
                placementController.SelectBuilding(-1);
            }
        }

        private Vector2 GetSnappedScreenPosition(Vector2 screenPos)
        {
            if (cam == null || grid == null) return screenPos;

            var ray = cam.ScreenPointToRay(screenPos);
            if (!groundPlane.Raycast(ray, out float enter)) return screenPos;

            var worldPos = ray.GetPoint(enter);
            if (!grid.TryGetCellFromWorld(worldPos, out var cell)) return screenPos;

            var cellCenter = grid.GetCellCenterWorld(cell);
            return cam.WorldToScreenPoint(cellCenter);
        }

        private void SpawnGhost(Vector2 screenPosition)
        {
            if (rootCanvas == null) return;

            ghost = new GameObject("DragGhost");
            ghost.transform.SetParent(rootCanvas.transform, false);
            ghost.transform.SetAsLastSibling();

            var img = ghost.AddComponent<Image>();
            img.raycastTarget = false;

            if (ghostSprite != null)
            {
                img.sprite = ghostSprite;
                img.color  = ghostColor;
                img.preserveAspect = true;
            }
            else
            {
                img.color = ghostColor;
            }

            var rect = ghost.GetComponent<RectTransform>();
            rect.sizeDelta = ghostSize;
            rect.pivot     = new Vector2(0.5f, 0.5f);
            ghost.transform.position = screenPosition;
        }

        private void DestroyGhost()
        {
            if (ghost == null) return;
            Destroy(ghost);
            ghost = null;
        }

        public void Configure(BuildingPlacementController controller, int index, Color color,
            Sprite sprite = null)
        {
            placementController = controller;
            buildingIndex       = index;
            ghostColor          = color;
            ghostSprite         = sprite;
        }
    }
}
