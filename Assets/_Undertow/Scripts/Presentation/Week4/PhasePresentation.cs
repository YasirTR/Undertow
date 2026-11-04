using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Undertow.UI;

namespace Undertow.Presentation
{
    public enum VisualStage { Normal, FirstUse, Withdrawal, Search, Collapse, Hospital }

    /// <summary>Presentation only: progression calls SetStage; this component never advances the story.</summary>
    public sealed class PhasePresentation : MonoBehaviour
    {
        public Volume targetVolume;
        public VolumeProfile[] profiles;
        public VisualStage initialStage = VisualStage.Normal;
        [Min(.1f)] public float transitionSeconds = 1.5f;
        [Range(0, 1)] public float breathingPhase;
        public bool externalBreathingClock;
        [Range(0,2)] public float glitchIntensity = 1f;
        public VisualStage Stage { get; private set; }
        public float ShakeStrength => Stage == VisualStage.Search ? .85f : Stage == VisualStage.Collapse ? .65f : Stage == VisualStage.Withdrawal ? .15f : 0;
        public float GlitchStrength => (Stage == VisualStage.Search ? 1f : Stage == VisualStage.Collapse ? .85f : Stage == VisualStage.Withdrawal ? .25f : 0) * glitchIntensity;
        // Irregular short bursts without flashing the exposure or the UI.
        public float GlitchPulse => Mathf.Pow(Mathf.Max(0, Mathf.Sin(pulseTime * 1.9f + Mathf.Sin(pulseTime * .67f))), 12);
        public float MirrorStrength => Stage == VisualStage.Normal || Stage == VisualStage.Hospital ? 0 : Stage == VisualStage.FirstUse ? .12f : Stage == VisualStage.Withdrawal ? .3f : .65f;
        VolumeProfile runtime;
        float pulseTime;
        ColorAdjustments color;
        Bloom bloom;
        FilmGrain grain;
        Vignette vignette;
        ChromaticAberration chromatic;
        LensDistortion lens;
        DepthOfField depth;
        public VolumeProfile RuntimeProfile => runtime;

        void Awake()
        {
            runtime = ScriptableObject.CreateInstance<VolumeProfile>();
            color = runtime.Add<ColorAdjustments>(true); bloom = runtime.Add<Bloom>(true);
            grain = runtime.Add<FilmGrain>(true); vignette = runtime.Add<Vignette>(true);
            chromatic = runtime.Add<ChromaticAberration>(true); lens = runtime.Add<LensDistortion>(true);
            depth = runtime.Add<DepthOfField>(true);
            targetVolume.profile = runtime;
            SetStage(initialStage); Evaluate(100f);
        }
        public void SetStage(VisualStage stage) { Stage = stage; }
        void Update()
        {
            if (MenuController.BlocksGameplay || Time.timeScale == 0) return;
            pulseTime += Time.deltaTime;
            if (!externalBreathingClock) breathingPhase = (pulseTime * .22f) % 1f;
            Evaluate(Time.deltaTime);
        }
        public void Evaluate(float delta)
        {
            if (runtime == null || profiles == null || profiles.Length <= (int)Stage || profiles[(int)Stage] == null) return;
            var source = profiles[(int)Stage];
            float t = 1 - Mathf.Exp(-Mathf.Max(0, delta) * 4 / Mathf.Max(.1f, transitionSeconds));
            float comfort = MenuSettings.VisualEffects;
            float glitch = GlitchStrength * comfort;
            float burst = GlitchPulse;
            if (source.TryGet<ColorAdjustments>(out var c))
            {
                color.postExposure.value = Mathf.Lerp(color.postExposure.value, c.postExposure.value, t);
                color.saturation.value = Mathf.Lerp(color.saturation.value, c.saturation.value, t);
                color.contrast.value = Mathf.Lerp(color.contrast.value, c.contrast.value, t);
                color.colorFilter.value = Color.Lerp(color.colorFilter.value, c.colorFilter.value, t);
            }
            if (source.TryGet<Bloom>(out var b))
            {
                bloom.intensity.value = Mathf.Lerp(bloom.intensity.value, b.intensity.value, t);
                bloom.threshold.value = b.threshold.value;
            }
            if (source.TryGet<FilmGrain>(out var g)) grain.intensity.value = Mathf.Lerp(grain.intensity.value, g.intensity.value * comfort + glitch * (.08f + .18f * burst), t);
            if (source.TryGet<Vignette>(out var v))
            {
                float pulse = GlitchStrength * .09f * (.5f + .5f * Mathf.Sin(breathingPhase * Mathf.PI * 2));
                vignette.intensity.value = Mathf.Lerp(vignette.intensity.value, (v.intensity.value + pulse) * comfort, t);
                vignette.smoothness.value = v.smoothness.value;
            }
            if (source.TryGet<ChromaticAberration>(out var a)) chromatic.intensity.value = Mathf.Lerp(chromatic.intensity.value, a.intensity.value * comfort + glitch * (.075f + .35f * burst), Mathf.Max(t, .6f * burst));
            if (source.TryGet<LensDistortion>(out var l))
            {
                lens.intensity.value = Mathf.Lerp(lens.intensity.value, l.intensity.value * comfort + glitch * (-.09f * Mathf.Sin(pulseTime * 1.4f) - .11f * burst), t);
                lens.center.value = new Vector2(.5f + .07f * glitch * burst * Mathf.Sin(pulseTime * 17), .5f + .035f * glitch * Mathf.Sin(pulseTime * .9f));
            }
            if (source.TryGet<DepthOfField>(out var d))
            {
                depth.mode.value = d.mode.value;
                depth.gaussianStart.value = d.gaussianStart.value; depth.gaussianEnd.value = d.gaussianEnd.value;
                depth.gaussianMaxRadius.value = Mathf.Lerp(depth.gaussianMaxRadius.value, d.gaussianMaxRadius.value * comfort + .45f * glitch * burst, t);
                depth.active = d.active && comfort > .01f;
            }
            // The zero setting removes disruptive effects immediately, including during a transition.
            if (comfort <= .001f) { grain.intensity.value = 0; vignette.intensity.value = 0; chromatic.intensity.value = 0; lens.intensity.value = 0; depth.active = false; }
        }
        void OnDestroy()
        {
            if (targetVolume != null) targetVolume.profile = null;
            if (runtime == null) return;
            foreach (var component in runtime.components) Destroy(component);
            Destroy(runtime);
        }
    }
}
