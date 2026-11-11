using Undertow.Interaction;
using Undertow.Player;
using UnityEngine;

namespace Undertow.Progression
{
    /// <summary>Turns one E interaction with the package into the day-one consumption event.</summary>
    [RequireComponent(typeof(InteractionTarget))]
    public sealed class DrugUseOnInteraction : MonoBehaviour
    {
        [SerializeField] private PrototypeDayProgression progression;
        [SerializeField] private InteractionTarget target;
        [SerializeField, Min(1)] private int requiredDay = 1;

        [SerializeField] private PowderUseGesture useGesture;
        [SerializeField] private InteractionTarget requiredLockedDoor;

        private bool DoorSecured => requiredLockedDoor == null ||
            (requiredLockedDoor.locked && !requiredLockedDoor.IsOpen && !requiredLockedDoor.IsMoving);

        private bool used;

        private void Reset()
        {
            target = GetComponent<InteractionTarget>();
            target.stableId = "home.drug.use";
            target.displayName = "Şeker Pudra paketi";
            target.kind = InteractionKind.Action;
            target.description = "Şeker Pudra kullanıldı.";
            target.unavailableMessage = "Bu paket artık kullanılamaz.";
        }

        private void Awake()
        {
            if (target == null) target = GetComponent<InteractionTarget>();
            if (progression != null) return;
            foreach (var candidate in FindObjectsByType<PrototypeDayProgression>(FindObjectsSortMode.None))
            {
                if (candidate.gameObject.scene != gameObject.scene) continue;
                if (progression != null)
                {
                    progression = null;
                    break;
                }
                progression = candidate;
            }
        }

        private void OnEnable()
        {
            if (target == null) target = GetComponent<InteractionTarget>();
            if (target == null || progression == null)
            {
                Debug.LogError("Drug use prop needs an InteractionTarget and PrototypeDayProgression.", this);
                return;
            }

            target.completed.AddListener(OnCompleted);
            if (requiredLockedDoor != null) requiredLockedDoor.completed.AddListener(OnDoorChanged);
            RefreshAvailability();
        }

        private void Update() { if (requiredLockedDoor != null) RefreshAvailability(); }
        private void OnDoorChanged(string id, string action) => RefreshAvailability();
        private void RefreshAvailability()
        {
            if (target == null || progression == null) return;
            target.SetAvailable(!used && progression.CurrentDay == requiredDay && !progression.DrugConsumed && DoorSecured);
            if (requiredLockedDoor != null && !DoorSecured)
                target.unavailableMessage = "Önce oda kapısını kapatıp [F] ile kilitle.";
        }

        private void OnDisable()
        {
            if (target != null) target.completed.RemoveListener(OnCompleted);
            if (requiredLockedDoor != null) requiredLockedDoor.completed.RemoveListener(OnDoorChanged);
        }

        private void OnCompleted(string id, string action)
        {
            if (used || target == null || progression == null || id != target.stableId
                || action != "Used" || progression.CurrentDay != requiredDay || progression.DrugConsumed || !DoorSecured)
                return;

            used = true;
            target.SetAvailable(false);
            progression.MarkDrugConsumed();
            if (useGesture != null) useGesture.Play();
            gameObject.SetActive(false);
        }
    }
}



