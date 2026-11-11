using Undertow.UI;
using UnityEngine;

namespace Undertow.Player
{
    internal static class SmokingCough
    {
        private static AudioClip clip;

        public static AudioSource CreateSource(Transform parent, float volume, bool spatial)
        {
            if (!clip) clip = Resources.Load<AudioClip>("SmokingCough");
            if (!clip) return null;

            var emitter = new GameObject("Smoking cough");
            emitter.transform.SetParent(parent, false);
            var source = emitter.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.clip = clip;
            source.spatialBlend = spatial ? 1 : 0;
            source.minDistance = 2;
            source.maxDistance = 12;
            source.dopplerLevel = 0;

            var settings = emitter.AddComponent<SettingsAudioSource>();
            settings.channel = SettingsAudioSource.Channel.Effects;
            settings.baseVolume = volume;
            settings.Apply();
            return source;
        }
    }
}
