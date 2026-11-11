using UnityEngine;

namespace Undertow.Player
{
    /// <summary>Day 1 prototype gesture layered over the player's current animation.</summary>
    public sealed class PowderUseGesture : MonoBehaviour
    {
        [SerializeField] private Animator animator;
        [SerializeField] private Transform view;

        private const float LiftTime = .32f;
        private const float HoldTime = .32f;
        private const float LowerTime = .44f;
        private Transform upperArm, forearm, hand;
        private Quaternion upperPose, forearmPose;
        private float elapsed;
        private bool playing, poseApplied;
        private GameObject preview;
        private Transform sleeve, palm;
        private Material sleeveMaterial, handMaterial;

        public void Play()
        {
            if (playing || !view || !animator || !animator.isHuman) return;
            upperArm = animator.GetBoneTransform(HumanBodyBones.RightUpperArm);
            forearm = animator.GetBoneTransform(HumanBodyBones.RightLowerArm);
            hand = animator.GetBoneTransform(HumanBodyBones.RightHand);
            if (!upperArm || !forearm || !hand) return;
            elapsed = 0;
            playing = true;
        }

        private void Update() => RestorePose();

        private void LateUpdate()
        {
            if (!playing) return;
            elapsed += Time.deltaTime;
            if (elapsed >= LiftTime + HoldTime + LowerTime)
            {
                playing = false;
                if (preview) preview.SetActive(false);
                return;
            }

            float lift = Mathf.Clamp01(elapsed / LiftTime);
            float lower = Mathf.Clamp01((elapsed - LiftTime - HoldTime) / LowerTime);
            float weight = Mathf.SmoothStep(0, 1, lift) * (1 - Mathf.SmoothStep(0, 1, lower));
            Vector3 nearMouth = view.TransformPoint(new Vector3(.13f, -.16f, .32f));
            Vector3 target = Vector3.Lerp(hand.position, nearMouth, weight);
            PoseArm(target);
            UpdateViewModel(weight);
        }

        private void UpdateViewModel(float weight)
        {
            if (!preview)
            {
                var shader = Shader.Find("Universal Render Pipeline/Unlit");
                if (!shader) return;
                preview = new GameObject("Powder gesture view model");
                preview.transform.SetParent(view, false);
                sleeveMaterial = new Material(shader) { color = new Color(.15f, .14f, .17f) };
                handMaterial = new Material(shader) { color = new Color(.47f, .32f, .27f) };
                sleeve = CreatePreviewPart("Sleeve", PrimitiveType.Capsule, sleeveMaterial);
                palm = CreatePreviewPart("Hand", PrimitiveType.Sphere, handMaterial);
            }

            preview.SetActive(true);
            Vector3 elbow = new Vector3(.31f, -.40f, .38f);
            Vector3 wrist = Vector3.Lerp(new Vector3(.32f, -.43f, .38f), new Vector3(.13f, -.16f, .32f), weight);
            Vector3 forearmAxis = wrist - elbow;
            sleeve.localPosition = (wrist + elbow) * .5f;
            sleeve.localRotation = Quaternion.FromToRotation(Vector3.up, forearmAxis);
            sleeve.localScale = new Vector3(.083f, forearmAxis.magnitude * .53f, .078f);
            palm.localPosition = wrist;
            palm.localRotation = sleeve.localRotation;
            palm.localScale = new Vector3(.069f, .086f, .051f);
        }

        private Transform CreatePreviewPart(string partName, PrimitiveType shape, Material material)
        {
            var part = GameObject.CreatePrimitive(shape);
            part.name = partName;
            part.transform.SetParent(preview.transform, false);
            var collider = part.GetComponent<Collider>();
            collider.enabled = false;
            Destroy(collider);
            var renderer = part.GetComponent<Renderer>();
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            return part.transform;
        }

        private void PoseArm(Vector3 target)
        {
            Vector3 shoulder = upperArm.position;
            float upperLength = Vector3.Distance(shoulder, forearm.position);
            float forearmLength = Vector3.Distance(forearm.position, hand.position);
            Vector3 reach = target - shoulder;
            if (reach.sqrMagnitude < .000001f || upperLength < .001f || forearmLength < .001f) return;

            // Solve the elbow triangle with the bend directed down and away from the chest.
            Vector3 axis = reach.normalized;
            float distance = Mathf.Clamp(reach.magnitude, Mathf.Abs(upperLength - forearmLength) + .0001f, upperLength + forearmLength - .0001f);
            float along = (upperLength * upperLength - forearmLength * forearmLength + distance * distance) / (2 * distance);
            float outwards = Mathf.Sqrt(Mathf.Max(0, upperLength * upperLength - along * along));
            Vector3 pole = Vector3.ProjectOnPlane(transform.right - transform.up, axis).normalized;
            if (pole.sqrMagnitude < .000001f) pole = Vector3.ProjectOnPlane(transform.forward, axis).normalized;
            Vector3 elbow = shoulder + axis * along + pole * outwards;
            Vector3 wrist = shoulder + axis * distance;

            upperPose = upperArm.localRotation;
            forearmPose = forearm.localRotation;
            upperArm.rotation = Quaternion.FromToRotation(forearm.position - shoulder, elbow - shoulder) * upperArm.rotation;
            forearm.rotation = Quaternion.FromToRotation(hand.position - forearm.position, wrist - forearm.position) * forearm.rotation;
            poseApplied = true;
        }

        private void RestorePose()
        {
            if (!poseApplied) return;
            if (upperArm) upperArm.localRotation = upperPose;
            if (forearm) forearm.localRotation = forearmPose;
            poseApplied = false;
        }

        private void OnDisable()
        {
            RestorePose();
            playing = false;
            if (preview) preview.SetActive(false);
        }

        private void OnDestroy()
        {
            if (preview) Destroy(preview);
            if (sleeveMaterial) Destroy(sleeveMaterial);
            if (handMaterial) Destroy(handMaterial);
        }
    }
}
