using UnityEngine;
using UnityEngine.Rendering;

namespace Undertow.Player
{
    /// <summary>Sandbox-only look test. Disable to restore the captured scene lighting.</summary>
    [ExecuteAlways]
    public sealed class BlockoutAtmosphereTrial : MonoBehaviour
    {
        [Range(0,1)] public float intensity = .65f;
        public Color fogColor = new(.27f,.31f,.34f);
        public Color ambientColor = new(.28f,.32f,.38f);
        [Min(1)] public float fogStart = 28;
        [Min(2)] public float fogEnd = 110;
        [SerializeField] private Volume volume;
        [SerializeField] private GameObject trialLights;
        [SerializeField] private bool configured, oldFog;
        [SerializeField] private Color oldFogColor, oldAmbient;
        [SerializeField] private FogMode oldMode;
        [SerializeField] private float oldStart, oldEnd, oldDensity;

        public void Configure(Volume effectVolume, GameObject lights)
        {
            volume=effectVolume; trialLights=lights;
            oldFog=RenderSettings.fog; oldFogColor=RenderSettings.fogColor;
            oldMode=RenderSettings.fogMode; oldStart=RenderSettings.fogStartDistance;
            oldEnd=RenderSettings.fogEndDistance; oldDensity=RenderSettings.fogDensity;
            oldAmbient=RenderSettings.ambientLight;
            configured=true;
            Apply();
        }
        private void OnEnable() { if(configured) Apply(); }
        private void Update() { if(configured) Apply(); }
        private void OnDisable() { if(configured) Restore(); }
        private void Apply()
        {
            if(intensity<=0) { Restore(); return; }
            RenderSettings.fog=true;
            RenderSettings.fogMode=FogMode.Linear;
            RenderSettings.fogColor=Color.Lerp(oldFogColor,fogColor,intensity);
            RenderSettings.fogStartDistance=fogStart;
            RenderSettings.fogEndDistance=Mathf.Max(fogStart+1,fogEnd)/Mathf.Max(.1f,intensity);
            RenderSettings.ambientLight=Color.Lerp(oldAmbient,ambientColor,intensity);
            if(volume!=null) volume.weight=intensity;
            if(trialLights!=null && !trialLights.activeSelf) trialLights.SetActive(true);
        }
        private void Restore()
        {
            RenderSettings.fog=oldFog; RenderSettings.fogColor=oldFogColor;
            RenderSettings.fogMode=oldMode; RenderSettings.fogStartDistance=oldStart;
            RenderSettings.fogEndDistance=oldEnd; RenderSettings.fogDensity=oldDensity;
            RenderSettings.ambientLight=oldAmbient;
            if(volume!=null) volume.weight=0;
            if(trialLights!=null && trialLights.activeSelf) trialLights.SetActive(false);
        }
    }
}
