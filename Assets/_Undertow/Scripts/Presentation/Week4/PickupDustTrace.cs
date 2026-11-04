using UnityEngine;
using Undertow.Interaction;
namespace Undertow.Presentation
{
    /// <summary>Mesh decal lives outside pickup visuals/colliders; restored items hide their trace.</summary>
    public sealed class PickupDustTrace : MonoBehaviour
    {
        public InteractionTarget item;
        public GameObject trace;
        public bool forceMissing;
        void LateUpdate() => Refresh();
        public void Refresh() { if (trace != null) trace.SetActive(forceMissing || (item != null && item.Collected)); }
        void OnDisable() { if (trace != null) trace.SetActive(false); }
    }
}
