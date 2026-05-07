using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

namespace TowerDefense
{
    public class UIHoverScale : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [Tooltip("Scale when the cursor is NOT over the element.")]
        [SerializeField] private float normalScale = 1f;
        [Tooltip("Scale when the cursor IS over the element.")]
        [SerializeField] private float hoverScale  = 1.1f;
        [Tooltip("How fast the scale lerps. Higher = snappier.")]
        [SerializeField] private float lerpSpeed   = 10f;

        private Coroutine activeCoroutine;

        public void OnPointerEnter(PointerEventData eventData) => ScaleTo(hoverScale);
        public void OnPointerExit(PointerEventData eventData)  => ScaleTo(normalScale);

        private void ScaleTo(float target)
        {
            if (activeCoroutine != null) StopCoroutine(activeCoroutine);
            activeCoroutine = StartCoroutine(LerpScale(target));
        }

        private IEnumerator LerpScale(float target)
        {
            while (!Mathf.Approximately(transform.localScale.x, target))
            {
                float next = Mathf.Lerp(transform.localScale.x, target, lerpSpeed * Time.unscaledDeltaTime);
                transform.localScale = Vector3.one * next;
                yield return null;
            }
            transform.localScale = Vector3.one * target;
            activeCoroutine = null;
        }
    }
}
