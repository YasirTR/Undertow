using System.Collections;
using Undertow.Interaction;
using Undertow.Player;
using Undertow.Presentation;
using Undertow.UI;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

namespace Undertow.Progression
{
    [DefaultExecutionOrder(-100)]
    public sealed class DayOneIntro : MonoBehaviour
    {
        [SerializeField] private Camera view;
        [SerializeField] private PowderUseGesture gesture;

        public bool IsPlaying { get; private set; }

        private BlockoutFirstPerson movement;
        private PlayerInteractor interactor;
        private RetroCameraLook retro;
        private UniversalAdditionalCameraData cameraData;
        private Image black;
        private Light handLight;
        private int originalMask;
        private CameraClearFlags originalClearFlags;
        private Color originalBackground;
        private bool originalPostProcessing, originalOcclusion;
        private bool restoreMovement, restoreInteraction, cameraStaged;

        private void Awake()
        {
            if (!view || !gesture) return;
            movement = gesture.GetComponent<BlockoutFirstPerson>();
            interactor = gesture.GetComponent<PlayerInteractor>();
            if (!movement || !interactor) return;

            IsPlaying = true;
            restoreMovement = movement.enabled;
            restoreInteraction = interactor.enabled;
            movement.enabled = false;
            interactor.enabled = false;
            retro = view.GetComponent<RetroCameraLook>();
            CreateFade();
            StageCamera();
        }

        private IEnumerator Start()
        {
            if (!IsPlaying) yield break;

            yield return new WaitForSeconds(.12f);
            if (retro) retro.TriggerInterference(.72f);
            gesture.PlayForeground();
            yield return FadeTo(0, .32f);
            while (gesture.IsPlaying) yield return null;

            if (retro) retro.TriggerInterference(.55f);
            yield return FadeTo(1, .22f);
            RestoreCamera();
            yield return FadeTo(0, .48f);
            EndIntro();
        }

        private void Update()
        {
            if (IsPlaying && movement.enabled) movement.enabled = false;
        }

        private void StageCamera()
        {
            originalMask = view.cullingMask;
            originalClearFlags = view.clearFlags;
            originalBackground = view.backgroundColor;
            originalOcclusion = view.useOcclusionCulling;
            cameraData = view.GetUniversalAdditionalCameraData();
            originalPostProcessing = cameraData.renderPostProcessing;
            cameraStaged = true;

            int foreground = 1 << PowderUseGesture.FirstPersonHandLayer;
            view.cullingMask = foreground;
            view.clearFlags = CameraClearFlags.SolidColor;
            view.backgroundColor = new Color(.021f, .017f, .025f);
            view.useOcclusionCulling = false;
            cameraData.renderPostProcessing = false;

            handLight = new GameObject("Opening hand light", typeof(Light)).GetComponent<Light>();
            handLight.transform.SetParent(view.transform, false);
            handLight.transform.localPosition = new Vector3(-.09f, .23f, .09f);
            handLight.type = LightType.Point;
            handLight.range = 1.25f;
            handLight.intensity = .82f;
            handLight.color = new Color(.94f, .81f, .71f);
            handLight.cullingMask = foreground;
        }

        private void CreateFade()
        {
            var canvas = new GameObject("Day 1 opening fade", typeof(Canvas)).GetComponent<Canvas>();
            canvas.transform.SetParent(transform, false);
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = -1;

            var frame = new GameObject("Black", typeof(RectTransform), typeof(Image));
            var rect = (RectTransform)frame.transform;
            rect.SetParent(canvas.transform, false);
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            black = frame.GetComponent<Image>();
            black.color = Color.black;
            black.raycastTarget = false;
        }

        private IEnumerator FadeTo(float alpha, float duration)
        {
            float start = black.color.a;
            for (float elapsed = 0; elapsed < duration; elapsed += Time.deltaTime)
            {
                black.color = new Color(0, 0, 0, Mathf.SmoothStep(start, alpha, elapsed / duration));
                yield return null;
            }

            black.color = new Color(0, 0, 0, alpha);
        }

        private void RestoreCamera()
        {
            if (!cameraStaged) return;
            cameraStaged = false;

            if (view)
            {
                view.cullingMask = originalMask;
                view.clearFlags = originalClearFlags;
                view.backgroundColor = originalBackground;
                view.useOcclusionCulling = originalOcclusion;
            }
            if (cameraData) cameraData.renderPostProcessing = originalPostProcessing;
            if (handLight) Destroy(handLight.gameObject);
        }

        private void EndIntro()
        {
            if (!IsPlaying) return;
            IsPlaying = false;
            RestoreCamera();
            if (black) Destroy(black.transform.parent.gameObject);
            if (movement) movement.enabled = restoreMovement;
            if (interactor) interactor.enabled = restoreInteraction;
            if (!MenuController.BlocksGameplay && restoreMovement && Application.isFocused)
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
        }

        private void OnDisable()
        {
            StopAllCoroutines();
            EndIntro();
        }
    }
}
