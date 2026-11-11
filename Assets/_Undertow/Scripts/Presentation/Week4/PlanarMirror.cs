using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Undertow.UI;
using Undertow.Player;
namespace Undertow.Presentation
{
    public sealed class PlanarMirror : MonoBehaviour
    {
        public Camera viewer;
        public Renderer surface;
        public PhasePresentation presentation;
        [Range(128,1024)] public int resolution=512;
        public float maxDistance=12f;
        [Range(0,2)] public float distortionGain=1f;
        [Range(0,31)] public int reflectionOnlyLayer=31;
        Camera reflection;
        RenderTexture texture;
        Material material;
        Material original;
        bool oldCulling, flipping;
        float clock;
        public RenderTexture ReflectionTexture => texture;
        public float AppliedDistortion { get; private set; }
        void OnEnable()
        {
            if (viewer == null || surface == null) return;
            original=surface.sharedMaterial; material=new Material(original); surface.sharedMaterial=material;
            texture=new RenderTexture(resolution,resolution,24,RenderTextureFormat.ARGBHalf) { name="Week4_Mirror_Runtime", hideFlags=HideFlags.DontSave };
            texture.Create();
            reflection=new GameObject("Mirror Reflection Camera",typeof(Camera)).GetComponent<Camera>();
            reflection.gameObject.hideFlags=HideFlags.HideAndDontSave;
            reflection.CopyFrom(viewer); reflection.tag="Untagged"; reflection.targetTexture=texture;
            reflection.depth=viewer.depth-1; reflection.enabled=false;
            var data=reflection.GetUniversalAdditionalCameraData(); data.renderPostProcessing=false; data.renderShadows=false; data.requiresColorOption=CameraOverrideOption.Off; data.requiresDepthOption=CameraOverrideOption.Off;
            material.SetTexture("_ReflectionTex",texture);
            RenderPipelineManager.beginCameraRendering+=BeginCamera;
            RenderPipelineManager.endCameraRendering+=EndCamera;
        }
        void LateUpdate()
        {
            if (reflection == null) return;
            if (!MenuController.BlocksGameplay) clock+=Time.deltaTime;
            AppliedDistortion=(presentation != null ? presentation.MirrorStrength : 0)*MenuSettings.VisualEffects*distortionGain;
            material.SetFloat("_Distortion",AppliedDistortion); material.SetFloat("_EffectTime",clock);
            Vector3 normal=transform.forward, point=transform.position;
            float facing=Vector3.Dot(viewer.transform.position-point,normal);
            bool visible=facing>.02f && (viewer.transform.position-point).sqrMagnitude<maxDistance*maxDistance;
            reflection.enabled=visible && !MenuController.BlocksGameplay;
            if (!visible) return;
            Vector4 plane=new Vector4(normal.x,normal.y,normal.z,-Vector3.Dot(normal,point));
            Matrix4x4 matrix=Matrix4x4.identity;
            for(int row=0;row<3;row++) for(int column=0;column<4;column++) matrix[row,column]-=2*plane[row]*plane[column];
            reflection.transform.position=matrix.MultiplyPoint(viewer.transform.position);
            reflection.transform.rotation=Quaternion.LookRotation(Vector3.Reflect(viewer.transform.forward,normal),Vector3.Reflect(viewer.transform.up,normal));
            reflection.worldToCameraMatrix=viewer.worldToCameraMatrix*matrix;
            Vector3 clipPoint=reflection.worldToCameraMatrix.MultiplyPoint(point+normal*.015f);
            Vector3 clipNormal=reflection.worldToCameraMatrix.MultiplyVector(normal).normalized;
            Vector4 clip=new Vector4(clipNormal.x,clipNormal.y,clipNormal.z,-Vector3.Dot(clipPoint,clipNormal));
            reflection.projectionMatrix=viewer.CalculateObliqueMatrix(clip);
            reflection.cullingMask=(viewer.cullingMask | (1<<reflectionOnlyLayer)) & ~(1<<surface.gameObject.layer) & ~(1<<PowderUseGesture.FirstPersonHandLayer);
            material.SetMatrix("_MirrorVP",GL.GetGPUProjectionMatrix(reflection.projectionMatrix,true)*reflection.worldToCameraMatrix);
        }
        void BeginCamera(ScriptableRenderContext context,Camera camera)
        {
            if(camera!=reflection)return;
            oldCulling=GL.invertCulling;GL.invertCulling=!oldCulling;flipping=true;
        }
        void EndCamera(ScriptableRenderContext context,Camera camera)
        {
            if(camera==reflection && flipping) {GL.invertCulling=oldCulling;flipping=false;}
        }
        void OnDisable()
        {
            RenderPipelineManager.beginCameraRendering-=BeginCamera;RenderPipelineManager.endCameraRendering-=EndCamera;
            if(flipping){GL.invertCulling=oldCulling;flipping=false;}
            if(surface!=null)surface.sharedMaterial=original;
            if(reflection!=null)Destroy(reflection.gameObject);
            if(texture!=null){texture.Release();Destroy(texture);}
            if(material!=null)Destroy(material);
        }
    }
}
