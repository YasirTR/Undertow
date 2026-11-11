using System.Collections;
using Undertow.Interaction;
using Undertow.Player;
using Undertow.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Undertow.Progression
{
    [DefaultExecutionOrder(-50)]
    public sealed class DayTwoStreetSequence : MonoBehaviour
    {
        public enum Beat { Arrival, AwaitingTrade, Trade, Park, Finished }

        [SerializeField] private BlockoutFirstPerson player;
        [SerializeField] private PlayerInteractor interactor;
        [SerializeField] private Camera playerCamera, shotCamera;
        [SerializeField] private Light shotLight;
        [SerializeField] private CanvasGroup fade, cinemaBars;
        [SerializeField] private InteractionTarget dealer;
        [SerializeField] private Animator playerActor, dealerActor;
        [SerializeField] private Animator[] friends;
        [SerializeField] private Transform streetStart, tradePlayerMark, tradeShot, parkPlayerMark, parkShot;
        [SerializeField] private GameObject streetRoute;
        [SerializeField] private Transform packet, payment;
        [SerializeField] private Transform[] cigarettes;
        [SerializeField] private ParticleSystem smoke;
        [SerializeField] private string nextScenePath;

        public Beat CurrentBeat { get; private set; }

        private Arm playerRight, dealerRight;
        private Arm[] parkArms;
        private Animator[] parkActors;
        private SkinnedMeshRenderer[] playerMeshes;
        private float shotTime;
        private int nextPuff, nextCough;
        private AudioSource[] parkCoughs;

        private IEnumerator Start()
        {
            if (!Application.CanStreamedLevelBeLoaded(nextScenePath))
            {
                Debug.LogError("Day 2 street sequence requires Day 3 in Build Settings.", this);
                yield break;
            }

            SetStandingIdle();
            playerCamera.transform.SetParent(player.transform, false);
            playerCamera.transform.SetLocalPositionAndRotation(new Vector3(0, 1.58f, .10f), Quaternion.identity);
            player.SetView(playerCamera.transform);
            playerMeshes = playerActor.GetComponentsInChildren<SkinnedMeshRenderer>();
            foreach (var mesh in playerMeshes) mesh.enabled = false;
            playerRight = new Arm(playerActor);
            dealerRight = new Arm(dealerActor);
            parkActors = new[] { playerActor, friends[0], friends[1], friends[2] };
            parkCoughs = new AudioSource[parkActors.Length];
            parkArms = new[] { playerRight, new Arm(friends[0]), new Arm(friends[1]), new Arm(friends[2]) };
            dealer.completed.AddListener(OnDealerInteraction);
            dealer.SetAvailable(false);
            fade.alpha = 1;
            cinemaBars.alpha = 0;
            PlacePlayer(streetStart);
            shotCamera.enabled = false;
            playerCamera.enabled = true;
            player.enabled = true;
            interactor.enabled = true;
            yield return FadeTo(0, .65f);

            CurrentBeat = Beat.AwaitingTrade;
            dealer.SetAvailable(true);
            while (CurrentBeat == Beat.AwaitingTrade) yield return null;

            yield return FadeTo(1, .25f);
            streetRoute.SetActive(false);
            PlacePlayer(tradePlayerMark);
            SetStandingIdle();
            Face(dealerActor.transform, player.transform.position);
            UseShot(tradeShot);
            yield return FadeTo(0, .45f);
            yield return AdvanceShot(4f);
            yield return FadeTo(1, .5f);
            packet.gameObject.SetActive(false);
            payment.gameObject.SetActive(false);

            CurrentBeat = Beat.Park;
            shotTime = 0;
            PlacePlayer(parkPlayerMark);
            SetStandingIdle();
            UseShot(parkShot);
            foreach (var cigarette in cigarettes) cigarette.gameObject.SetActive(true);
            yield return FadeTo(0, .65f);
            yield return AdvanceShot(4.7f);
            yield return FadeTo(1, .85f);
            CurrentBeat = Beat.Finished;
            yield return null;
            while (MenuController.BlocksGameplay ||
                System.Array.Exists(parkCoughs, source => source && source.isPlaying)) yield return null;
            SceneManager.LoadSceneAsync(nextScenePath, LoadSceneMode.Single);
        }

        private void OnDealerInteraction(string id, string action)
        {
            if (CurrentBeat != Beat.AwaitingTrade || id != dealer.stableId ||
                action != "Used" || MenuController.BlocksGameplay) return;

            CurrentBeat = Beat.Trade;
            dealer.SetAvailable(false);
            LockControls();
        }

        private void LockControls()
        {
            player.enabled = false;
            interactor.enabled = false;
            if (MenuController.BlocksGameplay) return;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        private void SetStandingIdle()
        {
            int idle = Animator.StringToHash("Base Layer.idle");
            if (!playerActor.HasState(0, idle)) return;
            playerActor.ResetTrigger("GettingUp");
            playerActor.Play(idle, 0, 0);
            playerActor.Update(0);
        }

        private void PlacePlayer(Transform mark)
        {
            var controller = player.GetComponent<CharacterController>();
            controller.enabled = false;
            player.transform.SetPositionAndRotation(mark.position, mark.rotation);
            controller.enabled = true;
        }

        private static void Face(Transform actor, Vector3 point)
        {
            Vector3 direction = point - actor.position;
            direction.y = 0;
            if (direction.sqrMagnitude > .001f) actor.rotation = Quaternion.LookRotation(direction);
        }

        private void UseShot(Transform mark)
        {
            foreach (var mesh in playerMeshes) mesh.enabled = true;
            shotCamera.transform.SetPositionAndRotation(mark.position, mark.rotation);
            shotCamera.enabled = true;
            shotLight.gameObject.SetActive(true);
            playerCamera.enabled = false;
            cinemaBars.alpha = 1;
        }

        private IEnumerator FadeTo(float alpha, float duration)
        {
            float start = fade.alpha;
            float elapsed = 0;
            while (elapsed < duration)
            {
                if (!MenuController.BlocksGameplay) elapsed += Time.deltaTime;
                fade.alpha = Mathf.SmoothStep(start, alpha, elapsed / duration);
                yield return null;
            }
            fade.alpha = alpha;
        }

        private IEnumerator AdvanceShot(float duration)
        {
            while (shotTime < duration)
            {
                if (!MenuController.BlocksGameplay) shotTime += Time.deltaTime;
                yield return null;
            }
        }

        private void Update() => RestoreArmPoses();

        private void RestoreArmPoses()
        {
            playerRight?.Restore();
            dealerRight?.Restore();
            if (parkArms == null) return;
            for (int i = 1; i < parkArms.Length; i++) parkArms[i].Restore();
        }

        private void LateUpdate()
        {
            if (CurrentBeat != Beat.Trade && CurrentBeat != Beat.Park) return;

            // The inherited wake animator can enable movement when its state exits.
            if (player.enabled) LockControls();
            if (CurrentBeat == Beat.Trade && shotCamera.enabled) PoseExchange();
            if (CurrentBeat == Beat.Park) PoseGroup();
        }

        private void PoseExchange()
        {
            var midpoint = (player.transform.position + dealerActor.transform.position) * .5f;
            midpoint.y = (playerRight.Shoulder.y + dealerRight.Shoulder.y) * .5f - .23f;
            bool paying = shotTime < 2f;
            float time = paying ? shotTime : shotTime - 2f;
            float reach = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.16f, .83f, time)) *
                          (1 - Mathf.SmoothStep(0, 1, Mathf.InverseLerp(1.07f, 1.82f, time)));
            Vector3 across = player.transform.right * .04f;
            playerRight.Reach(midpoint + across, reach);
            dealerRight.Reach(midpoint - across, reach);

            // Each actor uses the same hand for both exchanges, with a withdrawal between them.
            payment.gameObject.SetActive(paying);
            packet.gameObject.SetActive(!paying);
            if (paying) Hold(payment, time < .96f ? playerRight : dealerRight);
            else Hold(packet, time < .96f ? dealerRight : playerRight);
        }

        private void PoseGroup()
        {
            for (int i = 0; i < parkArms.Length; i++)
            {
                float time = shotTime - i * .33f;
                var arm = parkArms[i];
                if (!arm.Head || !arm.Hand) continue;
                var actor = parkActors[i].transform;
                Vector3 mouth = arm.Head.position + actor.forward * .1f - Vector3.up * .065f;
                float reach = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.35f, 1.16f, time)) *
                              (1 - Mathf.SmoothStep(0, 1, Mathf.InverseLerp(2.15f, 3.12f, time)));
                float inhale = Mathf.Sin(time * 5f + i) * .007f * reach;
                arm.Reach(mouth + actor.right * .025f + actor.forward * .045f + Vector3.up * inhale, reach);
                cigarettes[i].SetPositionAndRotation(arm.Hand.position + actor.forward * .04f,
                    Quaternion.LookRotation(actor.forward + Vector3.up * Mathf.Lerp(.23f, -.10f, reach), Vector3.up));
                if (i == nextPuff && time >= 2.14f && !MenuController.BlocksGameplay)
                {
                    for (int puff = 0; puff < 5; puff++)
                    {
                        float spread = (puff - 2) * .035f;
                        smoke.Emit(new ParticleSystem.EmitParams
                        {
                            position = mouth + actor.right * spread * .22f,
                            velocity = Vector3.up * (.19f + puff * .018f) + actor.forward * .12f + actor.right * spread,
                            startSize = .08f + puff * .018f
                        }, 1);
                    }
                    nextPuff++;
                }

                if (i == nextCough && time >= 2.46f && !MenuController.BlocksGameplay)
                {
                    var cough = SmokingCough.CreateSource(arm.Head, .42f, true);
                    parkCoughs[i] = cough;
                    if (cough)
                    {
                        cough.pitch = .94f + i * .04f;
                        cough.Play();
                    }
                    nextCough++;
                }
            }
        }

        private static void Hold(Transform prop, Arm arm)
        {
            if (arm.Hand) prop.SetPositionAndRotation(arm.Hand.position, arm.Hand.rotation);
        }

        private void OnDisable()
        {
            if (dealer) dealer.completed.RemoveListener(OnDealerInteraction);
            if (parkCoughs != null)
                foreach (var source in parkCoughs)
                    if (source) Destroy(source.gameObject);
            RestoreArmPoses();
        }

        private sealed class Arm
        {
            private readonly Transform upper, lower, actor;
            private Quaternion upperPose, lowerPose;
            private bool posed;
            public Transform Hand { get; }
            public Transform Head { get; }
            public Vector3 Shoulder => upper ? upper.position : actor.position + Vector3.up * 1.35f;

            public Arm(Animator animator)
            {
                actor = animator.transform;
                if (!animator.isHuman) return;
                upper = animator.GetBoneTransform(HumanBodyBones.RightUpperArm);
                lower = animator.GetBoneTransform(HumanBodyBones.RightLowerArm);
                Hand = animator.GetBoneTransform(HumanBodyBones.RightHand);
                Head = animator.GetBoneTransform(HumanBodyBones.Head);
            }

            public void Reach(Vector3 target, float weight)
            {
                if (!upper || !lower || !Hand || weight <= 0) return;
                Vector3 shoulder = upper.position;
                Vector3 reach = Vector3.Lerp(Hand.position, target, weight) - shoulder;
                float a = Vector3.Distance(shoulder, lower.position);
                float b = Vector3.Distance(lower.position, Hand.position);
                if (a < .001f || b < .001f || reach.sqrMagnitude < .000001f) return;
                Vector3 axis = reach.normalized;
                float distance = Mathf.Clamp(reach.magnitude, Mathf.Abs(a - b) + .0001f, a + b - .0001f);
                float along = (a * a - b * b + distance * distance) / (2 * distance);
                Vector3 pole = Vector3.ProjectOnPlane(-actor.up, axis).normalized;
                Vector3 elbow = shoulder + axis * along + pole * Mathf.Sqrt(Mathf.Max(0, a * a - along * along));

                upperPose = upper.localRotation;
                lowerPose = lower.localRotation;
                upper.rotation = Quaternion.FromToRotation(lower.position - shoulder, elbow - shoulder) * upper.rotation;
                lower.rotation = Quaternion.FromToRotation(Hand.position - lower.position, shoulder + axis * distance - lower.position) * lower.rotation;
                posed = true;
            }

            public void Restore()
            {
                if (!posed) return;
                if (upper) upper.localRotation = upperPose;
                if (lower) lower.localRotation = lowerPose;
                posed = false;
            }
        }
    }
}
