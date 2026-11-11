using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

namespace Undertow.Interaction
{
    public sealed class PlayerInteractor : MonoBehaviour
    {
        public Camera view;
        [Min(.1f)] public float reach = 2.2f;
        [Range(0f,.4f)] public float aimAssistRadius = .18f;
        public LayerMask layers = ~0;
        public bool onlyInteractionKey;
        public InteractionTarget lockKeyTarget;
        private InteractionTarget target;
        private Collider targetCollider;
        private string message;
        private float messageUntil;
        private readonly Dictionary<Renderer, MaterialPropertyBlock> originalColors = new Dictionary<Renderer, MaterialPropertyBlock>();
        private void Focus(InteractionTarget next)
        {
            if (target == next) return;
            foreach (var entry in originalColors) if (entry.Key != null) entry.Key.SetPropertyBlock(entry.Value);
            originalColors.Clear();
            target = next;
            if (target == null || !target.available) return;
            foreach (var renderer in target.GetComponentsInChildren<Renderer>())
            {
                if (renderer.sharedMaterial == null || !renderer.sharedMaterial.HasProperty("_BaseColor")) continue;
                var original = new MaterialPropertyBlock();
                renderer.GetPropertyBlock(original);
                originalColors.Add(renderer, original);
                var highlight = new MaterialPropertyBlock();
                renderer.GetPropertyBlock(highlight);
                highlight.SetColor("_BaseColor", Color.Lerp(renderer.sharedMaterial.GetColor("_BaseColor"), new Color(1f,.85f,.45f), .45f));
                renderer.SetPropertyBlock(highlight);
            }
        }
        private void OnDisable() => Focus(null);
        public InteractionTarget FindTarget()
        {
            targetCollider = null;
            if (view == null) return null;
            Vector3 origin = view.transform.position, forward = view.transform.forward;
            if (Physics.Raycast(origin, forward, out var hit, reach, layers, QueryTriggerInteraction.Ignore))
            {
                var direct = hit.collider.GetComponentInParent<InteractionTarget>();
                if (direct != null && !direct.Collected)
                {
                    targetCollider = hit.collider;
                    return direct;
                }
            }
            // A small aim cone assists thin props. Every candidate still needs an unobstructed ray.
            InteractionTarget best = null;
            float bestScore = float.PositiveInfinity;
            foreach (var candidate in Physics.SphereCastAll(origin, aimAssistRadius, forward, reach, layers, QueryTriggerInteraction.Ignore))
            {
                var found = candidate.collider.GetComponentInParent<InteractionTarget>();
                if (found == null || found.Collected) continue;
                float depth = Vector3.Dot(candidate.collider.bounds.center - origin, forward);
                Vector3 point = candidate.collider.ClosestPoint(origin + forward * Mathf.Clamp(depth,0,reach));
                Vector3 direction = point - origin;
                float distance = direction.magnitude;
                if (distance < .001f || distance > reach || Vector3.Angle(forward,direction) > 12f) continue;
                if (!Physics.Raycast(origin,direction.normalized,out var visible,distance + .01f,layers,QueryTriggerInteraction.Ignore)
                    || visible.collider.GetComponentInParent<InteractionTarget>() != found) continue;
                float score = Vector3.Angle(forward,direction) + distance * .1f;
                if (score >= bestScore) continue;
                bestScore = score;
                best = found;
                targetCollider = visible.collider;
            }
            return best;
        }
        public void ShowMessage(string value)
        {
            message = value;
            messageUntil = Time.unscaledTime + Mathf.Clamp(value.Length * .055f, 3f, 10f);
        }
        private void LateUpdate()
        {
            if (Undertow.UI.MenuController.BlocksGameplay || !Application.isFocused || Cursor.lockState != CursorLockMode.Locked || Time.timeScale == 0f) { Focus(null); return; }
            Focus(FindTarget());
            var keyboard = Keyboard.current;
            if (keyboard == null || target == null) return;
            if (!keyboard.eKey.wasPressedThisFrame && !keyboard.fKey.wasPressedThisFrame) return;
            target.TryInteract(keyboard.fKey.wasPressedThisFrame, out var feedback);
            if (!string.IsNullOrEmpty(feedback)) ShowMessage(feedback);
        }
        private void OnGUI()
        {
            // Temporary functional HUD; no persistent debug/status panel. Replace presentation independently.
            if (Undertow.UI.MenuController.BlocksGameplay || Cursor.lockState != CursorLockMode.Locked || Time.timeScale == 0f) return;
            var old = GUI.matrix;
            float scale = Mathf.Max(.5f, Screen.height / 1080f);
            GUI.matrix = Matrix4x4.Scale(Vector3.one * scale);
            float width = Screen.width / scale, height = Screen.height / scale;
            var style = new GUIStyle(GUI.skin.box) { font = Undertow.UI.GameTypography.Font, fontSize = 22, wordWrap = true, alignment = TextAnchor.MiddleCenter };
            if (!onlyInteractionKey) GUI.Label(new Rect(width / 2 - 4, height / 2 - 8, 16, 16), "·", Undertow.UI.GameTypography.Style(GUI.skin.label));
            DrawObjectKeys(scale);
            if (!onlyInteractionKey && Time.unscaledTime < messageUntil && !string.IsNullOrEmpty(message))
                GUI.Box(new Rect(width / 2 - 380, height - 240, 760, 110), message, style);
            GUI.matrix = old;
        }
        private void DrawObjectKeys(float scale)
        {
            if (target == null || target.Collected || targetCollider == null || view == null) return;
            // Collider center follows the visible door/drawer, rather than its hinge/root pivot.
            Vector3 screen = view.WorldToScreenPoint(targetCollider.bounds.center);
            if (screen.z <= 0f || screen.x < 0f || screen.x > Screen.width || screen.y < 0f || screen.y > Screen.height) return;
            const float size = 42f, gap = 8f;
            bool showLock = target.CanToggleLock;
            bool compactLock = onlyInteractionKey && (showLock || (target == lockKeyTarget
                && target.kind == InteractionKind.Door && !target.IsOpen && !target.IsMoving));
            const float totalWidth = 230f;
            float totalHeight = showLock && !compactLock ? size * 2 + gap : size;
            float x = Mathf.Clamp(screen.x / scale + 24f, 8f, Screen.width / scale - totalWidth - 8f);
            float y = Mathf.Clamp((Screen.height - screen.y) / scale - size / 2f, 8f, Screen.height / scale - totalHeight - 8f);
            bool ready = target.available && !target.IsMoving && !target.locked
                && (target.requiredContainer == null || target.requiredContainer.IsOpen);
            if (onlyInteractionKey && (!ready || !view.enabled)) return;
            DrawKey(new Rect(x,y,size,size), compactLock ? "F" : "E", ready && (!compactLock || showLock));
            if (!onlyInteractionKey) DrawActionLabel(new Rect(x+size+gap,y,totalWidth-size-gap,size), "Etkileşim", ready);
            if (showLock && !compactLock)
            {
                DrawKey(new Rect(x,y+size+gap,size,size), "F", true);
                if (!onlyInteractionKey) DrawActionLabel(new Rect(x+size+gap,y+size+gap,totalWidth-size-gap,size), target.locked ? "Kilidi aç" : "Kilitle", true);
            }
        }
        private static void DrawActionLabel(Rect rect, string text, bool ready)
        {
            var label = new GUIStyle(GUI.skin.label) { font = Undertow.UI.GameTypography.Font, fontSize = 22, alignment = TextAnchor.MiddleLeft };
            label.normal.textColor = Color.black;
            GUI.Label(new Rect(rect.x+1,rect.y+1,rect.width,rect.height),text,label);
            label.normal.textColor = ready ? Color.white : Color.gray;
            GUI.Label(rect,text,label);
        }
        private static void DrawKey(Rect rect, string key, bool ready)
        {
            var oldColor = GUI.color;
            GUI.color = ready ? new Color(1f,1f,1f,.95f) : new Color(.55f,.55f,.55f,.8f);
            GUI.DrawTexture(rect, Texture2D.whiteTexture);
            GUI.color = new Color(.045f,.045f,.045f,.95f);
            GUI.DrawTexture(new Rect(rect.x+2,rect.y+2,rect.width-4,rect.height-4), Texture2D.whiteTexture);
            GUI.color = ready ? Color.white : Color.gray;
            var label = new GUIStyle(GUI.skin.label) { font = Undertow.UI.GameTypography.Font, fontSize = 24, fontStyle = FontStyle.Normal, alignment = TextAnchor.MiddleCenter };
            label.normal.textColor = Color.white;
            GUI.Label(rect,key,label);
            GUI.color = oldColor;
        }
    }
}
