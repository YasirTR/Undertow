using UnityEngine;
using UnityEngine.InputSystem;

namespace Undertow.Progression
{
    /// <summary>Sandbox state owner. Real consumption can call MarkDrugConsumed.</summary>
    public sealed class PrototypeDayProgression : MonoBehaviour
    {
        [SerializeField, Min(1)] private int currentDay = 1;
        [SerializeField] private bool enableConsumptionTestKey = true;

        private bool drugConsumed;
        private bool transitionInProgress;

        public int CurrentDay => currentDay;
        public bool DrugConsumed => drugConsumed;

        private void Update()
        {
            if (enableConsumptionTestKey && !Undertow.UI.MenuController.BlocksGameplay
                && Time.timeScale > 0f && Keyboard.current?.cKey.wasPressedThisFrame == true)
                MarkDrugConsumed();
        }

        public void MarkDrugConsumed()
        {
            if (transitionInProgress) return;
            drugConsumed = true;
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

        private void OnGUI()
        {
            if (!enableConsumptionTestKey || transitionInProgress || Undertow.UI.MenuController.BlocksGameplay) return;
            GUI.Box(new Rect(12, 12, 520, 32), GUIContent.none);
            GUI.Label(new Rect(20, 19, 500, 24),
                $"Gün {currentDay} | Tüketildi: {(drugConsumed ? "evet" : "hayır")} | C: test tüketimi");
        }
    }
}
