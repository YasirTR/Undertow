using Undertow.Interaction;
using UnityEngine;

namespace Undertow.NPC
{
    [RequireComponent(typeof(InteractionTarget))]
    public sealed class DealerGetOnce : MonoBehaviour
    {
        [SerializeField] private Animator playerAnimator;
        [SerializeField] private Animator dealerAnimator;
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
            if (used || target == null || id != target.stableId || action != "Used") return;
            used = true;
            if (playerAnimator != null) playerAnimator.SetTrigger("Get");
            if (dealerAnimator != null)
                dealerAnimator.GetComponent<DealerHandReach>()?.Play(playerAnimator != null ? playerAnimator.transform : null);
            target.SetAvailable(false);
        }
    }
}
