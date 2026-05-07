using System.Collections;
using UnityEngine;

namespace TowerDefense
{
    public class EnemySpawner : MonoBehaviour
    {
        [SerializeField] private GameObject[] enemyPrefabs;
        [SerializeField] private Transform[]  spawnPoints;
        [SerializeField] private float        spawnRateSeconds = 2f;
        [SerializeField] private bool         startActive;

        [Header("Enemies Coming Warning")]
        [Tooltip("Animator on any scene object. Must have an 'EnemiesComingTrigger' Trigger parameter.")]
        [SerializeField] private Animator warningAnimator;

        [Header("Camera Zoom-Out")]
        [SerializeField] private Camera gameCamera;
        [Tooltip("Orthographic size the camera starts at (should match your scene default).")]
        [SerializeField] private float cameraStartSize   = 6f;
        [Tooltip("Orthographic size to zoom out to when enemies start spawning.")]
        [SerializeField] private float cameraTargetSize  = 8f;
        [Tooltip("Duration of the zoom-out in seconds.")]
        [SerializeField] private float cameraZoomDuration = 1f;

        private static readonly int EnemiesComingHash = Animator.StringToHash("EnemiesComingTrigger");

        private bool  isActive;
        private float timer;

        private void Start()
        {
            if (gameCamera == null) gameCamera = Camera.main;

            isActive = startActive;
            timer    = spawnRateSeconds;

            if (startActive)
                PlayWarningEffects();
        }

        private void Update()
        {
            if (!isActive || enemyPrefabs == null || enemyPrefabs.Length == 0
                || spawnPoints == null || spawnPoints.Length == 0)
            {
                return;
            }

            timer -= Time.deltaTime;
            if (timer > 0f) return;

            timer = spawnRateSeconds;
            var point      = spawnPoints[Random.Range(0, spawnPoints.Length)];
            var prefabIndex = Mathf.Clamp(GetRandomEnemyPrefabIndex(), 0, enemyPrefabs.Length - 1);
            var enemy = Instantiate(enemyPrefabs[prefabIndex], point.position, point.rotation);
            if (!enemy.activeSelf) enemy.SetActive(true);
        }

        public int GetRandomEnemyPrefabIndex() => Random.Range(0, 3);

        public void ActivateSpawner()
        {
            if (isActive) return;
            isActive = true;
            PlayWarningEffects();
        }

        private void PlayWarningEffects()
        {
            warningAnimator?.SetTrigger(EnemiesComingHash);

            if (gameCamera != null)
                StartCoroutine(ZoomCamera());
        }

        private IEnumerator ZoomCamera()
        {
            float elapsed   = 0f;
            float startSize = cameraStartSize;

            gameCamera.orthographicSize = startSize;

            while (elapsed < cameraZoomDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / cameraZoomDuration);
                t = t * t * (3f - 2f * t);
                gameCamera.orthographicSize = Mathf.Lerp(startSize, cameraTargetSize, t);
                yield return null;
            }

            gameCamera.orthographicSize = cameraTargetSize;
        }

        public void Configure(GameObject[] prefabs, Transform[] points, float spawnRate, bool active)
        {
            enemyPrefabs     = prefabs;
            spawnPoints      = points;
            spawnRateSeconds = Mathf.Max(0.1f, spawnRate);
            startActive      = active;
            isActive         = active;
            timer            = spawnRateSeconds;
        }
    }
}
