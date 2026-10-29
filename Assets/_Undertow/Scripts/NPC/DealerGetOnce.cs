using Undertow.Interaction;
using UnityEngine;

namespace Undertow.NPC
{
    [RequireComponent(typeof(InteractionTarget))]
    public sealed class DealerGetOnce : MonoBehaviour
    {
        [SerializeField] private Animator playerAnimator;
        private InteractionTarget target;
        private bool used;

        private void Awake() => target = GetComponent<InteractionTarget>();

        private void OnEnable()
        {
            if (target == null) target = GetComponent<InteractionTarget>();
            target.completed.AddListener(OnCompleted);
        }

        private void OnDisable()
        {
            if (target != null) target.completed.RemoveListener(OnCompleted);
        }

        private void OnCompleted(string id, string action)
        {
            if (used || action != "Used" || playerAnimator == null) return;
            used = true;
            playerAnimator.SetTrigger("Get");
            target.SetAvailable(false);
        }
    }
}
