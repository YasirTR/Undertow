using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Undertow.Mirror
{
    /// <summary>Temporary planar reflection for a flat surface facing local forward.</summary>
    [RequireComponent(typeof(Renderer))]
    public sealed class PlanarMirrorPrototype : MonoBehaviour
    {
        [SerializeField, Min(64)] private int textureSize = 512;
        [SerializeField] private LayerMask reflectionMask = ~0;
        [SerializeField] private Camera sourceCamera;

        private Camera reflectionCamera;
        private RenderTexture reflectionTexture;
        private Renderer mirrorRenderer;
        private Material originalMaterial;
        private Material mirrorMaterial;
        private bool rendering;

        private void OnEnable()
        {
            mirrorRenderer = GetComponent<Renderer>();
            originalMaterial = mirrorRenderer.sharedMaterial;
        }

        private void LateUpdate()
        {
            Camera source = sourceCamera != null ? sourceCamera : Camera.main;
            if (source == null || rendering) return;
            if (!EnsureResources()) return;

            Vector3 normal = transform.forward.normalized;
            Vector3 planePoint = transform.position + normal * 0.01f;
            // Only the front of the mirror is reflective.
            if (Vector3.Dot(source.transform.position - planePoint, normal) <= 0f) return;

            reflectionCamera.CopyFrom(source);
            reflectionCamera.enabled = false;
            reflectionCamera.targetTexture = reflectionTexture;
            reflectionCamera.cullingMask = reflectionMask;
            reflectionCamera.transform.position = source.transform.position
                - 2f * Vector3.Dot(source.transform.position - planePoint, normal) * normal;
            reflectionCamera.transform.rotation = Quaternion.LookRotation(
                Vector3.Reflect(source.transform.forward, normal),
                Vector3.Reflect(source.transform.up, normal));

            var request = new UniversalRenderPipeline.SingleCameraRequest
            {
                destination = reflectionTexture
            };
            if (!RenderPipeline.SupportsRenderRequest(reflectionCamera, request)) return;

            rendering = true;
            bool previousMirrorVisibility = mirrorRenderer.forceRenderingOff;
            try
            {
                mirrorRenderer.forceRenderingOff = true;
                RenderPipeline.SubmitRenderRequest(reflectionCamera, request);
            }
            finally
            {
                mirrorRenderer.forceRenderingOff = previousMirrorVisibility;
                rendering = false;
            }
        }

        private bool EnsureResources()
        {
            if (reflectionTexture == null || reflectionTexture.width != textureSize)
            {
                if (reflectionTexture != null)
                {
                    reflectionTexture.Release();
                    Destroy(reflectionTexture);
                }
                reflectionTexture = new RenderTexture(textureSize, textureSize, 16)
                {
                    name = $"{name}_ReflectionTexture",
                    hideFlags = HideFlags.HideAndDontSave
                };
                reflectionTexture.Create();
            }

            if (reflectionCamera == null)
            {
                var cameraObject = new GameObject($"{name}_ReflectionCamera");
                cameraObject.hideFlags = HideFlags.HideAndDontSave;
                reflectionCamera = cameraObject.AddComponent<Camera>();
                reflectionCamera.enabled = false;
            }

            if (mirrorMaterial == null)
            {
                Shader shader = Shader.Find("Universal Render Pipeline/Unlit");
                if (shader == null)
                {
                    Debug.LogError("URP Unlit shader bulunamadı.", this);
                    return false;
                }
                mirrorMaterial = new Material(shader)
                {
                    name = $"{name}_MirrorMaterial",
                    hideFlags = HideFlags.HideAndDontSave
                };
                mirrorRenderer.material = mirrorMaterial;
            }

            mirrorMaterial.SetTexture("_BaseMap", reflectionTexture);
            return true;
        }

        private void OnDisable()
        {
            if (mirrorRenderer != null && mirrorRenderer.sharedMaterial == mirrorMaterial)
                mirrorRenderer.sharedMaterial = originalMaterial;
            if (reflectionCamera != null) Destroy(reflectionCamera.gameObject);
            if (reflectionTexture != null)
            {
                reflectionTexture.Release();
                Destroy(reflectionTexture);
            }
            if (mirrorMaterial != null) Destroy(mirrorMaterial);
            reflectionCamera = null;
            reflectionTexture = null;
            mirrorMaterial = null;
        }
    }
}
