using System.Collections.Generic;
using Undertow.Interaction;
using UnityEngine;
using UnityEngine.Rendering;

namespace Undertow.Presentation
{
    /// <summary>Displays a warm silhouette while existing interaction conditions allow using an object.</summary>
    public sealed class InteractionAvailabilityGlow : MonoBehaviour
    {
        [SerializeField] private Material haloMaterial;
        private MaterialPropertyBlock outerHalo;
        private MaterialPropertyBlock doorInnerHalo, doorOuterHalo;
        private readonly List<Entry> entries = new List<Entry>();
        private sealed class Source
        {
            public Renderer renderer;
            public Mesh mesh;
            public SkinnedMeshRenderer skin;
            public bool ownsMesh;
        }
        private sealed class Entry
        {
            public InteractionTarget target;
            public Collider[] colliders;
            public readonly List<Source> sources = new List<Source>();
        }

        public static bool IsReady(InteractionTarget target)
        {
            return target != null && target.isActiveAndEnabled && target.available && !target.Collected
                && !target.IsMoving && (!target.locked || target.CanToggleLock)
                && (target.requiredContainer == null || target.requiredContainer.IsOpen);
        }

        private void OnEnable()
        {
            if (haloMaterial != null)
            {
                outerHalo = new MaterialPropertyBlock();
                var color = haloMaterial.GetColor("_Color"); color.a *= .2f;
                outerHalo.SetColor("_Color", color);
                outerHalo.SetFloat("_Width", haloMaterial.GetFloat("_Width") * 2.6f);
                var doorColor=haloMaterial.GetColor("_Color");
                doorColor.r*=2.2f; doorColor.g*=2.2f; doorColor.b*=2.2f;
                doorInnerHalo=new MaterialPropertyBlock(); doorInnerHalo.SetColor("_Color",doorColor);
                doorInnerHalo.SetFloat("_Width",haloMaterial.GetFloat("_Width")*1.4f);
                doorColor.a*=.35f;
                doorOuterHalo=new MaterialPropertyBlock(); doorOuterHalo.SetColor("_Color",doorColor);
                doorOuterHalo.SetFloat("_Width",haloMaterial.GetFloat("_Width")*1.4f*2.6f);
            }
            foreach (var target in FindObjectsByType<InteractionTarget>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (target.gameObject.scene != gameObject.scene || target.GetComponent<InteractionObjectGlow>() != null) continue;
                var entry = new Entry { target = target, colliders = target.GetComponentsInChildren<Collider>(true) };
                foreach (var renderer in target.GetComponentsInChildren<Renderer>(true))
                {
                    // Nested interaction roots own their own visual feedback.
                    if (renderer.GetComponentInParent<InteractionTarget>() != target) continue;
                    if (renderer is SkinnedMeshRenderer skin && skin.sharedMesh != null)
                    {
                        entry.sources.Add(new Source { renderer=skin, skin=skin, ownsMesh=true,
                            mesh=new Mesh { name="Transient interaction halo", hideFlags=HideFlags.DontSave } });
                    }
                    else if (renderer is MeshRenderer)
                    {
                        var filter = renderer.GetComponent<MeshFilter>();
                        if (filter != null && filter.sharedMesh != null)
                            entry.sources.Add(new Source { renderer=renderer, mesh=filter.sharedMesh });
                    }
                }
                entries.Add(entry);
            }
        }

        private void LateUpdate()
        {
            if (haloMaterial == null || Undertow.UI.MenuController.BlocksGameplay || Time.timeScale == 0f) return;
            foreach (var entry in entries)
            {
                if (!IsReady(entry.target) || entry.target.GetComponent<InteractionObjectGlow>() != null) continue;
                bool detectable = false;
                foreach (var collider in entry.colliders)
                    if (collider != null && collider.enabled && !collider.isTrigger && collider.gameObject.activeInHierarchy)
                    { detectable=true; break; }
                if (!detectable) continue;
                foreach (var source in entry.sources)
                {
                    var renderer = source.renderer;
                    if (renderer == null || !renderer.enabled || !renderer.gameObject.activeInHierarchy || !renderer.isVisible) continue;
                    if (source.skin != null) source.skin.BakeMesh(source.mesh);
                    for (int submesh=0; submesh<source.mesh.subMeshCount; submesh++)
                    {
                        Graphics.DrawMesh(source.mesh, renderer.localToWorldMatrix, haloMaterial, renderer.gameObject.layer,
                            null, submesh, entry.target.kind==InteractionKind.Door ? doorOuterHalo : outerHalo, ShadowCastingMode.Off, false);
                        Graphics.DrawMesh(source.mesh, renderer.localToWorldMatrix, haloMaterial, renderer.gameObject.layer,
                            null, submesh, entry.target.kind==InteractionKind.Door ? doorInnerHalo : null, ShadowCastingMode.Off, false);
                    }
                }
            }
        }

        private void OnDisable()
        {
            foreach (var entry in entries)
                foreach (var source in entry.sources)
                    if (source.ownsMesh && source.mesh != null) Destroy(source.mesh);
            entries.Clear();
        }
    }
}
