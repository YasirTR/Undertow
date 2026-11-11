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
            target.SetAvailable(!used && progression.CurrentDay == requiredDay && !progression.DrugConsumed);
        }

        private void OnDisable()
        {
            if (target != null) target.completed.RemoveListener(OnCompleted);
        }

        private void OnCompleted(string id, string action)
        {
            if (used || target == null || progression == null || id != target.stableId
                || action != "Used" || progression.CurrentDay != requiredDay || progression.DrugConsumed)
                return;

            used = true;
            progression.MarkDrugConsumed();
            if (useGesture != null) useGesture.Play();
            gameObject.SetActive(false);
        }
    }
}



