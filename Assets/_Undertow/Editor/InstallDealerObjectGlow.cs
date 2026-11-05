using System;
using System.Linq;
using Undertow.Interaction;
using Undertow.Presentation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Undertow.EditorTools
{
    public static class InstallDealerObjectGlow
    {
        [MenuItem("Undertow/Lighting/Inspect dealer glow %#&i")]
        public static void Inspect()
        {
            var dealer=UnityEngine.Object.FindObjectsByType<InteractionTarget>(FindObjectsInactive.Include,FindObjectsSortMode.None).Single(t=>t.stableId=="street.dealer");
            var glow=dealer.GetComponent<InteractionObjectGlow>();
            Debug.Log("DEALER_GLOW_STATUS play="+Application.isPlaying+" timeScale="+Time.timeScale+" menu="+Undertow.UI.MenuController.BlocksGameplay+" ready="+InteractionAvailabilityGlow.IsReady(dealer)+" component="+(glow!=null && glow.isActiveAndEnabled)+" renderers="+string.Join(";",dealer.GetComponentsInChildren<Renderer>(true).Select(r=>r.name+":"+r.enabled+":"+r.bounds.size+":"+r.transform.lossyScale)));
        }
        [MenuItem("Undertow/Lighting/Attach glow directly to dealer %#&d")]
        public static void Install()
        {
            var scene=EditorSceneManager.GetActiveScene();
            if(EditorApplication.isPlaying || scene.path!="Assets/_Undertow/Scenes/Game/Phases/Phase01_FirstUse.unity")
                throw new InvalidOperationException("Open Phase01 in Edit Mode.");
            var dealer=UnityEngine.Object.FindObjectsByType<InteractionTarget>(FindObjectsInactive.Include,FindObjectsSortMode.None)
                .Single(t=>t.gameObject.scene==scene && t.stableId=="street.dealer");
            var material=AssetDatabase.LoadAssetAtPath<Material>("Assets/_Undertow/Art/LightGuidance/InteractionHalo.mat");
            if(material==null || ShaderUtil.ShaderHasError(material.shader)) throw new InvalidOperationException("Halo material missing or invalid.");
            var glow=dealer.GetComponent<InteractionObjectGlow>();
            if(glow==null) glow=Undo.AddComponent<InteractionObjectGlow>(dealer.gameObject);
            Undo.RecordObject(glow,"Bind dealer halo");
            glow.target=dealer; glow.haloMaterial=material; glow.Rebuild();
            EditorUtility.SetDirty(glow);
            EditorSceneManager.MarkSceneDirty(scene);
            if(!EditorSceneManager.SaveScene(scene)) throw new InvalidOperationException("Phase01 save failed.");
            var renderers=dealer.GetComponentsInChildren<Renderer>(true).Where(r=>(r.gameObject.hideFlags&HideFlags.DontSave)==0).ToArray();
            if(renderers.Length>0)
            {
                var bounds=renderers[0].bounds;
                foreach(var renderer in renderers.Skip(1)) bounds.Encapsulate(renderer.bounds);
                SceneView.lastActiveSceneView?.Frame(bounds,false);
            }
            Selection.activeGameObject=null;
            Debug.Log("UNDERTOW_DEALER_OBJECT_GLOW_ATTACHED sources="+renderers.Length+" ready="+InteractionAvailabilityGlow.IsReady(dealer));
        }
    }
}
