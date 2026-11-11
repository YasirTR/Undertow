using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Undertow.UI
{
    public sealed class VisualComfortSettings : MonoBehaviour
    {
        private readonly List<Action<float>> apply = new List<Action<float>>();
        private readonly List<Volume> ownedProfiles = new List<Volume>();
        private void Start()
        {
            // Runtime copies preserve authored profiles. Color grading and scene lighting remain intact.
            foreach (var volume in FindObjectsByType<Volume>(FindObjectsSortMode.None))
            {
                if (volume.sharedProfile == null) continue;
                bool owns = !volume.HasInstantiatedProfile();
                var profile = volume.profile;
                if (owns) ownedProfiles.Add(volume);
                if (profile.TryGet<FilmGrain>(out var grain)) Bind(grain.intensity);
                if (profile.TryGet<Vignette>(out var vignette)) Bind(vignette.intensity);
                if (profile.TryGet<ChromaticAberration>(out var chromatic)) Bind(chromatic.intensity);
                if (profile.TryGet<LensDistortion>(out var lens)) Bind(lens.intensity);
                if (profile.TryGet<MotionBlur>(out var blur)) Bind(blur.intensity);
                if (profile.TryGet<DepthOfField>(out var depth))
                {
                    bool active = depth.active;
                    apply.Add(value => depth.active = active && value > .01f);
                }
            }
            MenuSettings.Changed += Apply;
            Apply();
        }
        private void Bind(FloatParameter parameter)
        {
            float baseline = parameter.value;
            apply.Add(value => parameter.value = baseline * value);
        }
        public void Apply() { foreach (var setter in apply) setter(MenuSettings.VisualEffects); }
        private void OnDestroy()
        {
            MenuSettings.Changed -= Apply;
            foreach (var setter in apply) setter(1f);
            foreach (var volume in ownedProfiles)
            {
                if (volume == null || !volume.HasInstantiatedProfile()) continue;
                var instance = volume.profile;
                volume.profile = null;
                Destroy(instance);
            }
        }
    }
}
