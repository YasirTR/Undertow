using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

namespace Undertow.Progression
{
    /// <summary>Yasir sandbox example: a looked-at interaction gated by day and position.</summary>
    [RequireComponent(typeof(Collider))]
    public sealed class ConditionalEventPrototype : MonoBehaviour
    {
        [SerializeField] private Camera playerCamera;
        [SerializeField] private Transform playerRoot;
        [SerializeField] private PrototypeDayProgression progression;
        [SerializeField, Min(1)] private int requiredDay = 1;
        [SerializeField] private Transform areaCenter;
        [SerializeField, Min(0.1f)] private float areaRadius = 2.5f;
        [SerializeField, Min(0.5f)] private float interactionDistance = 6f;
        [SerializeField] private bool triggerOnce = true;
        [SerializeField] private UnityEvent onTriggered = new UnityEvent();

        private Collider interactionCollider;
        private bool triggered;

        private void Awake() => interactionCollider = GetComponent<Collider>();

        private void Update()
        {
            if (Keyboard.current?.eKey.wasPressedThisFrame != true || playerCamera == null) return;

            Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
            if (Physics.Raycast(ray, out RaycastHit hit, interactionDistance,
                    ~0, QueryTriggerInteraction.Ignore) && hit.collider == interactionCollider)
                TryTrigger();
        }

        // The shared interaction system can call this instead of using the sandbox E-key polling.
        public bool TryTrigger()
        {
            if ((triggerOnce && triggered) || progression == null || playerRoot == null) return false;
            if (progression.CurrentDay != requiredDay) return false;

            Vector3 center = areaCenter != null ? areaCenter.position : transform.position;
            if ((playerRoot.position - center).sqrMagnitude > areaRadius * areaRadius) return false;

            triggered = true;
            onTriggered?.Invoke();
            Debug.Log($"Koşullu olay tetiklendi: {name} (gün {requiredDay}).", this);
            return true;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(areaCenter != null ? areaCenter.position : transform.position, areaRadius);
        }
    }
}
