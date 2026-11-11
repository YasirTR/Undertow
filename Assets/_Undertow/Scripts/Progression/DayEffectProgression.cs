using UnityEngine;
using UnityEngine.Rendering;
using Undertow.Presentation;

namespace Undertow.Progression
{
    /// <summary>Run-local presentation continuity. Story owners report real consumption once.</summary>
    [DefaultExecutionOrder(-40)]
    public sealed class DayEffectProgression : MonoBehaviour
    {
        [Range(1,4)] public int day = 1;
        public PhasePresentation presentation;
        public VisualStage consumptionStage = VisualStage.FirstUse;
        public bool hasConsumption;
        public VolumeProfile fallbackProfile;
        public VisualStage fallbackStage = VisualStage.FirstUse;
        public int fallbackLevel = 1;
        [Range(0,2)] public float fallbackGlitchIntensity;
        [Range(0,1)] public float fallbackColorIntensity;
        [Range(.05f,1)] public float fallbackColorSpeed = .3f;
        private bool consumed;
        private static PhasePresentation.EffectState carried;
        private static int carriedLevel, lastDay;
        public int CurrentLevel { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetRun() { carried = null; carriedLevel = 0; lastDay = 0; }

        private void Awake()
        {
            if (presentation == null) { enabled = false; return; }
            if (day == 1) { ResetRun(); presentation.initialStage = VisualStage.Normal; }
            else
            {
                if (carried == null || lastDay >= day)
                {
                    carried = new PhasePresentation.EffectState { profile = fallbackProfile, stage = fallbackStage,
                        shake = fallbackStage == VisualStage.Search ? .85f : 0,
                        glitch = (fallbackStage == VisualStage.Search ? 1 : 0) * fallbackGlitchIntensity,
                        mirror = fallbackStage == VisualStage.Search ? .65f : .12f,
                        colorIntensity = fallbackColorIntensity, colorSpeed = fallbackColorSpeed };
                    carriedLevel = fallbackLevel;
                }
                presentation.ApplyEffects(carried);
            }
            CurrentLevel = carriedLevel; lastDay = day;
        }

        public void RecordConsumption()
        {
            if (consumed || !hasConsumption || presentation == null) return;
            consumed = true;
            CurrentLevel = ++carriedLevel;
            presentation.SetStage(consumptionStage);
            carried = presentation.CaptureEffects(consumptionStage);
            presentation.ApplyEffects(carried);
        }
    }
}
