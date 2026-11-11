using System;
using System.Collections;
using System.Collections.Generic;
using Undertow.Interaction;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Undertow.Progression
{
    /// <summary>Scene-local bridge: Ege owns E/targets; progression owns day and story gates.</summary>
    public sealed class GddInteractionConditionsPrototype : MonoBehaviour
    {
        [Serializable]
        public sealed class Rule
        {
            public InteractionTarget target;
            [Min(1)] public int requiredDay = 1;
            public Transform areaCenter;
            [Min(0.1f)] public float areaRadius = 2.5f;
            public bool requireDrugConsumed;
            public bool triggerOnce = true;
            public bool advanceDayWithFade;
            [Tooltip("Optional enabled scene path loaded at full black. Empty keeps the same-scene prototype day advance.")]
            public string nextScenePath;
            public UnityEvent onTriggered = new UnityEvent();

            [NonSerialized] public bool triggered;
        }

        [SerializeField] private PrototypeDayProgression progression;
        [SerializeField] private Transform playerRoot;
        [SerializeField] private Rule[] rules = Array.Empty<Rule>();
        [SerializeField, Min(0.05f)] private float fadeDuration = 0.7f;
        [SerializeField, Min(0f)] private float blackScreenDuration = 0.3f;

        private readonly Dictionary<InteractionTarget, bool> originalAvailability = new Dictionary<InteractionTarget, bool>();
        private Coroutine transition;
        private GameObject fadeObject;
        private CanvasGroup fadeGroup;

        private void OnEnable()
        {
            foreach (Rule rule in rules)
            {
                if (rule?.target == null || originalAvailability.ContainsKey(rule.target)) continue;
                originalAvailability.Add(rule.target, rule.target.available);
                rule.target.completed.AddListener(OnCompleted);
            }
            RefreshAvailability();
        }

        private void Update() => RefreshAvailability();

        private void RefreshAvailability()
        {
            foreach (Rule rule in rules)
            {
                if (rule?.target == null) continue;
                rule.target.SetAvailable(ConditionsMet(rule));
            }
        }

        private bool ConditionsMet(Rule rule)
        {
            if (progression == null || playerRoot == null || rule.target == null) return false;
            if (rule.triggerOnce && rule.triggered) return false;
            if (progression.CurrentDay != rule.requiredDay) return false;
            if (rule.requireDrugConsumed && !progression.DrugConsumed) return false;

            Vector3 center = rule.areaCenter != null ? rule.areaCenter.position : rule.target.transform.position;
            return (playerRoot.position - center).sqrMagnitude <= rule.areaRadius * rule.areaRadius;
        }

        private void OnCompleted(string stableId, string action)
        {
            foreach (Rule rule in rules)
            {
                if (rule?.target == null || rule.target.stableId != stableId || !ConditionsMet(rule)) continue;
                if (rule.advanceDayWithFade && action != "Used") continue;
                if (rule.advanceDayWithFade && !string.IsNullOrEmpty(rule.nextScenePath)
                    && !Application.CanStreamedLevelBeLoaded(rule.nextScenePath))
                {
                    Debug.LogError("Next day scene is not enabled in Build Settings: " + rule.nextScenePath, this);
                    continue;
                }
                if (rule.advanceDayWithFade && !progression.TryBeginDayTransition()) continue;

                rule.triggered = true;
                rule.onTriggered?.Invoke();
                Debug.Log($"Koşullu etkileşim: {stableId}/{action}, gün {progression.CurrentDay}.", this);
                if (rule.advanceDayWithFade) transition = StartCoroutine(AdvanceWithFade(rule));
                RefreshAvailability();
            }
        }

        private IEnumerator AdvanceWithFade(Rule rule)
        {
            EnsureFadeCanvas();
            yield return FadeTo(1f);
            if (blackScreenDuration > 0f) yield return new WaitForSecondsRealtime(blackScreenDuration);
            // A pause during the black hold must not load the next day behind the pause menu.
            while (Undertow.UI.MenuController.BlocksGameplay) yield return null;
            if (!string.IsNullOrEmpty(rule.nextScenePath))
            {
                yield return SceneManager.LoadSceneAsync(rule.nextScenePath, LoadSceneMode.Single);
                yield break;
            }
            progression.CompleteDayTransition();
            RefreshAvailability();
            yield return FadeTo(0f);
            transition = null;
        }

        private IEnumerator FadeTo(float targetAlpha)
        {
            float start = fadeGroup.alpha;
            float elapsed = 0f;
            while (elapsed < fadeDuration)
            {
                if (!Undertow.UI.MenuController.BlocksGameplay)
                {
                    elapsed += Time.unscaledDeltaTime;
                    fadeGroup.alpha = Mathf.Lerp(start, targetAlpha, Mathf.Clamp01(elapsed / fadeDuration));
                }
                yield return null;
            }
            fadeGroup.alpha = targetAlpha;
        }

        private void EnsureFadeCanvas()
        {
            if (fadeGroup != null) return;
            fadeObject = new GameObject("GddDayFade", typeof(RectTransform), typeof(Canvas), typeof(CanvasGroup));
            Canvas canvas = fadeObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 1000;
            fadeGroup = fadeObject.GetComponent<CanvasGroup>();
            fadeGroup.alpha = 0f;
            fadeGroup.blocksRaycasts = false;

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

            foreach (var entry in originalAvailability)
            {
                if (entry.Key == null) continue;
                entry.Key.completed.RemoveListener(OnCompleted);
                entry.Key.SetAvailable(entry.Value);
            }
            originalAvailability.Clear();
        }
    }
}
