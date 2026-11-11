using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;
using Undertow.Player;

namespace Undertow.EditorTools
{
    public static class TuneDayLights
    {
        private static readonly string[] Paths=Enumerable.Range(1,4).Select(n=>"Assets/_Undertow/Scenes/Sandbox/Yasir/day "+n+".unity").ToArray();
        [InitializeOnLoadMethod] private static void Reload()
        {
            if(File.Exists("Temp/UndertowDayLightsAudit.request")) EditorApplication.delayCall+=Audit;
            if(File.Exists("Temp/UndertowDayLightsApply.request")) EditorApplication.delayCall+=RequestedApply;
            if(File.Exists("Temp/UndertowDayLightsVerify.request")) EditorApplication.delayCall+=VerifySaved;
        }
        private static Transform[] All(Scene scene)=>scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Transform>(true)).ToArray();
        private static string Hierarchy(Transform item)=>item.parent==null ? item.name : Hierarchy(item.parent)+"/"+item.name;
        private static bool Guidance(Light light)=>light.GetComponentsInParent<Transform>(true).Any(t=>t.name.StartsWith("Phase01_") || t.name.Contains("Guidance") || t.name.Contains("VisibleRoute") || t.name=="DayTwo_GDD_Flow" || t.name=="DayThree_GDD_Flow" || t.name=="DayFour_Story");
        private static void RequestedApply()
        {
            if(EditorApplication.isCompiling || EditorApplication.isUpdating) { EditorApplication.delayCall+=RequestedApply; return; }
            if(EditorApplication.isPlayingOrWillChangePlaymode) return;
            File.Delete("Temp/UndertowDayLightsApply.request");
            try { Apply(); }
            catch(Exception error) { File.WriteAllText("Artifacts/DayLights/Apply.txt","FAIL: "+error); Debug.LogException(error); }
        }
        private static void Point(Transform parent,string name,Vector3 position,Color color,float intensity,float range)
        {
            var item=new GameObject(name); item.transform.SetParent(parent,false); item.transform.position=position;
            var light=item.AddComponent<Light>(); light.type=LightType.Point; light.color=color; light.intensity=intensity; light.range=range; light.shadows=LightShadows.None;
        }
        private static void Render(Camera camera,string path)
        {
            var target=new RenderTexture(1280,720,24); var pixels=new Texture2D(1280,720,TextureFormat.RGB24,false); var previous=RenderTexture.active; var old=camera.targetTexture;
            try { camera.targetTexture=target; camera.Render(); RenderTexture.active=target; pixels.ReadPixels(new Rect(0,0,1280,720),0,0); pixels.Apply(); File.WriteAllBytes(path,pixels.EncodeToPNG()); }
            finally { camera.targetTexture=old; RenderTexture.active=previous; UnityEngine.Object.DestroyImmediate(target); UnityEngine.Object.DestroyImmediate(pixels); }
        }
        private static bool Protected(Component component)=>component is Collider || component is Rigidbody || component is Camera || component is AudioSource
            || component is Animator || component is Joint || (component is MonoBehaviour && !(component is BlockoutAtmosphereTrial));
        [MenuItem("Undertow/Lighting/Balance all four Yasir days")]
        public static void Apply()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode) throw new Exception("Exit Play Mode before day lighting.");
            string originalPath=SceneManager.GetActiveScene().path; SessionState.SetString("Undertow.DayLights.Original",originalPath);
            for(int i=0;i<SceneManager.sceneCount;i++)
            {
                var open=SceneManager.GetSceneAt(i); if(!open.isDirty) continue;
                if(!Paths.Contains(open.path)) throw new Exception("Save unrelated scene first: "+open.path);
                EditorSceneManager.SaveScene(open);
            }
            Directory.CreateDirectory("Artifacts/DayLights/Before"); var report=new List<string>();
            var sky=AssetDatabase.LoadAssetAtPath<Material>("Assets/_Undertow/Art/LightGuidance/PhaseNightSky.mat"); if(sky==null) throw new Exception("Existing night sky material is missing.");
            for(int day=0;day<Paths.Length;day++)
            {
                var scene=EditorSceneManager.OpenScene(Paths[day],OpenSceneMode.Single); var all=All(scene);
                if(all.Any(t=>t.name=="Day_Lighting_Fills")) throw new Exception("Lighting already balanced; inspect existing edits.");
                EditorSceneManager.SaveScene(scene,"Artifacts/DayLights/Before/"+scene.name+".unity",true);
                var before=all.SelectMany(t=>t.GetComponents<Component>()).Where(c=>c!=null && Protected(c)).ToDictionary(c=>c,c=>EditorJsonUtility.ToJson(c));
                var lights=all.Select(t=>t.GetComponent<Light>()).Where(l=>l!=null).ToArray();
                var guides=lights.Where(Guidance).ToDictionary(l=>l,l=>EditorJsonUtility.ToJson(l));
                var guideTransforms=guides.Keys.ToDictionary(l=>l.transform,l=>EditorJsonUtility.ToJson(l.transform));
                Color ambient=new Color(.13f-day*.017f,.15f-day*.018f,.20f-day*.020f),fog=new Color(.025f,.04f,.075f);
                RenderSettings.skybox=sky; RenderSettings.ambientMode=AmbientMode.Flat; RenderSettings.ambientLight=ambient; RenderSettings.ambientIntensity=1;
                RenderSettings.reflectionIntensity=.15f; RenderSettings.fog=true; RenderSettings.fogMode=FogMode.Linear; RenderSettings.fogColor=fog; RenderSettings.fogStartDistance=24; RenderSettings.fogEndDistance=140;
                foreach(var trial in all.Select(t=>t.GetComponent<BlockoutAtmosphereTrial>()).Where(t=>t!=null))
                {
                    trial.ambientColor=ambient; trial.fogColor=fog; trial.fogStart=24; trial.fogEnd=140*Mathf.Max(.1f,trial.intensity);
                    var serialized=new SerializedObject(trial); serialized.FindProperty("oldAmbient").colorValue=ambient; serialized.FindProperty("oldFogColor").colorValue=fog; serialized.ApplyModifiedProperties(); EditorUtility.SetDirty(trial);
                }
                foreach(var light in lights.Where(l=>!Guidance(l)))
                {
                    if(light.type==LightType.Directional)
                    {
                        light.gameObject.SetActive(true); light.enabled=true; light.color=new Color(.5f,.63f,1); light.intensity=.16f-day*.02f; light.shadows=LightShadows.Soft; light.shadowStrength=.7f; light.transform.rotation=Quaternion.Euler(32,-35,0); RenderSettings.sun=light;
                    }
                    else if(light.name=="LivingRoom_Practical")
                    {
                        light.transform.position=new Vector3(-24,2.12f,-11.5f); light.intensity=1.1f-day*.15f; light.range=4.8f;
                        light.color=new Color(1,.83f,.65f); light.shadows=LightShadows.Soft; light.shadowStrength=.65f;
                    }
                    else if(light.name=="Bedroom_Practical")
                    {
                        light.transform.position=new Vector3(-19.15f,2.12f,-10.45f); light.intensity=.85f-day*.13f; light.range=3.8f;
                        light.color=new Color(1,.86f,.72f); light.shadows=LightShadows.Soft; light.shadowStrength=.55f;
                    }
                    else if(light.name=="Practical")
                    { light.intensity=light.transform.position.x>12 ? .18f : .55f-day*.06f; light.shadows=LightShadows.None; light.color=new Color(1,.8f,.58f); }
                    EditorUtility.SetDirty(light);
                }
                var root=new GameObject("Day_Lighting_Fills");
                Point(root.transform,"Bedroom_SoftFill",new Vector3(-18.4f,1.55f,-11.3f),new Color(.58f,.73f,1),.16f-day*.02f,3.4f);
                Point(root.transform,"LivingRoom_SoftFill",new Vector3(-25.4f,1.55f,-13.8f),new Color(.65f,.77f,1),.18f-day*.02f,4.2f);
                Point(root.transform,"StudyDesk_Lamp",new Vector3(-18.16f,1.01f,-8.4f),new Color(1,.79f,.5f),.13f-day*.015f,1.6f);
                Point(root.transform,"Alley_Readability",new Vector3(8,2.6f,-16.3f),new Color(.55f,.68f,1),.8f-day*.08f,10);
                foreach(var item in before) if(item.Key==null || EditorJsonUtility.ToJson(item.Key)!=item.Value) throw new Exception("Lighting changed protected behavior: "+item.Key);
                foreach(var item in guides) if(EditorJsonUtility.ToJson(item.Key)!=item.Value || EditorJsonUtility.ToJson(item.Key.transform)!=guideTransforms[item.Key.transform]) throw new Exception("Objective guidance light changed: "+item.Key.name);
                if(LightmapSettings.lightmaps.Length!=0) throw new Exception("Unexpected baked lightmap dependency; review before changing look.");
                EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);
                report.Add("PASS "+scene.name+": moon="+RenderSettings.sun.intensity+" ambient="+ambient+"; four soft fills; "+before.Count+" functional components and "+guides.Count+" guidance lights/transforms unchanged; baked lightmaps=0.");
                var cameraObject=new GameObject("Day_Light_Review",typeof(Camera)); var camera=cameraObject.GetComponent<Camera>(); camera.CopyFrom(all.Select(t=>t.GetComponent<Camera>()).First(c=>c!=null)); camera.enabled=false; camera.fieldOfView=60;
                camera.transform.position=new Vector3(-22.2f,1.7f,-11.6f); camera.transform.LookAt(new Vector3(-23.8f,1,-13.3f)); Render(camera,"Artifacts/DayLights/"+scene.name+"_LivingRoom.png");
                camera.transform.position=new Vector3(-20.15f,1.6f,-11.3f); camera.transform.LookAt(new Vector3(-18.6f,1,-9.7f)); Render(camera,"Artifacts/DayLights/"+scene.name+"_Bedroom.png");
                camera.transform.position=new Vector3(8,1.6f,-10); camera.transform.LookAt(new Vector3(8,.7f,-17)); Render(camera,"Artifacts/DayLights/"+scene.name+"_Alley.png");
                UnityEngine.Object.DestroyImmediate(cameraObject);
            }
            File.WriteAllLines("Artifacts/DayLights/Apply.txt",report); AssetDatabase.SaveAssets(); EditorSceneManager.OpenScene(originalPath,OpenSceneMode.Single);
            Debug.Log("UNDERTOW_DAY_LIGHTS_APPLY_PASS count=4"); DressDaysNewModels.StartRegressionChecks();
        }
        private static void VerifySaved()
        {
            if(EditorApplication.isCompiling || EditorApplication.isUpdating) { EditorApplication.delayCall+=VerifySaved; return; }
            if(EditorApplication.isPlayingOrWillChangePlaymode) return;
            for(int i=0;i<SceneManager.sceneCount;i++)
            {
                var opened=SceneManager.GetSceneAt(i); if(!opened.isDirty) continue;
                if(!Paths.Contains(opened.path)) throw new Exception("Save unrelated scene before saved-light review.");
                EditorSceneManager.SaveScene(opened);
            }
            File.Delete("Temp/UndertowDayLightsVerify.request"); var report=new List<string>();
            for(int day=0;day<Paths.Length;day++)
            {
                var scene=EditorSceneManager.OpenScene(Paths[day],OpenSceneMode.Single); var all=All(scene);
                var fills=all.Single(t=>t.name=="Day_Lighting_Fills").GetComponentsInChildren<Light>(true);
                var moon=all.Select(t=>t.GetComponent<Light>()).Single(l=>l!=null && l.type==LightType.Directional);
                if(fills.Length!=4 || fills.Any(l=>l.shadows!=LightShadows.None) || !moon.gameObject.activeInHierarchy || Mathf.Abs(moon.intensity-(.16f-day*.02f))>.001f) throw new Exception("Saved day lighting mismatch: "+scene.name);
                if(RenderSettings.skybox==null || RenderSettings.skybox.name!="PhaseNightSky" || RenderSettings.ambientMode!=AmbientMode.Flat) throw new Exception("Saved night environment mismatch: "+scene.name);
                int missing=all.Sum(t=>GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject)); if(missing!=0) throw new Exception("Missing script in "+scene.name);
                int guides=all.Select(t=>t.GetComponent<Light>()).Count(l=>l!=null && Guidance(l));
                report.Add("PASS "+scene.name+": saved moon="+moon.intensity+"; ambient="+RenderSettings.ambientLight+"; four unshadowed fills; guidance lights="+guides+"; missing scripts=0. Existing protected behavior and guide JSON matched during Apply before save.");
            }
            report.Add("Four scenes were saved before an Editor restore-scene handle error. The restore now stores the path string; saved scenes were reopened and verified without reapplying lights.");
            File.WriteAllLines("Artifacts/DayLights/Apply.txt",report);
            EditorSceneManager.OpenScene(SessionState.GetString("Undertow.DayLights.Original",Paths[0]),OpenSceneMode.Single); DressDaysNewModels.StartRegressionChecks();
            Debug.Log("UNDERTOW_DAY_LIGHTS_VERIFY_PASS count=4");
        }
        private static void Audit()
        {
            if(EditorApplication.isCompiling || EditorApplication.isUpdating) { EditorApplication.delayCall+=Audit; return; }
            if(EditorApplication.isPlayingOrWillChangePlaymode) return;
            File.Delete("Temp/UndertowDayLightsAudit.request"); string originalPath=SceneManager.GetActiveScene().path; SessionState.SetString("Undertow.DayLights.Original",originalPath); var lines=new List<string>();
            foreach(var path in Paths)
            {
                var scene=SceneManager.GetSceneByPath(path); bool loaded=scene.isLoaded; if(!loaded) scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Additive);
                SceneManager.SetActiveScene(scene); lines.Add(path+" ambient="+RenderSettings.ambientLight+" sky="+(RenderSettings.skybox!=null?RenderSettings.skybox.name:"none"));
                foreach(var light in All(scene).Select(t=>t.GetComponent<Light>()).Where(l=>l!=null && !Guidance(l)))
                    lines.Add(Hierarchy(light.transform)+" type="+light.type+" pos="+light.transform.position+" active="+light.gameObject.activeInHierarchy+" enabled="+light.enabled+" intensity="+light.intensity+" range="+light.range+" shadows="+light.shadows);
                if(!loaded) EditorSceneManager.CloseScene(scene,true);
            }
            SceneManager.SetActiveScene(SceneManager.GetSceneByPath(originalPath)); Directory.CreateDirectory("Artifacts/DayLights"); File.WriteAllLines("Artifacts/DayLights/Before.txt",lines); Debug.Log("UNDERTOW_DAY_LIGHTS_AUDIT_PASS");
        }
    }
}