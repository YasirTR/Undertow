using UnityEngine;

namespace Undertow.Interaction
{
    [RequireComponent(typeof(BoxCollider))]
    public sealed class InformationArea : MonoBehaviour
    {
        public string stableId;
        [TextArea] public string message;
        public bool oncePerVisit = true;
        public InteractionSignal entered = new InteractionSignal();
        private bool shown;
        private void OnTriggerEnter(Collider other)
        {
            var player = other.GetComponentInParent<PlayerInteractor>();
            if (player == null || (oncePerVisit && shown)) return;
            shown = true;
            player.ShowMessage(message);
            entered.Invoke(stableId, "Entered");
        }
        public void ResetVisit() => shown = false;
    }
}
