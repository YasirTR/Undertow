using UnityEngine;

namespace Undertow.Player
{
    /// <summary>Allows the inherited wake pose to start at the bed centre without trapping the controller.</summary>
    public sealed class BedStartClearance : MonoBehaviour
    {
        public CharacterController controller;
        public Collider[] bedColliders;
        private bool[] previouslyIgnored;
        private bool released;

        private void Start()
        {
            if (controller == null || bedColliders == null || bedColliders.Length == 0) { enabled = false; return; }
            previouslyIgnored = new bool[bedColliders.Length];
            for (int i = 0; i < bedColliders.Length; i++)
            {
                var bed = bedColliders[i]; if (bed == null) continue;
                previouslyIgnored[i] = Physics.GetIgnoreCollision(controller, bed);
                Physics.IgnoreCollision(controller, bed, true);
            }
        }

        private void Update()
        {
            if (released || previouslyIgnored == null || controller == null) return;
            foreach (var bed in bedColliders)
            {
                if (bed == null) continue;
                var bounds = bed.bounds; bounds.Expand((controller.radius + controller.skinWidth + .02f) * 2);
                var position = controller.transform.position; position.y = bounds.center.y;
                if (bounds.Contains(position)) return;
            }
            Restore(); released = true;
        }

        private void Restore()
        {
            if (previouslyIgnored == null || controller == null) return;
            for (int i = 0; i < bedColliders.Length; i++)
                if (bedColliders[i] != null) Physics.IgnoreCollision(controller, bedColliders[i], previouslyIgnored[i]);
            previouslyIgnored = null;
        }
        private void OnDisable() => Restore();
    }
}
