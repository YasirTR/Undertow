using System;
using System.Linq;
using Undertow.Presentation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Undertow.EditorTools
{
    public static class InstallInteractionAvailabilityGlow
    {
        [MenuItem("Undertow/Lighting/Enable Phase01 interaction glow %#&g")]
        public static void Install()
        {
            var scene=EditorSceneManager.GetActiveScene();
            if (scene.path != "Assets/_Undertow/Scenes/Game/Phases/Phase01_FirstUse.unity" || EditorApplication.isPlaying)
                throw new InvalidOperationException("Open Phase01 in Edit Mode to install object glow.");
            var shader=Shader.Find("Undertow/InteractionHalo");
            if (shader == null || !shader.isSupported || ShaderUtil.ShaderHasError(shader))
                throw new InvalidOperationException("Interaction halo shader is not ready.");
            const string path="Assets/_Undertow/Art/LightGuidance/InteractionHalo.mat";
            var material=AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                material=new Material(shader) { name="InteractionHalo" };
                AssetDatabase.CreateAsset(material,path);
            }
            var existing=UnityEngine.Object.FindObjectsByType<InteractionAvailabilityGlow>(FindObjectsInactive.Include,FindObjectsSortMode.None)
                .Where(c=>c.gameObject.scene==scene).ToArray();
            if (existing.Length>1) throw new InvalidOperationException("Multiple object glow managers found.");
            InteractionAvailabilityGlow controller;
            if (existing.Length==0)
            {
                var root=new GameObject("Phase01_InteractionGlow");
                Undo.RegisterCreatedObjectUndo(root,"Add conditional interaction glow");
                controller=root.AddComponent<InteractionAvailabilityGlow>();
            }
            else controller=existing[0];
            Undo.RecordObject(controller,"Set interaction halo material");
            var serialized=new SerializedObject(controller);
            serialized.FindProperty("haloMaterial").objectReferenceValue=material;
            serialized.ApplyModifiedProperties();
            EditorSceneManager.MarkSceneDirty(scene);
            if (!EditorSceneManager.SaveScene(scene)) throw new InvalidOperationException("Phase01 save failed.");
            AssetDatabase.SaveAssets();
            Selection.activeGameObject=controller.gameObject;
            Debug.Log("UNDERTOW_INTERACTION_GLOW_INSTALLED scene="+scene.path);
        }
    }
}
