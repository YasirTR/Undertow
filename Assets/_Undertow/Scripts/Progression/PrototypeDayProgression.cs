using UnityEngine;

namespace Undertow.Progression
{
    /// <summary>Owns the current day and whether the player has consumed the drug.</summary>
    public sealed class PrototypeDayProgression : MonoBehaviour
    {
        [SerializeField, Min(1)] private int currentDay = 1;
        public DayEffectProgression effectProgression;

        private bool drugConsumed;
        private bool transitionInProgress;

        public int CurrentDay => currentDay;
        public bool DrugConsumed => drugConsumed;

        public void MarkDrugConsumed()
        {
            if (drugConsumed || transitionInProgress) return;
            drugConsumed = true;
            effectProgression?.RecordConsumption();
            Debug.Log("Prototip: tüketim kaydedildi; aynayla etkileşilebilir.", this);
        }

        public bool TryBeginDayTransition()
        {
            if (!drugConsumed || transitionInProgress) return false;
            transitionInProgress = true;
            return true;
        }

        public void CompleteDayTransition()
        {
            if (!transitionInProgress) return;
            currentDay++;
            drugConsumed = false;
            transitionInProgress = false;
            Debug.Log($"Prototip: gün {currentDay}.", this);
        }

        public void CancelDayTransition() => transitionInProgress = false;
    }
}
