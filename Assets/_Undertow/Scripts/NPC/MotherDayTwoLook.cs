using UnityEngine;
using Undertow.UI;
using Undertow.Player;
using Undertow.Presentation;

namespace Undertow.NPC
{
    /// <summary>Visual head tracking only. No detection, failure, or story state.</summary>
    public sealed class MotherDayTwoLook : MonoBehaviour
    {
        public Transform head, body, playerEye;
        [Range(0,90)] public float maxYaw=65;
        [Range(0,45)] public float maxPitch=20;
        public float smoothing=5;
        public bool trackPlayer=true;
        public bool eyeContactInterference;
        private Quaternion restLocal;
        private RetroCameraLook retro;
        private Transform playerRoot;
        private float contactTime;
        private bool contactLatched;
        private void Awake()
        {
            if(head!=null) restLocal=head.localRotation;
            if (!eyeContactInterference || !playerEye) return;
            retro = playerEye.GetComponent<RetroCameraLook>();
            var movement = playerEye.GetComponentInParent<BlockoutFirstPerson>();
            if (movement) playerRoot = movement.transform;
        }
        private void LateUpdate()
        {
            if(head==null || body==null || playerEye==null || MenuController.BlocksGameplay) return;
            var local=body.InverseTransformDirection(playerEye.position-head.position);
            float yaw=Mathf.Clamp(Mathf.Atan2(local.x,local.z)*Mathf.Rad2Deg,-maxYaw,maxYaw);
            float pitch=Mathf.Clamp(Mathf.Atan2(local.y,new Vector2(local.x,local.z).magnitude)*Mathf.Rad2Deg,-maxPitch,maxPitch);
            var restWorld=head.parent!=null ? head.parent.rotation*restLocal : restLocal;
            var desired=Quaternion.AngleAxis(yaw,body.up)*Quaternion.AngleAxis(-pitch,body.right)*restWorld;
            if (trackPlayer)
                head.rotation=Quaternion.Slerp(head.rotation,desired,1-Mathf.Exp(-smoothing*Time.deltaTime));
            CheckEyeContact(restWorld);
        }
        private void CheckEyeContact(Quaternion restWorld)
        {
            if (!retro) return;
            Vector3 fromEye = head.position + body.up * .075f - playerEye.position;
            float distance = fromEye.magnitude;
            Vector3 toMother = fromEye.normalized;
            Vector3 motherGaze = head.rotation * (Quaternion.Inverse(restWorld) * body.forward);
            bool mutualGaze = distance > .25f && distance < 4f &&
                Vector3.Dot(playerEye.forward, toMother) > .982f &&
                Vector3.Dot(motherGaze, -toMother) > .82f;
            if (!mutualGaze || (!contactLatched && IsObstructed(toMother, distance)))
            {
                contactTime = 0;
                contactLatched = false;
                return;
            }

            if (contactLatched) return;
            contactTime += Time.deltaTime;
            if (contactTime < .18f) return;
            contactLatched = true;
            retro.TriggerEyeContactInterference();
        }

        private bool IsObstructed(Vector3 direction, float distance)
        {
            foreach (var hit in Physics.RaycastAll(playerEye.position, direction, distance, ~0, QueryTriggerInteraction.Ignore))
            {
                var target = hit.collider.transform;
                if (!target.IsChildOf(body) && (!playerRoot || !target.IsChildOf(playerRoot))) return true;
            }
            return false;
        }

        private void OnDisable()
        {
            if (trackPlayer && head) head.localRotation=restLocal;
            contactLatched = false;
            contactTime = 0;
        }
    }
}
