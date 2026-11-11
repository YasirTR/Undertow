using UnityEngine;

namespace Undertow.Player
{
    /// <summary>Powder use gesture layered over the player's current animation.</summary>
    [DefaultExecutionOrder(-50)]
    public sealed class PowderUseGesture : MonoBehaviour
    {
        [SerializeField] private Animator animator;
        [SerializeField] private Transform view;

        [SerializeField] private Mesh firstPersonHand;
        [SerializeField] private Material handSurface;
        [SerializeField] private Shader smokeShader;
        [SerializeField] private AudioClip breathClip;
        [SerializeField] private bool separateMirrorHands;

        internal const int FirstPersonHandLayer = 30;
        private const int ReflectionOnlyLayer = 31;
        private SkinnedMeshRenderer[] worldRenderers;
        private int[] worldLayers;

        private const float LiftTime = .62f;
        private const float MinimumHoldTime = .91f;
        private const float LowerTime = .78f;
        private const float PuffInterval = .047f;
        private const int PuffCount = 12;
        private static readonly Vector3 NearMouth = new Vector3(.11f, -.12f, .34f);
        private Transform upperArm, forearm, hand;
        private Quaternion upperPose, forearmPose;
        private float elapsed, holdTime;
        private float LowerStart => LiftTime + holdTime;
        private bool playing, poseApplied;
        private GameObject preview;
        private Transform sleeve, palm, reflectedCigarette;
        private Material sleeveMaterial, smokeMaterial, cigarettePaper, cigaretteFilter, cigaretteEmber;
        private ParticleSystem smoke;
        private int smokeLayer;
        private AudioSource breath, cough;
        private bool inhaled;
        private int emittedPuffs;
        private BlockoutFirstPerson movement;
        private bool restoreMovement;
        private CursorLockMode previousCursorLock;
        private bool previousCursorVisible;

        public bool IsPlaying => playing;
        public bool IsCoughPlaying => cough && cough.isPlaying;

        public void Play() => Begin(0);
        public void PlayForeground() => Begin(FirstPersonHandLayer);

        private void Begin(int layer)
        {
            if (!isActiveAndEnabled || playing || !view || !animator || !animator.isHuman) return;
            upperArm = animator.GetBoneTransform(HumanBodyBones.RightUpperArm);
            forearm = animator.GetBoneTransform(HumanBodyBones.RightLowerArm);
            hand = animator.GetBoneTransform(HumanBodyBones.RightHand);
            if (!upperArm || !forearm || !hand) return;
            movement = GetComponent<BlockoutFirstPerson>();
            restoreMovement = movement != null && movement.enabled;
            previousCursorLock = Cursor.lockState;
            previousCursorVisible = Cursor.visible;
            if (movement != null) movement.enabled = false;
            smokeLayer = layer;
            if (smoke) smoke.gameObject.layer = layer;
            elapsed = 0;
            holdTime = breathClip ? Mathf.Clamp(breathClip.length * .42f, MinimumHoldTime, 1.55f) : MinimumHoldTime;
            inhaled = false;
            emittedPuffs = 0;
            if (separateMirrorHands && firstPersonHand && handSurface) MoveBodyToReflectionLayer();
            playing = true;
        }

        private void Update()
        {
            RestorePose();
            if (playing && movement != null) movement.enabled = false;
        }

        private void LateUpdate()
        {
            if (!playing) return;
            if (movement != null) movement.enabled = false;
            elapsed += Time.deltaTime;
            UpdateBreath();
            if (elapsed >= LowerStart + LowerTime)
            {
                playing = false;
                if (!cough) cough = SmokingCough.CreateSource(transform, .70f, false);
                if (cough) cough.Play();
                RestoreBodyLayers();
                RestoreMovement();
                HideGestureModels();
                return;
            }

            float lift = Mathf.Clamp01(elapsed / LiftTime);
            float lower = Mathf.Clamp01((elapsed - LowerStart) / LowerTime);
            float weight = Mathf.SmoothStep(0, 1, lift) * (1 - Mathf.SmoothStep(0, 1, lower));
            float breathMotion = Mathf.Sin(elapsed * 5.5f) * .006f * weight;
            float arc = Mathf.Sin(weight * Mathf.PI);
            Vector3 mouthPose = NearMouth + new Vector3(.037f * arc, .031f * arc + breathMotion, -.019f * weight);
            Vector3 nearMouth = view.TransformPoint(mouthPose);
            Vector3 target = Vector3.Lerp(hand.position, nearMouth, weight);
            PoseArm(target);
            UpdateViewModel(weight, mouthPose);
            UpdateReflectedCigarette();
        }

        private void UpdateViewModel(float weight, Vector3 mouthPose)
        {
            if (!firstPersonHand || !handSurface) return;
            if (!preview)
            {
                preview = new GameObject("Powder gesture view model");
                preview.transform.SetParent(view, false);
                sleeveMaterial = new Material(handSurface.shader) { color = new Color(.10f, .09f, .12f) };
                sleeve = CreatePreviewPart("Sleeve", PrimitiveType.Capsule, sleeveMaterial);
                var handObject = new GameObject("Character hand", typeof(MeshFilter), typeof(MeshRenderer));
                palm = handObject.transform;
                palm.SetParent(preview.transform, false);
                handObject.GetComponent<MeshFilter>().sharedMesh = firstPersonHand;
                var renderer = handObject.GetComponent<MeshRenderer>();
                renderer.sharedMaterial = handSurface;
                if (separateMirrorHands)
                {
                    sleeve.gameObject.layer = FirstPersonHandLayer;
                    palm.gameObject.layer = FirstPersonHandLayer;
                }
                renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                CreateCigarette(palm, new Vector3(.019f, .103f, -.025f),
                    Quaternion.Euler(0, 0, -57), separateMirrorHands ? FirstPersonHandLayer : 0);
            }

            preview.SetActive(true);
            Vector3 elbow = Vector3.Lerp(new Vector3(.36f, -.46f, .44f), new Vector3(.31f, -.40f, .41f), weight);
            Vector3 wrist = Vector3.Lerp(new Vector3(.34f, -.48f, .44f), mouthPose, weight);
            Vector3 forearmAxis = wrist - elbow;
            sleeve.localPosition = (wrist + elbow) * .5f + forearmAxis.normalized * .016f;
            sleeve.localRotation = Quaternion.FromToRotation(Vector3.up, forearmAxis);
            sleeve.localScale = new Vector3(.078f, forearmAxis.magnitude * .54f + .011f, .071f);
            palm.localPosition = wrist;
            palm.localRotation = sleeve.localRotation * Quaternion.Euler(Mathf.Lerp(7, 36, weight), Mathf.Lerp(-8, -38, weight), -16 * weight + 8 * Mathf.Sin(weight * Mathf.PI));
        }

        private void UpdateReflectedCigarette()
        {
            if (!separateMirrorHands || !preview) return;
            if (!reflectedCigarette)
                reflectedCigarette = CreateCigarette(transform, Vector3.zero, Quaternion.identity, ReflectionOnlyLayer);
            reflectedCigarette.gameObject.SetActive(true);
            Vector3 direction = view.forward + view.up * .38f;
            reflectedCigarette.SetPositionAndRotation(hand.position + direction * .025f,
                Quaternion.FromToRotation(Vector3.up, direction));
        }

        private Transform CreateCigarette(Transform parent, Vector3 position, Quaternion rotation, int layer)
        {
            if (!cigarettePaper)
            {
                var shader = handSurface.shader;
                cigarettePaper = new Material(shader) { color = new Color(.76f, .72f, .63f) };
                cigaretteFilter = new Material(shader) { color = new Color(.43f, .26f, .13f) };
                cigaretteEmber = new Material(shader) { color = new Color(.27f, .078f, .027f) };
                cigaretteEmber.EnableKeyword("_EMISSION");
                cigaretteEmber.SetColor("_EmissionColor", new Color(.64f, .15f, .035f));
            }

            var cigarette = new GameObject("Cigarette").transform;
            cigarette.SetParent(parent, false);
            cigarette.SetLocalPositionAndRotation(position, rotation);
            AddCigaretteSection(cigarette, "Paper", cigarettePaper, .022f, .026f, layer);
            AddCigaretteSection(cigarette, "Filter", cigaretteFilter, -.013f, .009f, layer);
            AddCigaretteSection(cigarette, "Ember", cigaretteEmber, .049f, .003f, layer);
            return cigarette;
        }

        private void AddCigaretteSection(Transform cigarette, string name, Material material,
            float center, float halfLength, int layer)
        {
            var part = CreatePreviewPart(name, PrimitiveType.Cylinder, material, cigarette);
            part.gameObject.layer = layer;
            part.localPosition = Vector3.up * center;
            part.localScale = new Vector3(.009f, halfLength, .009f);
        }

        private void HideGestureModels()
        {
            if (preview) preview.SetActive(false);
            if (reflectedCigarette) reflectedCigarette.gameObject.SetActive(false);
        }

        private void UpdateBreath()
        {
            if (!inhaled && elapsed >= LiftTime - .05f)
            {
                inhaled = true;
                if (breathClip)
                {
                    if (!breath)
                    {
                        breath = CreateBreathSource();
                    }
                    breath.PlayOneShot(breathClip, .65f * Undertow.UI.MenuSettings.Effects);
                }
            }

            if (!smokeShader) return;
            while (emittedPuffs < PuffCount && elapsed >= LowerStart + .06f + emittedPuffs * PuffInterval)
            {
                if (!smoke) CreateSmoke();
                EmitSmokePuff();
            }
        }

        private void EmitSmokePuff()
        {
            float progress = emittedPuffs / (float)(PuffCount - 1);
            float spread = Mathf.Sin(emittedPuffs * 2.4f) * .036f;
            smoke.Emit(new ParticleSystem.EmitParams
            {
                position = view.TransformPoint(new Vector3(.04f + spread, -.115f, .43f)),
                velocity = view.forward * Mathf.Lerp(.15f, .08f, progress) + Vector3.up * Mathf.Lerp(.18f, .25f, progress) + view.right * spread * 1.4f,
                startLifetime = Mathf.Lerp(1.18f, 1.48f, progress),
                startSize = Mathf.Lerp(.10f, .155f, progress),
                rotation = emittedPuffs * 37f,
            }, 1);
            emittedPuffs++;
        }

        private AudioSource CreateBreathSource()
        {
            var audioObject = new GameObject("Powder breath audio");
            audioObject.transform.SetParent(transform, false);
            var source = audioObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0;
            return source;
        }

        private void CreateSmoke()
        {
            var smokeObject = new GameObject("Powder exhale smoke");
            smokeObject.transform.SetParent(transform, false);
            smokeObject.layer = smokeLayer;
            smoke = smokeObject.AddComponent<ParticleSystem>();
            smoke.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = smoke.main;
            main.playOnAwake = false;
            main.loop = false;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.startColor = new Color(.66f, .64f, .60f, .35f);
            main.maxParticles = PuffCount;
            var emission = smoke.emission;
            emission.enabled = false;
            var shape = smoke.shape;
            shape.enabled = false;
            var size = smoke.sizeOverLifetime;
            size.enabled = true;
            size.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0, .6f, 1, 1.9f));
            var tint = smoke.colorOverLifetime;
            tint.enabled = true;
            var fade = new Gradient();
            fade.SetKeys(new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(Color.white, 1) },
                new[] { new GradientAlphaKey(0, 0), new GradientAlphaKey(1, .18f), new GradientAlphaKey(.55f, .55f), new GradientAlphaKey(0, 1) });
            tint.color = new ParticleSystem.MinMaxGradient(fade);
            smokeMaterial = new Material(smokeShader);
            var renderer = smoke.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial = smokeMaterial;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            smoke.Play();
        }

        private Transform CreatePreviewPart(string partName, PrimitiveType shape, Material material, Transform parent = null)
        {
            var part = GameObject.CreatePrimitive(shape);
            part.name = partName;
            part.transform.SetParent(parent ? parent : preview.transform, false);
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

        private void MoveBodyToReflectionLayer()
        {
            worldRenderers = animator.GetComponentsInChildren<SkinnedMeshRenderer>();
            worldLayers = new int[worldRenderers.Length];
            for (int i = 0; i < worldRenderers.Length; i++)
            {
                worldLayers[i] = worldRenderers[i].gameObject.layer;
                worldRenderers[i].gameObject.layer = ReflectionOnlyLayer;
            }
        }

        private void RestoreBodyLayers()
        {
            if (worldRenderers == null) return;
            for (int i = 0; i < worldRenderers.Length; i++)
                if (worldRenderers[i]) worldRenderers[i].gameObject.layer = worldLayers[i];
            worldRenderers = null;
            worldLayers = null;
        }

        private void RestoreMovement()
        {
            if (restoreMovement && movement != null)
            {
                movement.enabled = true;
                if (Application.isFocused)
                {
                    Cursor.lockState = previousCursorLock;
                    Cursor.visible = previousCursorVisible;
                }
            }
            restoreMovement = false;
        }

        private void OnDisable()
        {
            RestorePose();
            playing = false;
            RestoreBodyLayers();
            RestoreMovement();
            HideGestureModels();
            if (breath) breath.Stop();
            if (cough) cough.Stop();
            if (smoke) smoke.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }

        private void OnDestroy()
        {
            if (preview) Destroy(preview);
            if (sleeveMaterial) Destroy(sleeveMaterial);
            if (reflectedCigarette) Destroy(reflectedCigarette.gameObject);
            if (cigarettePaper) Destroy(cigarettePaper);
            if (cigaretteFilter) Destroy(cigaretteFilter);
            if (cigaretteEmber) Destroy(cigaretteEmber);
            if (smokeMaterial) Destroy(smokeMaterial);
            if (smoke) Destroy(smoke.gameObject);
            if (breath) Destroy(breath.gameObject);
            if (cough) Destroy(cough.gameObject);
        }
    }
}
