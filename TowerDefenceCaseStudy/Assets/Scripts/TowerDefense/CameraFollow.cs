using UnityEngine;

namespace TowerDefense
{
    public class CameraFollow : MonoBehaviour
    {
        public static CameraFollow Instance { get; private set; }

        [Header("Cursor Follow")]
        [SerializeField] private float followStrength = 3f;
        [SerializeField] private float smoothSpeed    = 5f;

        [Header("Camera Shake")]
        [Tooltip("How quickly shake intensity falls to zero after a hit.")]
        [SerializeField] private float shakeDecayRate = 7f;
        [Tooltip("Maximum positional shake offset in world units.")]
        [SerializeField] private float maxShakeOffset = 0.5f;

        private Vector3 basePosition;
        private Vector3 smoothedPos;
        private Camera  cam;

        private float shakeIntensity;
        private float shakeSustainTimer;

        private void Awake()
        {
            if (Instance == null) Instance = this;
            else { Destroy(gameObject); return; }

            cam = GetComponent<Camera>();
        }

        private void Start()
        {
            basePosition = transform.position;
            smoothedPos  = transform.position;
        }

        private void LateUpdate()
        {
            if (cam == null) return;

            var viewport     = cam.ScreenToViewportPoint(Input.mousePosition);
            var offsetX      = Mathf.Clamp(viewport.x - 0.5f, -0.5f, 0.5f);
            var offsetZ      = Mathf.Clamp(viewport.y - 0.5f, -0.5f, 0.5f);
            var followTarget = basePosition + new Vector3(offsetX, 0f, offsetZ) * followStrength;

            smoothedPos = Vector3.Lerp(smoothedPos, followTarget, smoothSpeed * Time.deltaTime);

            if (shakeSustainTimer > 0f)
            {
                shakeSustainTimer -= Time.unscaledDeltaTime;
            }
            else
            {
                shakeIntensity = Mathf.Lerp(shakeIntensity, 0f,
                    shakeDecayRate * Time.unscaledDeltaTime);
            }

            transform.position = smoothedPos + CurrentShakeOffset();
        }

        private Vector3 CurrentShakeOffset()
        {
            if (shakeIntensity < 0.0005f) return Vector3.zero;
            var noise = new Vector3(
                Mathf.PerlinNoise(Time.unscaledTime * 40f, 0f) - 0.5f,
                0f,
                Mathf.PerlinNoise(0f, Time.unscaledTime * 40f) - 0.5f);
            return noise * (shakeIntensity * maxShakeOffset * 2f);
        }

        public void Shake(float intensity, float sustainDuration = 0f)
        {
            shakeIntensity    = Mathf.Max(shakeIntensity, Mathf.Clamp01(intensity));
            shakeSustainTimer = Mathf.Max(shakeSustainTimer, sustainDuration);
        }

        public void ResetBase()
        {
            basePosition = transform.position;
            smoothedPos  = transform.position;
        }
    }
}
