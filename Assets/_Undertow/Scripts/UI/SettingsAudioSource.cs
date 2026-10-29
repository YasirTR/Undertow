using UnityEngine;

namespace Undertow.UI
{
    [RequireComponent(typeof(AudioSource))]
    public sealed class SettingsAudioSource : MonoBehaviour
    {
        public enum Channel { Music, Effects }
        public Channel channel;
        [Range(0,1)] public float baseVolume = 1f;
        private AudioSource source;
        private void OnEnable()
        {
            source = GetComponent<AudioSource>();
            MenuSettings.Changed += Apply;
            Apply();
        }
        private void OnDisable() => MenuSettings.Changed -= Apply;
        public void Apply()
        {
            if (source == null) source = GetComponent<AudioSource>();
            source.volume = baseVolume * (channel == Channel.Music ? MenuSettings.Music : MenuSettings.Effects);
        }
    }
}
