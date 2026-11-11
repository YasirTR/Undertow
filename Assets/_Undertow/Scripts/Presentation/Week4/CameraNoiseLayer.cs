using UnityEngine;
using Undertow.UI;
namespace Undertow.Presentation
{
    /// <summary>Independent child pivot: mouse-look remains owned by the existing FPS controller.</summary>
    public sealed class CameraNoiseLayer : MonoBehaviour
    {
        public PhasePresentation presentation;
        [Range(0,2)] public float maxDegrees = .65f;
        [Range(0,.05f)] public float maxDisplacement = .006f;
        public float frequency = 1.8f;
        [Range(0,5)] public float rollDegrees = 1.8f;
        [Range(0,8)] public float fovBreathing = 2.8f;
        Vector3 origin; Quaternion rotation; float clock;
        Camera view; float baseFov;
        void Awake() { origin = transform.localPosition; rotation = transform.localRotation; view=GetComponentInChildren<Camera>();if(view!=null)baseFov=view.fieldOfView; }
        void LateUpdate()
        {
            if (MenuController.BlocksGameplay || Time.timeScale == 0) return;
            clock += Time.deltaTime * frequency;
            float gain = (presentation != null ? presentation.ShakeStrength : 0) * MenuSettings.VisualEffects;
            Vector3 noise = new Vector3(Mathf.PerlinNoise(clock, 1.7f), Mathf.PerlinNoise(8.1f, clock), Mathf.PerlinNoise(clock, 14.3f)) * 2 - Vector3.one;
            float glitch=(presentation!=null ? presentation.GlitchStrength : 0)*MenuSettings.VisualEffects;
            float burst=presentation!=null ? presentation.GlitchPulse : 0;
            float stepped=Mathf.Floor(clock*7)/7;
            float jump=(Mathf.PerlinNoise(stepped*11,37)*2-1)*burst*glitch;
            transform.localPosition = origin + noise * (maxDisplacement * gain) + Vector3.right*(jump*.018f);
            Vector3 angles=noise*(maxDegrees*gain*2.5f);
            angles.z+=glitch*rollDegrees*Mathf.Sin(clock*.55f)+jump*1.2f;
            angles.y+=jump*.9f;
            transform.localRotation = rotation * Quaternion.Euler(angles);
            if(view!=null)view.fieldOfView=baseFov+glitch*fovBreathing*Mathf.Sin(clock*.6f)+jump*.75f;
        }
        void OnDisable() { transform.localPosition = origin; transform.localRotation = rotation;if(view!=null)view.fieldOfView=baseFov; }
    }
}
