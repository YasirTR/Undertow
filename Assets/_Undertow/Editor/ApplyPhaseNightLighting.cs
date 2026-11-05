using System;
using System.IO;
using System.Linq;
using Undertow.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace Undertow.EditorTools
{
    public static class ApplyPhaseNightLighting
    {
        private static readonly string[] ScenePaths={
            "Assets/_Undertow/Scenes/Game/Phases/Phase01_FirstUse.unity",
            "Assets/_Undertow/Scenes/Game/Phases/Phase02_Withdrawal.unity",
            "Assets/_Undertow/Scenes/Game/Phases/Phase03_Search.unity",
            "Assets/_Undertow/Scenes/Game/Phases/Phase04_AskForHelp.unity"
        };
        private const string RequestPath="Temp/UndertowPhaseNight.request";
        [InitializeOnLoadMethod]
        private static void OnReload()
        {
            if(File.Exists(RequestPath)) EditorApplication.delayCall+=ApplyRequested;
        }
        private static void ApplyRequested()
        {
            if(EditorApplication.isCompiling || EditorApplication.isUpdating)
            { EditorApplication.delayCall+=ApplyRequested; return; }
            if(!File.Exists(RequestPath)) return;
            File.Delete(RequestPath);
            try { ApplyAll(); }
            catch(Exception error)
            {
                Directory.CreateDirectory("Artifacts");
                File.AppendAllText("Artifacts/PhaseNightLighting-result.txt","FAILED: "+error);
                Debug.LogException(error);
            }
        }
        [MenuItem("Undertow/Lighting/Apply night lighting to all four phases %#&n")]
        public static void ApplyAll()
        {
            var original=EditorSceneManager.GetActiveScene();
            if(EditorApplication.isPlaying || !ScenePaths.Contains(original.path))
                throw new InvalidOperationException("Open a phase scene in Edit Mode before applying night lighting.");
            // Save only authorized phase scenes. Existing non-phase scenes remain loaded and untouched.
            for(int i=0;i<SceneManager.sceneCount;i++)
            {
                var open=SceneManager.GetSceneAt(i);
                if(open.isDirty && ScenePaths.Contains(open.path) && !EditorSceneManager.SaveScene(open))
                    throw new InvalidOperationException("Could not preserve existing phase changes: "+open.path);
            }
            try
            {
                foreach(var path in ScenePaths.Where(path=>path!=original.path))
                {
                    var scene=SceneManager.GetSceneByPath(path);
                    bool temporary=!scene.isLoaded;
                    if(temporary) scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Additive);
                    try
                    {
                        SceneManager.SetActiveScene(scene);
                        Apply();
                    }
                    finally
                    {
                        if(temporary) EditorSceneManager.CloseScene(scene,true);
                    }
                }
            }
            finally
            {
                SceneManager.SetActiveScene(original);
                Apply();
            }
            File.AppendAllText("Artifacts/PhaseNightLighting-result.txt","\nALL_FOUR_PHASES_SAVED original="+original.path);
            Debug.Log("UNDERTOW_ALL_PHASES_NIGHT_LIGHTING_APPLIED count=4");
        }
        [MenuItem("Undertow/Lighting/Apply night lighting to current phase")]
        public static void Apply()
        {
            var scene=EditorSceneManager.GetActiveScene();
            if(!ScenePaths.Contains(scene.path) || EditorApplication.isPlaying)
                throw new InvalidOperationException("Open a phase scene in Edit Mode; night lighting was not applied.");
            var shader=Shader.Find("Undertow/NightSky");
            if(shader==null || !shader.isSupported || ShaderUtil.ShaderHasError(shader))
                throw new InvalidOperationException("Night sky shader is not ready.");
            const string path="Assets/_Undertow/Art/LightGuidance/PhaseNightSky.mat";
            var sky=AssetDatabase.LoadAssetAtPath<Material>(path);
            if(sky==null) { sky=new Material(shader) { name="PhaseNightSky" }; AssetDatabase.CreateAsset(sky,path); }
            var ambient=new Color(.045f,.065f,.115f);
            var fog=new Color(.025f,.04f,.075f);
            RenderSettings.skybox=sky;
            RenderSettings.ambientMode=AmbientMode.Flat;
            RenderSettings.ambientLight=ambient;
            RenderSettings.ambientIntensity=1;
            RenderSettings.reflectionIntensity=.18f;
            RenderSettings.fog=true; RenderSettings.fogMode=FogMode.Linear;
            RenderSettings.fogColor=fog; RenderSettings.fogStartDistance=24; RenderSettings.fogEndDistance=140;
            var suns=UnityEngine.Object.FindObjectsByType<Light>(FindObjectsInactive.Include,FindObjectsSortMode.None)
                .Where(light=>light.gameObject.scene==scene && light.type==LightType.Directional).ToArray();
            foreach(var sun in suns)
            {
                Undo.RecordObject(sun,"Reduce daylight to moonlight");
                Undo.RecordObject(sun.transform,"Set moonlight angle");
                sun.color=new Color(.46f,.61f,1f); sun.intensity=.18f;
                sun.shadows=LightShadows.Soft; sun.shadowStrength=.75f;
                sun.transform.rotation=Quaternion.Euler(32,-35,0);
            }
            if(suns.Length>0) RenderSettings.sun=suns[0];
            // Keep the existing atmosphere/Volume and practical lamps active. Their cached day
            // colors must also become night colors, otherwise ExecuteAlways restores daylight.
            var trials=UnityEngine.Object.FindObjectsByType<BlockoutAtmosphereTrial>(FindObjectsInactive.Include,FindObjectsSortMode.None)
                .Where(trial=>trial.gameObject.scene==scene).ToArray();
            foreach(var trial in trials)
            {
                Undo.RecordObject(trial,"Use night atmosphere colors");
                trial.ambientColor=ambient; trial.fogColor=fog; trial.fogStart=24;
                trial.fogEnd=140*Mathf.Max(.1f,trial.intensity);
                var data=new SerializedObject(trial);
                data.FindProperty("oldAmbient").colorValue=ambient;
                data.FindProperty("oldFogColor").colorValue=fog;
                data.ApplyModifiedProperties(); EditorUtility.SetDirty(trial);
            }
            EditorSceneManager.MarkSceneDirty(scene);
            if(!EditorSceneManager.SaveScene(scene)) throw new InvalidOperationException("Phase save failed.");
            AssetDatabase.SaveAssets();
            SceneView.RepaintAll();
            Directory.CreateDirectory("Artifacts");
            File.AppendAllText("Artifacts/PhaseNightLighting-result.txt",
                "\nPASS: "+scene.name+" night settings saved. Directional lights="+suns.Length+"; atmosphere components="+trials.Length+
                "; ambient="+RenderSettings.ambientLight+"; sky="+sky.name+"; baked lightmaps="+LightmapSettings.lightmaps.Length+
                ". Interior/practical lights and light guidance parameters were not changed.");
            Debug.Log("UNDERTOW_PHASE_NIGHT_LIGHTING_APPLIED scene="+scene.name+" sunCount="+suns.Length);
        }
    }
}
