using Undertow.Interaction;
using UnityEngine;

namespace Undertow.Presentation
{
    /// <summary>Door sound presentation only; interaction owns motion and lock state.</summary>
    public sealed class DoorAudio : MonoBehaviour
    {
        public InteractionTarget target;
        public AudioSource source;
        public AudioClip opening, closing, latch, locking;

        private void OnEnable()
        {
            if (target == null) target = GetComponent<InteractionTarget>();
            if (target == null || target.kind != InteractionKind.Door) return;
            target.MotionStarted += OnMotion;
            target.completed.AddListener(OnCompleted);
        }

        private void OnDisable()
        {
            if (target != null)
            {
                target.MotionStarted -= OnMotion;
                target.completed.RemoveListener(OnCompleted);
            }
            if (source != null) source.Stop();
        }

        private void OnMotion(bool opens)
        {
            if (source == null) return;
            source.Stop();
            var clip = opens ? opening : closing;
            if (clip != null) source.PlayOneShot(clip);
        }

        private void OnCompleted(string id, string action)
        {
            if (action == "Locked" && source != null && locking != null)
            {
                source.Stop();
                source.PlayOneShot(locking);
                return;
            }
            if (action == "Closed" && source != null && latch != null)
            {
                source.Stop();
                source.PlayOneShot(latch);
            }
        }
    }
}
