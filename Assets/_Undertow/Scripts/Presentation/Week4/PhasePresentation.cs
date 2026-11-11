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
        [Range(0,1)] public float colorDriftIntensity = .85f;
        [Range(.05f,1)] public float colorDriftSpeed = .3f;
        public VisualStage Stage { get; private set; }
        public sealed class EffectState
        {
            public VolumeProfile profile;
            public VisualStage stage;
            public float shake, glitch, mirror, colorIntensity, colorSpeed;
        }
        private EffectState carriedEffects;
        public VisualStage EffectStage => carriedEffects != null ? carriedEffects.stage : Stage;
        public VolumeProfile EffectProfile => carriedEffects != null ? carriedEffects.profile : profiles != null && profiles.Length > (int)Stage ? profiles[(int)Stage] : null;
        static float ShakeFor(VisualStage stage) => stage == VisualStage.Search ? .85f : stage == VisualStage.Collapse ? .65f : stage == VisualStage.Withdrawal ? .15f : 0;
        static float GlitchFor(VisualStage stage) => stage == VisualStage.Search ? 1f : stage == VisualStage.Collapse ? .85f : stage == VisualStage.Withdrawal ? .25f : 0;
        static float MirrorFor(VisualStage stage) => stage == VisualStage.Normal || stage == VisualStage.Hospital ? 0 : stage == VisualStage.FirstUse ? .12f : stage == VisualStage.Withdrawal ? .3f : .65f;
        public float ShakeStrength => carriedEffects != null ? carriedEffects.shake : ShakeFor(Stage);
        public float GlitchStrength => carriedEffects != null ? carriedEffects.glitch : GlitchFor(Stage) * glitchIntensity;
        // Irregular short bursts without flashing the exposure or the UI.
        public float GlitchPulse => Mathf.Pow(Mathf.Max(0, Mathf.Sin(pulseTime * 1.9f + Mathf.Sin(pulseTime * .67f))), 12);
        public float MirrorStrength => carriedEffects != null ? carriedEffects.mirror : MirrorFor(Stage);
        public EffectState CaptureEffects(VisualStage stage)
        {
            return new EffectState { profile = profiles[(int)stage], stage = stage, shake = ShakeFor(stage),
                glitch = GlitchFor(stage) * glitchIntensity, mirror = MirrorFor(stage), colorIntensity = colorDriftIntensity, colorSpeed = colorDriftSpeed };
        }
        public void ApplyEffects(EffectState state) { carriedEffects = state; transitionElapsed = 0; }
        VolumeProfile runtime;
        float pulseTime, transitionElapsed;
        bool stageInitialized;
        ColorAdjustments color;
        Bloom bloom;
        FilmGrain grain;
        Vignette vignette;
        ChromaticAberration chromatic;
        LensDistortion lens;
        DepthOfField depth;
        WhiteBalance whiteBalance;
        SplitToning splitToning;
        public VolumeProfile RuntimeProfile => runtime;

        void Awake()
        {
            runtime = ScriptableObject.CreateInstance<VolumeProfile>();
            color = runtime.Add<ColorAdjustments>(true); bloom = runtime.Add<Bloom>(true);
            grain = runtime.Add<FilmGrain>(true); vignette = runtime.Add<Vignette>(true);
            chromatic = runtime.Add<ChromaticAberration>(true); lens = runtime.Add<LensDistortion>(true);
            depth = runtime.Add<DepthOfField>(true);
            whiteBalance = runtime.Add<WhiteBalance>(true); splitToning = runtime.Add<SplitToning>(true);
            targetVolume.profile = runtime;
            SetStage(initialStage); Evaluate(100f);
        }
        public void SetStage(VisualStage stage)
        {
            if(stageInitialized && Stage==stage)return;
            Stage = stage; transitionElapsed=0; stageInitialized=true;
        }
        void Update() => TickPresentation(Time.deltaTime);
        public void TickPresentation(float delta)
        {
            if (MenuController.BlocksGameplay || Time.timeScale == 0) return;
            pulseTime += Mathf.Max(0,delta);
            if (!externalBreathingClock) breathingPhase = (pulseTime * .22f) % 1f;
            Evaluate(delta);
        }
        public void Evaluate(float delta)
        {
            if (runtime == null) return;
            var source = EffectProfile;
            if (source == null) return;
            float t = 1 - Mathf.Exp(-Mathf.Max(0, delta) * 4 / Mathf.Max(.1f, transitionSeconds));
            float comfort = MenuSettings.VisualEffects;
            float glitch = GlitchStrength * comfort;
            float burst = GlitchPulse;
            transitionElapsed += Mathf.Max(0,delta);
            float colorGain = (carriedEffects != null ? carriedEffects.colorIntensity : colorDriftIntensity) * comfort;
            float wave=.5f+.5f*Mathf.Sin(pulseTime*(carriedEffects != null ? carriedEffects.colorSpeed : colorDriftSpeed));
            float changing=Mathf.Sin(Mathf.Clamp01(transitionElapsed/Mathf.Max(.1f,transitionSeconds))*Mathf.PI);
            Color tintA=Color.white,tintB=Color.white,shadow=Color.gray,highlight=Color.gray;
            float hue=0,temperature=0,whiteTint=0,saturationDrift=0;
            switch(EffectStage)
            {
                case VisualStage.FirstUse:
                    tintA=new Color(1,.67f,.85f);tintB=new Color(.76f,.66f,1);
                    shadow=new Color(.35f,.48f,.62f);highlight=new Color(.68f,.40f,.59f);
                    hue=Mathf.Lerp(-14,14,wave);temperature=-8;whiteTint=18;saturationDrift=8*wave;break;
                case VisualStage.Withdrawal:
                    tintA=new Color(.70f,.88f,1);tintB=new Color(.77f,.94f,.85f);
                    shadow=new Color(.36f,.48f,.57f);highlight=new Color(.52f,.56f,.49f);
                    hue=-5*wave;temperature=-18;whiteTint=-6;break;
                case VisualStage.Search:
                    wave=Mathf.Clamp01(wave*.65f+burst*.35f);
                    tintA=new Color(.65f,.91f,.88f);tintB=new Color(.92f,.62f,.85f);
                    shadow=new Color(.31f,.52f,.50f);highlight=new Color(.62f,.36f,.52f);
                    hue=Mathf.Lerp(-18,24,wave);temperature=Mathf.Lerp(-20,5,wave);whiteTint=burst*20;saturationDrift=-10*wave;break;
                case VisualStage.Collapse:
                    tintA=new Color(.70f,.75f,.91f);tintB=new Color(.84f,.64f,.72f);
                    shadow=new Color(.41f,.35f,.49f);highlight=new Color(.57f,.48f,.42f);
                    hue=-8+16*wave;temperature=-14;whiteTint=8;saturationDrift=-8;break;
                case VisualStage.Hospital:
                    tintA=tintB=new Color(.90f,.96f,1);temperature=-7;break;
            }
            if (source.TryGet<ColorAdjustments>(out var c))
            {
                color.postExposure.value = Mathf.Lerp(color.postExposure.value, c.postExposure.value, t);
                color.saturation.value = Mathf.Lerp(color.saturation.value, c.saturation.value + saturationDrift*colorGain, t);
                color.contrast.value = Mathf.Lerp(color.contrast.value, c.contrast.value, t);
                Color palette=Color.Lerp(tintA,tintB,wave);
                color.colorFilter.value = Color.Lerp(color.colorFilter.value, c.colorFilter.value*Color.Lerp(Color.white,palette,colorGain), t);
                color.hueShift.value=Mathf.Lerp(color.hueShift.value,hue*colorGain,t);
            }
            whiteBalance.temperature.value=Mathf.Lerp(whiteBalance.temperature.value,temperature*colorGain,t);
            whiteBalance.tint.value=Mathf.Lerp(whiteBalance.tint.value,(whiteTint+changing*10)*colorGain,t);
            splitToning.shadows.value=Color.Lerp(splitToning.shadows.value,Color.Lerp(Color.gray,shadow,colorGain),t);
            splitToning.highlights.value=Color.Lerp(splitToning.highlights.value,Color.Lerp(Color.gray,highlight,colorGain),t);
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
            if (comfort <= .001f)
            {
                grain.intensity.value = 0; vignette.intensity.value = 0; chromatic.intensity.value = 0; lens.intensity.value = 0; depth.active = false;
                color.hueShift.value=0;whiteBalance.temperature.value=0;whiteBalance.tint.value=0;
                splitToning.shadows.value=Color.gray;splitToning.highlights.value=Color.gray;
                if(source.TryGet<ColorAdjustments>(out var baseline)){color.colorFilter.value=baseline.colorFilter.value;color.saturation.value=baseline.saturation.value;}
            }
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
