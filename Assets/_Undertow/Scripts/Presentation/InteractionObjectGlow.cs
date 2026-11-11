using System.Collections.Generic;
using Undertow.Interaction;
using UnityEngine;
using UnityEngine.Rendering;

namespace Undertow.Presentation
{
    /// <summary>Object-local halo with an Edit Mode preview; original renderers and materials stay intact.</summary>
    [ExecuteAlways, DisallowMultipleComponent, RequireComponent(typeof(InteractionTarget))]
    public sealed class InteractionObjectGlow : MonoBehaviour
    {
        public InteractionTarget target;
        public Material haloMaterial;
        [Min(.001f)] public float width = .025f;
        private Material silhouetteMask;
        private Material silhouetteOutline;
        private readonly List<Overlay> overlays = new List<Overlay>();
        private sealed class Overlay { public Renderer source; public Renderer halo; }

        private void OnEnable() => Rebuild();
#if UNITY_EDITOR
        private void OnValidate() => UnityEditor.EditorApplication.delayCall += Refresh;
        private void Refresh() { if (this != null && isActiveAndEnabled) Rebuild(); }
#endif
        [ContextMenu("Rebuild object halo")]
        public void Rebuild()
        {
            Release();
            if (target == null) target = GetComponent<InteractionTarget>();
            if (target == null || haloMaterial == null) return;
            // Mark the union of every visible rig part before drawing either halo layer.
            // Bit 2 belongs to URP's UserMask; reserved deferred lighting bits stay untouched.
            silhouetteMask = new Material(haloMaterial) { name="Transient silhouette mask", hideFlags=HideFlags.HideAndDontSave, renderQueue=3000 };
            silhouetteMask.SetFloat("_Cull", (float)CullMode.Off);
            silhouetteMask.SetFloat("_ColorMask", 0);
            silhouetteMask.SetFloat("_StencilComp", (float)CompareFunction.Always);
            silhouetteMask.SetFloat("_StencilPass", (float)StencilOp.Replace);
            silhouetteMask.SetFloat("_StencilWriteMask", 4);
            silhouetteOutline = new Material(haloMaterial) { name="Transient silhouette outline", hideFlags=HideFlags.HideAndDontSave, renderQueue=3010 };
            silhouetteOutline.SetFloat("_StencilComp", (float)CompareFunction.NotEqual);
            silhouetteOutline.SetFloat("_StencilPass", (float)StencilOp.Keep);
            silhouetteOutline.SetFloat("_StencilWriteMask", 0);
            var sources = target.GetComponentsInChildren<Renderer>(true);
            foreach (var source in sources)
            {
                if ((source.gameObject.hideFlags & HideFlags.DontSave) != 0 ||
                    source.GetComponentInParent<InteractionTarget>() != target) continue;
                var skin = source as SkinnedMeshRenderer;
                var filter = source.GetComponent<MeshFilter>();
                var mesh = skin != null ? skin.sharedMesh : filter != null ? filter.sharedMesh : null;
                if (mesh == null || !(source is MeshRenderer || skin != null)) continue;
                for (int layer = -1; layer < 2; layer++)
                {
                    var go = new GameObject("_InteractionHalo_" + layer) { hideFlags=HideFlags.HideAndDontSave };
                    go.layer=source.gameObject.layer;
                    go.transform.SetParent(source.transform,false);
                    Renderer halo;
                    if (skin != null)
                    {
                        var copy=go.AddComponent<SkinnedMeshRenderer>();
                        copy.sharedMesh=mesh; copy.bones=skin.bones; copy.rootBone=skin.rootBone;
                        copy.localBounds=skin.localBounds; copy.updateWhenOffscreen=true;
                        halo=copy;
                    }
                    else
                    {
                        go.AddComponent<MeshFilter>().sharedMesh=mesh;
                        halo=go.AddComponent<MeshRenderer>();
                    }
                    var materials = new Material[mesh.subMeshCount];
                    for (int i=0;i<materials.Length;i++) materials[i]=layer<0 ? silhouetteMask : silhouetteOutline;
                    halo.sharedMaterials=materials;
                    halo.shadowCastingMode=ShadowCastingMode.Off; halo.receiveShadows=false;
                    halo.lightProbeUsage=LightProbeUsage.Off; halo.reflectionProbeUsage=ReflectionProbeUsage.Off;
                    var properties=new MaterialPropertyBlock();
                    var color=haloMaterial.GetColor("_Color");
                    bool door=target.kind==InteractionKind.Door;
                    if (door) { color.r*=2.2f; color.g*=2.2f; color.b*=2.2f; }
                    if (layer==0) color.a *= door ? .35f : .2f;
                    if (layer<0) color=Color.clear;
                    properties.SetColor("_Color",color);
                    properties.SetFloat("_Width",layer<0 ? 0f : width*(door ? 1.4f : 1f)*(layer==0 ? 2.6f : 1f));
                    halo.SetPropertyBlock(properties);
                    overlays.Add(new Overlay { source=source, halo=halo });
                }
            }
            UpdateVisibility();
        }
        private void LateUpdate() => UpdateVisibility();
        private void UpdateVisibility()
        {
            bool ready=InteractionAvailabilityGlow.IsReady(target) &&
                (!Application.isPlaying || (!Undertow.UI.MenuController.BlocksGameplay && Time.timeScale>0));
            foreach(var overlay in overlays)
                if (overlay.halo != null) overlay.halo.enabled=ready && overlay.source != null &&
                    overlay.source.enabled && overlay.source.gameObject.activeInHierarchy;
        }
        private void OnDisable() => Release();
        private static void ReleaseMaterial(Material material)
        {
            if(material==null) return;
            if(Application.isPlaying) Destroy(material); else DestroyImmediate(material);
        }
        private void Release()
        {
            foreach(var overlay in overlays)
                if(overlay.halo != null)
                {
                    if(Application.isPlaying) Destroy(overlay.halo.gameObject);
                    else DestroyImmediate(overlay.halo.gameObject);
                }
            overlays.Clear();
            ReleaseMaterial(silhouetteMask); silhouetteMask=null;
            ReleaseMaterial(silhouetteOutline); silhouetteOutline=null;
        }
    }
}
