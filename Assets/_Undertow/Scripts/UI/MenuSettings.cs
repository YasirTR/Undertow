using System;
using UnityEngine;

namespace Undertow.UI
{
    public static class MenuSettings
    {
        public const string Prefix = "Undertow.Settings.";
        public static event Action Changed;
        public static float Master => Read("Master", 1f);
        public static float Music => Read("Music", .65f);
        public static float Effects => Read("Effects", .8f);
        public static float VisualEffects => Read("VisualEffects", 1f);
        private static float Read(string key, float fallback) => Mathf.Clamp01(PlayerPrefs.GetFloat(Prefix + key, fallback));
        public static void Set(string key, float value)
        {
            PlayerPrefs.SetFloat(Prefix + key, Mathf.Clamp01(value));
            Apply();
        }
        public static void Apply() { AudioListener.volume = Master; Changed?.Invoke(); }
        public static void Save() => PlayerPrefs.Save();
    }
}
