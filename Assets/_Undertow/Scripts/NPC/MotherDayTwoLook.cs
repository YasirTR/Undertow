using UnityEngine;
using Undertow.UI;

namespace Undertow.NPC
{
    /// <summary>Visual head tracking only. No detection, failure, or story state.</summary>
    public sealed class MotherDayTwoLook : MonoBehaviour
    {
        public Transform head, body, playerEye;
        [Range(0,90)] public float maxYaw=65;
        [Range(0,45)] public float maxPitch=20;
        public float smoothing=5;
        private Quaternion restLocal;
        private void Awake() { if(head!=null) restLocal=head.localRotation; }
        private void LateUpdate()
        {
            if(head==null || body==null || playerEye==null || MenuController.BlocksGameplay) return;
            var local=body.InverseTransformDirection(playerEye.position-head.position);
            float yaw=Mathf.Clamp(Mathf.Atan2(local.x,local.z)*Mathf.Rad2Deg,-maxYaw,maxYaw);
            float pitch=Mathf.Clamp(Mathf.Atan2(local.y,new Vector2(local.x,local.z).magnitude)*Mathf.Rad2Deg,-maxPitch,maxPitch);
            var restWorld=head.parent!=null ? head.parent.rotation*restLocal : restLocal;
            var desired=Quaternion.AngleAxis(yaw,body.up)*Quaternion.AngleAxis(-pitch,body.right)*restWorld;
            head.rotation=Quaternion.Slerp(head.rotation,desired,1-Mathf.Exp(-smoothing*Time.deltaTime));
        }
        private void OnDisable() { if(head!=null) head.localRotation=restLocal; }
    }
}
