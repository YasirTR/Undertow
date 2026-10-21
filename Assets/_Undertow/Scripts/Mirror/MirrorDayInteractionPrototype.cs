using System.Collections;
using Undertow.Progression;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Undertow.Mirror
{
    /// <summary>Sandbox E interaction; the shared player interaction system can call TryInteract later.</summary>
    [RequireComponent(typeof(Collider))]
    public sealed class MirrorDayInteractionPrototype : MonoBehaviour
    {
        [SerializeField] private Camera sourceCamera;
        [SerializeField] private PrototypeDayProgression progression;
        [SerializeField, Min(0.5f)] private float interactionDistance = 6f;
        [SerializeField, Min(0.05f)] private float fadeDuration = 0.7f;
        [SerializeField, Min(0f)] private float blackScreenDuration = 0.3f;

        private Collider mirrorCollider;
        private CanvasGroup fadeGroup;
        private GameObject fadeObject;
        private Coroutine transition;

        private void Awake() => mirrorCollider = GetComponent<Collider>();

        private void Update()
        {
            if (Keyboard.current?.eKey.wasPressedThisFrame != true) return;
            Camera view = sourceCamera != null ? sourceCamera : Camera.main;
            if (view == null) return;
            if (!Physics.Raycast(view.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f)),
                    out RaycastHit hit, interactionDistance, ~0, QueryTriggerInteraction.Ignore))
                return;
            if (hit.collider == mirrorCollider) TryInteract();
        }

        public bool TryInteract()
        {
            if (transition != null || progression == null) return false;
            if (!progression.TryBeginDayTransition())
            {
                Debug.Log("Ayna: önce tüketim koşulu tamamlanmalı.", this);
                return false;
            }

            transition = StartCoroutine(AdvanceWithFade());
            return true;
        }

        private IEnumerator AdvanceWithFade()
        {
            EnsureFadeCanvas();
            yield return FadeTo(1f);
            if (blackScreenDuration > 0f)
                yield return new WaitForSecondsRealtime(blackScreenDuration);
            progression.CompleteDayTransition();
            yield return FadeTo(0f);
            transition = null;
        }

        private IEnumerator FadeTo(float target)
        {
            float start = fadeGroup.alpha;
            float elapsed = 0f;
            while (elapsed < fadeDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                fadeGroup.alpha = Mathf.Lerp(start, target, Mathf.Clamp01(elapsed / fadeDuration));
                yield return null;
            }
            fadeGroup.alpha = target;
        }

        private void EnsureFadeCanvas()
        {
            if (fadeGroup != null) return;
            fadeObject = new GameObject("MirrorDayFade", typeof(RectTransform), typeof(Canvas), typeof(CanvasGroup));
            Canvas canvas = fadeObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 1000;
            fadeGroup = fadeObject.GetComponent<CanvasGroup>();
            fadeGroup.alpha = 0f;
            fadeGroup.blocksRaycasts = false;
            fadeGroup.interactable = false;

            var imageObject = new GameObject("BlackOverlay", typeof(RectTransform), typeof(Image));
            imageObject.transform.SetParent(fadeObject.transform, false);
            RectTransform rect = imageObject.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            Image image = imageObject.GetComponent<Image>();
            image.color = Color.black;
            image.raycastTarget = false;
        }

        private void OnDisable()
        {
            if (transition != null)
            {
                StopCoroutine(transition);
                progression?.CancelDayTransition();
                transition = null;
            }
            if (fadeObject != null) Destroy(fadeObject);
            fadeObject = null;
            fadeGroup = null;
        }
    }
}
