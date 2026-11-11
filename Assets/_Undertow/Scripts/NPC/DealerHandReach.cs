using Undertow.UI;
using UnityEngine;

namespace Undertow.NPC
{
    /// <summary>A separate, procedural single-hand offer over the dealer's idle pose.</summary>
    [DefaultExecutionOrder(-50), RequireComponent(typeof(Animator))]
    public sealed class DealerHandReach : MonoBehaviour
    {
        const float ExtendSeconds = .65f, HoldSeconds = .65f, ReturnSeconds = .65f;
        Transform upperArm, forearm, hand;
        Quaternion upperPose, forearmPose;
        Vector3 direction;
        float elapsed;
        bool poseApplied;
        public bool IsPlaying { get; private set; }

        public void Play(Transform recipient)
        {
            if (IsPlaying) return;
            var animator = GetComponent<Animator>();
            if (!animator.isHuman) return;
            upperArm = animator.GetBoneTransform(HumanBodyBones.RightUpperArm);
            forearm = animator.GetBoneTransform(HumanBodyBones.RightLowerArm);
            hand = animator.GetBoneTransform(HumanBodyBones.RightHand);
            if (!upperArm || !forearm || !hand) return;
            direction = Vector3.ProjectOnPlane(recipient ? recipient.position - transform.position : transform.forward, Vector3.up).normalized;
            if (direction.sqrMagnitude < .001f) direction = Vector3.ProjectOnPlane(transform.forward, Vector3.up).normalized;
            elapsed = 0;
            IsPlaying = true;
        }

        void Update() => RestorePose();
        void LateUpdate()
        {
            if (!IsPlaying) return;
            if (!MenuController.BlocksGameplay) elapsed += Time.deltaTime;
            if (elapsed >= ExtendSeconds + HoldSeconds + ReturnSeconds) { IsPlaying = false; return; }
            float weight = Mathf.SmoothStep(0, 1, Mathf.Clamp01(elapsed / ExtendSeconds)) *
                (1 - Mathf.SmoothStep(0, 1, Mathf.Clamp01((elapsed - ExtendSeconds - HoldSeconds) / ReturnSeconds)));
            Vector3 shoulder = upperArm.position;
            float upperLength = Vector3.Distance(shoulder, forearm.position);
            float lowerLength = Vector3.Distance(forearm.position, hand.position);
            if (upperLength < .001f || lowerLength < .001f) return;
            float length = upperLength + lowerLength;
            Vector3 offeredHand = shoulder + direction * (length * .92f) + Vector3.down * (length * .12f);
            Vector3 reach = Vector3.Lerp(hand.position, offeredHand, weight) - shoulder;
            if (reach.sqrMagnitude < .000001f) return;
            Vector3 axis = reach.normalized;
            float distance = Mathf.Clamp(reach.magnitude, Mathf.Abs(upperLength - lowerLength) + .0001f, length - .0001f);
            float along = (upperLength * upperLength - lowerLength * lowerLength + distance * distance) / (2 * distance);
            float outward = Mathf.Sqrt(Mathf.Max(0, upperLength * upperLength - along * along));
            Vector3 pole = Vector3.ProjectOnPlane(transform.right - Vector3.up, axis).normalized;
            if (pole.sqrMagnitude < .001f) pole = Vector3.ProjectOnPlane(transform.forward, axis).normalized;
            Vector3 elbow = shoulder + axis * along + pole * outward;
            Vector3 wrist = shoulder + axis * distance;
            upperPose = upperArm.localRotation;
            forearmPose = forearm.localRotation;
            upperArm.rotation = Quaternion.FromToRotation(forearm.position - shoulder, elbow - shoulder) * upperArm.rotation;
            forearm.rotation = Quaternion.FromToRotation(hand.position - forearm.position, wrist - forearm.position) * forearm.rotation;
            poseApplied = true;
        }
        void RestorePose()
        {
            if (!poseApplied) return;
            if (upperArm) upperArm.localRotation = upperPose;
            if (forearm) forearm.localRotation = forearmPose;
            poseApplied = false;
        }
        void OnDisable() { RestorePose(); IsPlaying = false; }
    }
}
