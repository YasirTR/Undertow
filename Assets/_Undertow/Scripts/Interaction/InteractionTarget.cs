using System;
using UnityEngine;
using UnityEngine.Events;

namespace Undertow.Interaction
{
    public enum InteractionKind { Door, Drawer, Pickup, Inspect, Action }
    [Serializable] public sealed class InteractionSignal : UnityEvent<string, string> { }

    /// <summary>Scene-local interaction state. Progression owns story conditions and restores collected state.</summary>
    public sealed class InteractionTarget : MonoBehaviour
    {
        public string stableId;
        public string displayName;
        public InteractionKind kind;
        [TextArea] public string description;
        public bool available = true;
        public string unavailableMessage = "Şu anda kullanılamıyor.";
        public bool canLock;
        public bool locked;
        public Transform movingPart;
        public Vector3 openOffset;
        public Vector3 openEuler;
        [Min(.1f)] public float duration = .65f;
        public GameObject visual;
        public Transform dustAnchor;
        public InteractionTarget requiredContainer;
        public InteractionSignal completed = new InteractionSignal();
        public bool Collected { get; private set; }
        public bool IsOpen => progress >= .99f;
        public bool IsMoving => !Mathf.Approximately(progress, goal);
        public bool CanToggleLock => available && !Collected && !IsMoving && canLock
            && kind == InteractionKind.Door && progress == 0f
            && (requiredContainer == null || requiredContainer.IsOpen);
        private Vector3 closedPosition;
        private Quaternion closedRotation;
        private float progress, goal;
        private bool initialized;
        private string pendingAction;

        public void Initialize()
        {
            if (initialized) return;
            initialized = true;
            if (movingPart == null) movingPart = transform;
            closedPosition = movingPart.localPosition;
            closedRotation = movingPart.localRotation;
        }
        private void Awake() => Initialize();
        public void SetAvailable(bool value) => available = value;
        public void SetLocked(bool value) { if (progress == 0f && !IsMoving) locked = value; }
        public void RestoreCollected(bool value)
        {
            Collected = value;
            if (visual != null) visual.SetActive(!value);
            foreach (var c in GetComponentsInChildren<Collider>(true)) c.enabled = !value;
        }
        public string Prompt
        {
            get
            {
                if (Collected) return "";
                if (!available) return unavailableMessage;
                if (requiredContainer != null && !requiredContainer.IsOpen) return "Önce çekmeceyi/dolabı aç.";
                if (IsMoving) return displayName + "…";
                if (kind == InteractionKind.Door || kind == InteractionKind.Drawer)
                    return displayName + (locked ? " — Kilitli" : progress > .5f ? " — [E] Kapat" : " — [E] Aç")
                        + (canLock && progress == 0f ? (locked ? "  [F] Kilidi aç" : "  [F] Kilitle") : "");
                return displayName + (kind == InteractionKind.Pickup ? " — [E] Al" : " — [E] İncele");
            }
        }
        public bool TryInteract(bool secondary, out string message)
        {
            Initialize();
            message = "";
            if (Collected || IsMoving) return false;
            if (!available) { message = unavailableMessage; return false; }
            if (requiredContainer != null && !requiredContainer.IsOpen) { message = "Önce çekmeceyi/dolabı aç."; return false; }
            if (secondary)
            {
                if (!canLock || kind != InteractionKind.Door || progress != 0f) return false;
                locked = !locked;
                message = locked ? "Kapı kilitlendi." : "Kapının kilidi açıldı.";
                completed.Invoke(stableId, locked ? "Locked" : "Unlocked");
                return true;
            }
            if (kind == InteractionKind.Door || kind == InteractionKind.Drawer)
            {
                if (locked) { message = "Kapı kilitli."; return false; }
                goal = progress > .5f ? 0f : 1f;
                pendingAction = goal == 1f ? "Opened" : "Closed";
                return true;
            }
            if (kind == InteractionKind.Pickup)
            {
                RestoreCollected(true);
                message = displayName + " alındı.";
                completed.Invoke(stableId, "Collected");
            }
            else
            {
                message = description;
                completed.Invoke(stableId, kind == InteractionKind.Action ? "Used" : "Inspected");
            }
            return true;
        }
        private void Update() => Tick(Time.deltaTime);
        public void Tick(float deltaTime)
        {
            if (!IsMoving || deltaTime <= 0f) return;
            float remaining = Mathf.Min(deltaTime, 2f);
            while (remaining > 0f && IsMoving)
            {
                float step = Mathf.Min(remaining, .02f);
                Advance(step);
                remaining -= step;
            }
        }
        private void Advance(float deltaTime)
        {
            float previous = progress;
            progress = Mathf.MoveTowards(progress, goal, deltaTime / Mathf.Max(.1f, duration));
            ApplyPose();
            Physics.SyncTransforms();
            foreach (var c in movingPart.GetComponentsInChildren<BoxCollider>())
            {
                Vector3 scale = c.transform.lossyScale;
                Vector3 half = Vector3.Scale(c.size * .5f, new Vector3(Mathf.Abs(scale.x), Mathf.Abs(scale.y), Mathf.Abs(scale.z)));
                foreach (var other in Physics.OverlapBox(c.transform.TransformPoint(c.center), half, c.transform.rotation, ~0, QueryTriggerInteraction.Ignore))
                {
                    if (other.GetComponentInParent<CharacterController>() == null) continue;
                    progress = previous;
                    goal = previous;
                    pendingAction = null;
                    ApplyPose();
                    Physics.SyncTransforms();
                    return;
                }
            }
            if (!IsMoving && pendingAction != null)
            {
                string action = pendingAction;
                pendingAction = null;
                completed.Invoke(stableId, action);
            }
        }
        private void ApplyPose()
        {
            float t = Mathf.SmoothStep(0, 1, progress);
            movingPart.localPosition = closedPosition + openOffset * t;
            movingPart.localRotation = closedRotation * Quaternion.Euler(openEuler * t);
        }
    }
}
