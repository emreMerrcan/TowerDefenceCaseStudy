using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TowerDefense
{
    public class ResourceCollectionFX : MonoBehaviour
    {
        [Header("Canvas")]
        [Tooltip("Screen Space Overlay canvas where particles and texts are spawned.")]
        [SerializeField] private Canvas overlayCanvas;

        [Header("HUD Targets — assign the Slider or icon RectTransform for each currency")]
        [SerializeField] private RectTransform coinTarget;
        [SerializeField] private RectTransform flowerTarget;
        [SerializeField] private RectTransform xpTarget;

        [Header("Sprites (optional — solid colour square used as fallback)")]
        [SerializeField] private Sprite coinSprite;
        [SerializeField] private Sprite flowerSprite;
        [SerializeField] private Sprite xpSprite;

        [Header("Particle Colours")]
        [SerializeField] private Color coinColor   = new Color(1.00f, 0.85f, 0.10f);
        [SerializeField] private Color flowerColor = new Color(1.00f, 0.40f, 0.90f);
        [SerializeField] private Color xpColor     = new Color(0.20f, 0.90f, 1.00f);

        [Header("Particle count")]
        [SerializeField] private int coinParticles   = 5;
        [SerializeField] private int flowerParticles = 4;
        [SerializeField] private int xpParticles     = 3;
        [SerializeField] private Vector2 particleSize = new Vector2(28f, 28f);

        [Header("Phase 1 — Burst")]
        [Tooltip("Duration of the outward burst.")]
        [SerializeField] private float burstDuration    = 0.28f;
        [Tooltip("Min/max screen-pixel distance to fly during burst.")]
        [SerializeField] private float minBurstDistance = 35f;
        [SerializeField] private float maxBurstDistance = 85f;
        [Tooltip("Tiny initial jitter so particles don't stack on exactly the same pixel.")]
        [SerializeField] private float spawnJitter = 8f;

        [Header("Phase 2 — Pause")]
        [SerializeField] private float pauseDuration = 0.18f;

        [Header("Phase 3 — Fly to target")]
        [Tooltip("SmoothDamp smooth time. Lower = snappier, higher = floatier.")]
        [SerializeField] private float smoothTime        = 0.18f;
        [Tooltip("Maximum time before the particle is force-destroyed (safety net).")]
        [SerializeField] private float maxFlyDuration    = 1.20f;
        [Tooltip("Pixel distance at which the particle is considered arrived.")]
        [SerializeField] private float arrivalThreshold  = 10f;
        [Tooltip("Fade and shrink begin when this fraction of maxFlyDuration has elapsed.")]
        [SerializeField][Range(0f, 1f)] private float fadeStartFraction = 0.60f;

        [Header("Floating Text")]
        [Tooltip("Prefab with a TextMeshProUGUI component. This script sets its text and colour.")]
        [SerializeField] private GameObject resourceTextPrefab;
        [SerializeField] private Color coinTextColor   = Color.yellow;
        [SerializeField] private Color flowerTextColor = new Color(0.3f, 0.6f, 1f);
        [SerializeField] private Color xpTextColor     = new Color(0.2f, 0.9f, 0.3f);
        [Tooltip("Screen pixels per second the text drifts upward.")]
        [SerializeField] private float textFloatSpeed       = 35f;
        [Tooltip("Seconds the text is fully visible before fading begins.")]
        [SerializeField] private float textPresenceDuration = 1f;
        [Tooltip("Seconds to fade from fully opaque to invisible.")]
        [SerializeField] private float textFadeDuration     = 1f;
        [Tooltip("Vertical pixel gap between stacked texts when multiple resources are collected.")]
        [SerializeField] private float textStackOffset      = 34f;

        private Camera     gameCamera;
        private RuntimeHud hud;

        private void Awake()
        {
            gameCamera = Camera.main;
            if (overlayCanvas == null)
                overlayCanvas = FindFirstObjectByType<Canvas>();
            hud = FindFirstObjectByType<RuntimeHud>();
        }

        public void SpawnCollection(Vector3 worldPos, int coins, int flowers, int xp)
        {
            if (gameCamera == null || overlayCanvas == null) return;

            var screenOrigin = (Vector2)gameCamera.WorldToScreenPoint(worldPos);

            if (coins   > 0 && coinTarget   != null)
                Burst(screenOrigin, coinTarget,   coinSprite,   coinColor,   coinParticles,   () => hud?.PulseCoinSlider());
            if (flowers > 0 && flowerTarget != null)
                Burst(screenOrigin, flowerTarget, flowerSprite, flowerColor, flowerParticles, () => hud?.PulseFlowerSlider());
            if (xp      > 0 && xpTarget     != null)
                Burst(screenOrigin, xpTarget,     xpSprite,     xpColor,     xpParticles,     () => hud?.PulseXpSlider());

            SpawnFloatingTexts(screenOrigin, coins, flowers, xp);
        }

        private void SpawnFloatingTexts(Vector2 screenOrigin, int coins, int flowers, int xp)
        {
            if (resourceTextPrefab == null) return;

            int stackIndex = 0;
            if (coins   > 0) SpawnFloatingText(screenOrigin, stackIndex++, coins,   coinTextColor);
            if (flowers > 0) SpawnFloatingText(screenOrigin, stackIndex++, flowers, flowerTextColor);
            if (xp      > 0) SpawnFloatingText(screenOrigin, stackIndex,   xp,      xpTextColor);
        }

        private void SpawnFloatingText(Vector2 screenOrigin, int stackIndex, int amount, Color color)
        {
            var obj = Instantiate(resourceTextPrefab, overlayCanvas.transform);
            obj.transform.SetAsLastSibling();

            var tmp = obj.GetComponent<TextMeshProUGUI>();
            if (tmp == null)
            {
                Destroy(obj);
                return;
            }

            tmp.text     = $"+ {amount}";
            tmp.color    = color;
            tmp.fontSize = Mathf.Lerp(20f, 30f, Mathf.Clamp01(amount / 100f));

            var rt = obj.GetComponent<RectTransform>();
            rt.position = screenOrigin + Vector2.down * (stackIndex * textStackOffset);

            StartCoroutine(AnimateFloatingText(rt, tmp, color));
        }

        private IEnumerator AnimateFloatingText(RectTransform rt, TextMeshProUGUI tmp, Color baseColor)
        {
            var startPos = (Vector2)rt.position;
            float elapsed = 0f;

            while (elapsed < textPresenceDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                rt.position = startPos + Vector2.up * (textFloatSpeed * elapsed);
                yield return null;
            }

            float floatOffset = textFloatSpeed * elapsed;
            float fadeElapsed = 0f;

            while (fadeElapsed < textFadeDuration)
            {
                fadeElapsed += Time.unscaledDeltaTime;
                float alpha = Mathf.Lerp(1f, 0f, fadeElapsed / textFadeDuration);
                tmp.color   = new Color(baseColor.r, baseColor.g, baseColor.b, alpha);
                rt.position = startPos + Vector2.up * (floatOffset + textFloatSpeed * fadeElapsed);
                yield return null;
            }

            Destroy(rt.gameObject);
        }

        private void Burst(Vector2 screenOrigin, RectTransform target,
            Sprite sprite, Color color, int count, System.Action onParticleArrived)
        {
            for (var i = 0; i < count; i++)
                StartCoroutine(AnimateParticle(screenOrigin, target, sprite, color, onParticleArrived));
        }

        private IEnumerator AnimateParticle(Vector2 origin, RectTransform target,
            Sprite sprite, Color baseColor, System.Action onParticleArrived)
        {
            var obj = new GameObject("FxParticle");
            obj.transform.SetParent(overlayCanvas.transform, false);
            obj.transform.SetAsLastSibling();

            var img = obj.AddComponent<Image>();
            img.raycastTarget = false;
            if (sprite != null) { img.sprite = sprite; img.preserveAspect = true; }
            img.color = baseColor;

            var rt = img.rectTransform;
            rt.sizeDelta = particleSize;
            rt.pivot     = Vector2.one * 0.5f;

            var spawnPos = origin + Random.insideUnitCircle * spawnJitter;
            rt.position  = spawnPos;

            var burstDir  = Random.insideUnitCircle.normalized;
            var burstDist = Random.Range(minBurstDistance, maxBurstDistance);
            var burstEnd  = spawnPos + burstDir * burstDist;

            var elapsed = 0f;
            while (elapsed < burstDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                var t = Mathf.Clamp01(elapsed / burstDuration);

                var easedT = 1f - Mathf.Pow(1f - t, 3f);
                rt.position = Vector2.Lerp(spawnPos, burstEnd, easedT);
                yield return null;
            }

            rt.position = burstEnd;

            elapsed = 0f;
            while (elapsed < pauseDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                yield return null;
            }

            var flyPos      = burstEnd;
            var flyVelocity = Vector2.zero;
            elapsed = 0f;

            while (elapsed < maxFlyDuration)
            {
                elapsed += Time.unscaledDeltaTime;

                var targetScreenPos = GetScreenCenter(target);

                flyPos = Vector2.SmoothDamp(
                    flyPos, targetScreenPos,
                    ref flyVelocity,
                    smoothTime, float.MaxValue,
                    Time.unscaledDeltaTime);

                rt.position = flyPos;

                var flyT  = elapsed / maxFlyDuration;
                var fadeT = Mathf.InverseLerp(fadeStartFraction, 1f, flyT);
                var alpha = Mathf.Lerp(1f, 0f, fadeT);
                var scale = Mathf.Lerp(1f, 0f, fadeT);

                rt.localScale = Vector3.one * scale;
                img.color     = new Color(baseColor.r, baseColor.g, baseColor.b, alpha);

                if (Vector2.Distance(flyPos, targetScreenPos) < arrivalThreshold)
                {
                    onParticleArrived?.Invoke();
                    break;
                }

                yield return null;
            }

            onParticleArrived?.Invoke();
            Destroy(obj);
        }

        private static Vector2 GetScreenCenter(RectTransform rt)
        {
            var corners = new Vector3[4];
            rt.GetWorldCorners(corners);
            return new Vector2(
                (corners[0].x + corners[2].x) * 0.5f,
                (corners[0].y + corners[2].y) * 0.5f);
        }
    }
}
