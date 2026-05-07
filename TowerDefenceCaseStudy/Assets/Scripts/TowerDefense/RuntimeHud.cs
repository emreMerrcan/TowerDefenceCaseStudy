using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace TowerDefense
{
    public class RuntimeHud : MonoBehaviour
    {
        public const int MaxCoins   = 600;
        public const int MaxFlowers = 100;
        public const int MaxXp      = 500;

        [Header("Economy")]
        [SerializeField] private PlayerEconomy economy;

        [Header("Sliders")]
        [SerializeField] private Slider coinSlider;
        [SerializeField] private Slider flowerSlider;
        [SerializeField] private Slider xpSlider;

        [Header("Labels")]
        [SerializeField] private TextMeshProUGUI coinLabel;
        [SerializeField] private TextMeshProUGUI flowerLabel;
        [SerializeField] private TextMeshProUGUI xpLabel;

        [Header("Game Over")]
        [SerializeField] private GameObject gameOverPanel;
        [Tooltip("Animator on any scene object with a 'GameOver' Trigger parameter.")]
        [SerializeField] private Animator   gameOverAnimator;
        [Tooltip("Seconds before Scene 0 is loaded after game over.")]
        [SerializeField] private float      gameOverSceneDelay = 2f;

        [Header("Lerp Settings")]
        [Tooltip("Speed at which displayed values rise after the collection delay.")]
        [SerializeField] private float lerpUpSpeed   = 5f;
        [Tooltip("Speed at which displayed values fall (spending — no delay).")]
        [SerializeField] private float lerpDownSpeed = 20f;
        [Tooltip("Seconds to wait before the display starts lerping up toward collected income.")]
        [SerializeField] private float collectionDelay = 1f;

        [Header("Slider Pulse")]
        [Tooltip("Maximum scale a slider reaches when particles are arriving.")]
        [SerializeField] private float pulseScale        = 1.15f;
        [Tooltip("How much each arriving particle charges the scale toward pulseScale.")]
        [SerializeField] private float pulseChargeAmount = 0.04f;
        [Tooltip("How fast the scale decays back to 1 when no particles are arriving.")]
        [SerializeField] private float pulseDecaySpeed   = 4f;

        private float lerpTargetCoins;
        private float lerpTargetFlowers;
        private float lerpTargetXp;

        private float displayCoins;
        private float displayFlowers;
        private float displayXp;

        private float coinSliderScale   = 1f;
        private float flowerSliderScale = 1f;
        private float xpSliderScale     = 1f;

        private static readonly int GameOverHash = Animator.StringToHash("GameOver");
        private bool gameOverTriggered;

        private void Awake()
        {
            gameOverPanel.SetActive(true);

            if (economy == null)
                economy = FindFirstObjectByType<PlayerEconomy>();

            if (economy != null)
                economy.OnCurrencyChanged += OnEconomyChanged;

            BuildingRegistry.OnAllBuildingsDestroyed += TriggerGameOver;

            InitSlider(coinSlider,   MaxCoins);
            InitSlider(flowerSlider, MaxFlowers);
            InitSlider(xpSlider,     MaxXp);
        }

        private void Start()
        {
            if (economy != null)
            {
                displayCoins   = lerpTargetCoins   = economy.CurrentCoins;
                displayFlowers = lerpTargetFlowers = economy.CurrentFlowers;
                displayXp      = lerpTargetXp      = economy.CurrentXp;
            }
            ApplyDisplay();
        }

        private void OnDestroy()
        {
            if (economy != null)
                economy.OnCurrencyChanged -= OnEconomyChanged;

            BuildingRegistry.OnAllBuildingsDestroyed -= TriggerGameOver;
        }

        private void Update()
        {
            DecaySliderScales();

            if (economy == null || gameOverTriggered) return;

            displayCoins   = LerpCurrency(displayCoins,   lerpTargetCoins);
            displayFlowers = LerpCurrency(displayFlowers, lerpTargetFlowers);
            displayXp      = LerpCurrency(displayXp,      lerpTargetXp);

            ApplyDisplay();
        }

        private void OnEconomyChanged()
        {
            if (economy == null || gameOverTriggered) return;

            if (economy.CurrentCoins < lerpTargetCoins)
                lerpTargetCoins = economy.CurrentCoins;
            else if (economy.CurrentCoins > lerpTargetCoins)
                StartCoroutine(DelayedTargetUpdate(economy.CurrentCoins, v => lerpTargetCoins = v));

            if (economy.CurrentFlowers < lerpTargetFlowers)
                lerpTargetFlowers = economy.CurrentFlowers;
            else if (economy.CurrentFlowers > lerpTargetFlowers)
                StartCoroutine(DelayedTargetUpdate(economy.CurrentFlowers, v => lerpTargetFlowers = v));

            if (economy.CurrentXp < lerpTargetXp)
                lerpTargetXp = economy.CurrentXp;
            else if (economy.CurrentXp > lerpTargetXp)
                StartCoroutine(DelayedTargetUpdate(economy.CurrentXp, v => lerpTargetXp = v));

            if (economy.CurrentXp >= MaxXp)
                TriggerGameOver();
        }

        private IEnumerator DelayedTargetUpdate(float value, System.Action<float> setter)
        {
            yield return new WaitForSeconds(collectionDelay);
            setter(value);
        }

        public void PulseCoinSlider()
        {
            coinSliderScale = Mathf.Min(coinSliderScale + pulseChargeAmount, pulseScale);
        }

        public void PulseFlowerSlider()
        {
            flowerSliderScale = Mathf.Min(flowerSliderScale + pulseChargeAmount, pulseScale);
        }

        public void PulseXpSlider()
        {
            xpSliderScale = Mathf.Min(xpSliderScale + pulseChargeAmount, pulseScale);
        }

        private void DecaySliderScales()
        {
            float decay = pulseDecaySpeed * Time.unscaledDeltaTime;
            coinSliderScale   = Mathf.Lerp(coinSliderScale,   1f, decay);
            flowerSliderScale = Mathf.Lerp(flowerSliderScale, 1f, decay);
            xpSliderScale     = Mathf.Lerp(xpSliderScale,     1f, decay);

            if (coinSlider   != null) coinSlider.transform.localScale   = Vector3.one * coinSliderScale;
            if (flowerSlider != null) flowerSlider.transform.localScale = Vector3.one * flowerSliderScale;
            if (xpSlider     != null) xpSlider.transform.localScale     = Vector3.one * xpSliderScale;
        }

        private float LerpCurrency(float current, float target)
        {
            float speed = target > current ? lerpUpSpeed : lerpDownSpeed;
            return Mathf.Lerp(current, target, speed * Time.deltaTime);
        }

        private void ApplyDisplay()
        {
            SetSlider(coinSlider,   displayCoins);
            SetSlider(flowerSlider, displayFlowers);
            SetSlider(xpSlider,     displayXp);

            SetLabel(coinLabel,   Mathf.RoundToInt(displayCoins));
            SetLabel(flowerLabel, Mathf.RoundToInt(displayFlowers));
            SetLabel(xpLabel,     Mathf.RoundToInt(displayXp));
        }

        private void TriggerGameOver()
        {
            if (gameOverTriggered) return;
            gameOverTriggered = true;

            if (gameOverPanel != null) gameOverPanel.SetActive(true);
            gameOverAnimator?.SetTrigger(GameOverHash);

            StartCoroutine(LoadScene0AfterDelay());
        }

        private IEnumerator LoadScene0AfterDelay()
        {
            yield return new WaitForSeconds(gameOverSceneDelay);
            SceneManager.LoadScene(0);
        }

        private static void InitSlider(Slider slider, int max)
        {
            if (slider == null) return;
            slider.minValue     = 0;
            slider.maxValue     = max;
            slider.interactable = false;
        }

        private static void SetSlider(Slider slider, float value)
        {
            if (slider != null) slider.value = value;
        }

        private static void SetLabel(TextMeshProUGUI label, int value)
        {
            if (label != null) label.text = value.ToString();
        }

        public void Configure(PlayerEconomy configuredEconomy)
        {
            if (economy != null) economy.OnCurrencyChanged -= OnEconomyChanged;
            economy = configuredEconomy;
            if (economy != null) economy.OnCurrencyChanged += OnEconomyChanged;
        }
    }
}
