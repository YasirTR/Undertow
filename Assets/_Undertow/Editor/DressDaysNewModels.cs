using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Undertow.Interaction;

namespace Undertow.EditorTools
{
    public static class DressDaysNewModels
    {
        private const string ModelRoot="Assets/_Undertow/Models/YENİ ek objeler";
        private const string MatRoot="Assets/_Undertow/Art/DayModels";
        private const string ReviewPath="Assets/_Undertow/Art/Incoming/DayModels/ModelsReview.unity";
        private static readonly string[] Keys={"Industrial_Glow","Back_Alley_Debris","Cardboard_Box_1105165025","Discarded_Cardboard","Forgotten_Rest","Open_Cardboard","Stacked_Cardboard","Turkish_Breakfast","Weathered_Cargo"};
        public static readonly string[] Scenes=new[]{"day 1","day 2","day 3","day 4","day 4 - EmptyChair","day 4 - Hospital"}.Select(n=>"Assets/_Undertow/Scenes/Sandbox/Yasir/"+n+".unity").ToArray();
        [InitializeOnLoadMethod] private static void Reload()
        {
            if(File.Exists("Temp/UndertowDayModelsAudit.request")) EditorApplication.delayCall+=Audit;
            if(File.Exists("Temp/UndertowDayModelsApply.request")) EditorApplication.delayCall+=RequestedApply;
            if(File.Exists("Temp/UndertowDayModelsFinalReview.request")) EditorApplication.delayCall+=FinalReview;
            EditorApplication.playModeStateChanged+=state=>
            { if(state==PlayModeStateChange.EnteredEditMode && SessionState.GetInt("Undertow.DayModels.Next",0)>0) EditorApplication.delayCall+=RunNextTest; };
        }
        private static Transform[] All(Scene scene)=>scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Transform>(true)).ToArray();
        private static void Folder(string path)
        { if(AssetDatabase.IsValidFolder(path)) return; string parent=path.Substring(0,path.LastIndexOf('/')); Folder(parent); AssetDatabase.CreateFolder(parent,path.Substring(parent.Length+1)); }
        private static string ModelPath(string key)=>AssetDatabase.FindAssets("t:Model",new[]{ModelRoot}).Select(AssetDatabase.GUIDToAssetPath).Single(p=>p.EndsWith(".fbx",StringComparison.OrdinalIgnoreCase) && p.Contains(key));
        private static Bounds BoundsOf(GameObject item)
        { var renderers=item.GetComponentsInChildren<Renderer>(true); if(renderers.Length==0) throw new Exception("No renderer: "+item.name); var bounds=renderers[0].bounds; foreach(var renderer in renderers.Skip(1)) bounds.Encapsulate(renderer.bounds); return bounds; }
        private static Material GetMaterial(string key)
        {
            Folder(MatRoot); string path=MatRoot+"/"+key+".mat"; var material=AssetDatabase.LoadAssetAtPath<Material>(path); if(material!=null) return material;
            string model=ModelPath(key), texture=Path.ChangeExtension(model,".png").Replace('\\','/');
            var image=AssetDatabase.LoadAssetAtPath<Texture2D>(texture); if(image==null) throw new Exception("Base texture missing: "+texture);
            material=new Material(Shader.Find("Universal Render Pipeline/Lit")); material.SetTexture("_BaseMap",image); material.SetFloat("_Smoothness",.25f); AssetDatabase.CreateAsset(material,path); return material;
        }
        private static GameObject Spawn(string key,Transform parent,Vector3 bottom,Vector3 size,float yaw=0)
        {
            var asset=AssetDatabase.LoadAssetAtPath<GameObject>(ModelPath(key));
            var instance=(GameObject)PrefabUtility.InstantiatePrefab(asset,parent); instance.name="NewModel_"+key; instance.transform.rotation=Quaternion.AngleAxis(yaw,Vector3.up)*Quaternion.Euler(270,0,0);
            foreach(var component in instance.GetComponentsInChildren<MonoBehaviour>(true)) if(component!=null) throw new Exception("Unexpected script in model: "+key);
            foreach(var collider in instance.GetComponentsInChildren<Collider>(true)) collider.enabled=false;
            foreach(var animator in instance.GetComponentsInChildren<Animator>(true)) animator.enabled=false;
            var material=GetMaterial(key); foreach(var renderer in instance.GetComponentsInChildren<Renderer>(true)) renderer.sharedMaterials=Enumerable.Repeat(material,Mathf.Max(1,renderer.sharedMaterials.Length)).ToArray();
            var bounds=BoundsOf(instance); float factor=Mathf.Min(size.x/Mathf.Max(.001f,bounds.size.x),size.y/Mathf.Max(.001f,bounds.size.y),size.z/Mathf.Max(.001f,bounds.size.z));
            instance.transform.localScale*=factor; bounds=BoundsOf(instance);
            instance.transform.position+=new Vector3(bottom.x-bounds.center.x,bottom.y-bounds.min.y,bottom.z-bounds.center.z); return instance;
        }
        private static void Render(Camera camera,string path)
        {
            var target=new RenderTexture(1000,750,24); var pixels=new Texture2D(1000,750,TextureFormat.RGB24,false); var previous=RenderTexture.active; var old=camera.targetTexture;
            try { camera.targetTexture=target; camera.Render(); RenderTexture.active=target; pixels.ReadPixels(new Rect(0,0,1000,750),0,0); pixels.Apply(); File.WriteAllBytes(path,pixels.EncodeToPNG()); }
            finally { camera.targetTexture=old; RenderTexture.active=previous; UnityEngine.Object.DestroyImmediate(target); UnityEngine.Object.DestroyImmediate(pixels); }
        }
        private static void RequestedApply()
        {
            if(EditorApplication.isCompiling || EditorApplication.isUpdating) { EditorApplication.delayCall+=RequestedApply; return; }
            if(EditorApplication.isPlayingOrWillChangePlaymode) return;
            File.Delete("Temp/UndertowDayModelsApply.request");
            try { Apply(); }
            catch(Exception error) { File.WriteAllText("Artifacts/DayModels/Apply.txt","FAIL: "+error); Debug.LogException(error); }
        }
        private static bool Functional(Component c)=>c is MonoBehaviour || c is Collider || c is Rigidbody || c is Joint || c is Light || c is Camera || c is AudioSource || c is Animator;
        private static Dictionary<Component,string> Snapshot(Scene scene)=>All(scene).SelectMany(t=>t.GetComponents<Component>()).Where(c=>c!=null && Functional(c)).ToDictionary(c=>c,c=>EditorJsonUtility.ToJson(c));
        private static Transform Named(Scene scene,string name)=>All(scene).Single(t=>t.name==name);
        private static void HideRenderers(Transform item)
        { foreach(var renderer in item.GetComponentsInChildren<Renderer>(true)) renderer.enabled=false; }
        [MenuItem("Undertow/Models/Add reviewed new models to all days")]
        public static void Apply()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode) throw new Exception("Exit Play Mode before model placement.");
            var original=SceneManager.GetActiveScene(); SessionState.SetString("Undertow.DayModels.Original",original.path);
            for(int i=0;i<SceneManager.sceneCount;i++)
            {
                var opened=SceneManager.GetSceneAt(i);
                if(opened.isDirty)
                { if(!Scenes.Contains(opened.path)) throw new Exception("Save unrelated scene first: "+opened.path); EditorSceneManager.SaveScene(opened); }
            }
            Directory.CreateDirectory("Artifacts/DayModels/Before"); var report=new List<string>();
            foreach(var path in Scenes)
            {
                var scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Single); var all=All(scene);
                if(all.Any(t=>t.name=="New_Day_Models")) throw new Exception("New models already exist in "+path+"; preserve edits and inspect before reapplying.");
                EditorSceneManager.SaveScene(scene,"Artifacts/DayModels/Before/"+Path.GetFileName(path),true);
                var before=Snapshot(scene); var root=new GameObject("New_Day_Models"); Undo.RegisterCreatedObjectUndo(root,"Place reviewed day models");
                var street=new GameObject("Alley_Decor"); street.transform.SetParent(root.transform,false);
                var placed=new List<GameObject>();
                placed.Add(Spawn("Stacked_Cardboard",street.transform,new Vector3(10.55f,.01f,-12),new Vector3(.8f,1.05f,.8f),12));
                placed.Add(Spawn("Weathered_Cargo",street.transform,new Vector3(10.6f,.01f,-16.9f),new Vector3(.65f,.6f,.75f),-8));
                placed.Add(Spawn("Open_Cardboard",street.transform,new Vector3(5.45f,.01f,-12.5f),new Vector3(.62f,.38f,.62f),15));
                placed.Add(Spawn("Cardboard_Box_1105165025",street.transform,new Vector3(5.45f,.01f,-15.5f),new Vector3(.45f,.65f,.45f),-15));
                placed.Add(Spawn("Back_Alley_Debris",street.transform,new Vector3(10.4f,.012f,-18.4f),new Vector3(1,.2f,.8f),80));
                placed.Add(Spawn("Discarded_Cardboard",street.transform,new Vector3(5.45f,.012f,-17.8f),new Vector3(.9f,.08f,.7f),20));
                placed.Add(Spawn("Forgotten_Rest",street.transform,new Vector3(5.75f,.015f,-20.2f),new Vector3(1.35f,.12f,1),5));
                var deskLamp=Named(scene,"Dressed_DeskLight"); var oldLamp=BoundsOf(deskLamp.gameObject); HideRenderers(deskLamp);
                var lamp=Spawn("Industrial_Glow",root.transform,new Vector3(oldLamp.center.x,oldLamp.min.y,oldLamp.center.z),new Vector3(.3f,.36f,.24f),125);
                placed.Add(lamp);
                var table=Named(scene,"BreakfastTable"); var tabletop=BoundsOf(Named(scene,"Dressed_DiningTable").gameObject).max.y;
                foreach(var item in all.Where(t=>t.name.StartsWith("Breakfast_Plate") || t.name.StartsWith("Breakfast_Cup") || t.name.StartsWith("Breakfast_Bread_") || t.name=="Dressed_CigarettePack" || t.name=="Dressed_Vase")) HideRenderers(item);
                var breakfast=Spawn("Turkish_Breakfast",root.transform,new Vector3(table.position.x,tabletop+.008f,table.position.z),new Vector3(1.2f,.34f,.72f),90); placed.Add(breakfast);
                var fixture=Named(scene,"LivingRoom_Practical_Fixture");
                foreach(Transform child in fixture.Cast<Transform>().ToArray())
                {
                    if(child.name.Contains("Missing Prefab"))
                    {
                        if(child.GetComponentsInChildren<Component>(true).Any(c=>c!=null && Functional(c))) throw new Exception("Missing fixture visual has behavior components; inspect first.");
                        UnityEngine.Object.DestroyImmediate(child.gameObject);
                    }
                    else HideRenderers(child);
                }
                var ceilingSource=Named(scene,"Bedroom_Practical_Fixture").Find("lamba");
                if(ceilingSource==null) throw new Exception("Existing ceiling lamp visual missing.");
                var ceiling=UnityEngine.Object.Instantiate(ceilingSource.gameObject,fixture,true); ceiling.name="CeilingFixture_ExistingModel"; ceiling.SetActive(true);
                if(ceiling.GetComponentsInChildren<Component>(true).Any(c=>c!=null && Functional(c))) throw new Exception("Ceiling visual contains behavior; inspect first.");
                foreach(var renderer in ceiling.GetComponentsInChildren<Renderer>(true)) renderer.enabled=true;
                var cb=BoundsOf(ceiling); ceiling.transform.localScale*=.24f/Mathf.Max(.001f,cb.size.y); cb=BoundsOf(ceiling);
                ceiling.transform.position+=new Vector3(fixture.position.x-cb.center.x,fixture.position.y+.06f-cb.max.y,fixture.position.z-cb.center.z);
                foreach(var item in before)
                    if(item.Key==null || EditorJsonUtility.ToJson(item.Key)!=item.Value) throw new Exception("Existing functional component changed: "+(item.Key==null ? "destroyed" : item.Key.name+"/"+item.Key.GetType().Name));
                foreach(var item in placed)
                {
                    var bounds=BoundsOf(item);
                    if(bounds.size.sqrMagnitude<.001f || item.GetComponentsInChildren<Collider>(true).Any(c=>c.enabled)) throw new Exception("Invalid model bounds/collision: "+item.name);
                    if(item.GetComponentsInChildren<Renderer>(true).Any(r=>r.sharedMaterials.Any(m=>m==null || m.GetTexture("_BaseMap")==null || m.shader.name!="Universal Render Pipeline/Lit"))) throw new Exception("Invalid URP model material: "+item.name);
                }
                var corridor=new Bounds(new Vector3(8,.8f,-16),new Vector3(3,1.6f,11));
                if(street.GetComponentsInChildren<Renderer>(true).Any(r=>r.bounds.Intersects(corridor))) throw new Exception("New decor overlaps the central alley passage.");
                int missing=All(scene).Sum(t=>GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject));
                if(missing!=0) throw new Exception("Scene has missing scripts: "+path);
                EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);
                report.Add("PASS "+path+": nine models; old deleted ceiling prefab replaced by existing ceiling visual; "+before.Count+" functional components unchanged; URP textures assigned; alley clear; missing scripts=0.");
                var cameraObject=new GameObject("Models_Placement_Review",typeof(Camera)); var camera=cameraObject.GetComponent<Camera>(); camera.CopyFrom(All(scene).Select(t=>t.GetComponent<Camera>()).First(c=>c!=null && c!=camera)); camera.enabled=false; camera.fieldOfView=58;
                camera.transform.SetPositionAndRotation(new Vector3(-22.2f,1.7f,-11.6f),Quaternion.identity); camera.transform.LookAt(new Vector3(-23.8f,1,-13.3f)); Render(camera,"Artifacts/DayModels/"+Path.GetFileNameWithoutExtension(path)+"_Breakfast.png");
                camera.transform.position=new Vector3(8,1.6f,-10); camera.transform.LookAt(new Vector3(8,.7f,-17)); Render(camera,"Artifacts/DayModels/"+Path.GetFileNameWithoutExtension(path)+"_Alley.png");
                UnityEngine.Object.DestroyImmediate(cameraObject);
            }
            File.WriteAllLines("Artifacts/DayModels/Apply.txt",report); AssetDatabase.SaveAssets();
            EditorSceneManager.OpenScene(SessionState.GetString("Undertow.DayModels.Original",Scenes[3]),OpenSceneMode.Single);
            Debug.Log("UNDERTOW_DAY_MODELS_APPLY_PASS scenes=6 models=54");
            SessionState.SetInt("Undertow.DayModels.Next",2); EditorApplication.delayCall+=RunNextTest;
        }
        private static void FinalReview()
        {
            if(EditorApplication.isCompiling || EditorApplication.isUpdating) { EditorApplication.delayCall+=FinalReview; return; }
            if(EditorApplication.isPlayingOrWillChangePlaymode) return;
            File.Delete("Temp/UndertowDayModelsFinalReview.request");
            var scene=SceneManager.GetSceneByPath(Scenes[3]); if(!scene.isLoaded) scene=EditorSceneManager.OpenScene(Scenes[3],OpenSceneMode.Single);
            if(scene.isDirty) EditorSceneManager.SaveScene(scene);
            var before=Snapshot(scene); var fixture=Named(scene,"LivingRoom_Practical_Fixture");
            foreach(var child in fixture.Cast<Transform>().Where(t=>t.name=="Visual_Model").ToArray())
            {
                if(child.GetComponentsInChildren<Component>(true).Any(c=>c!=null && Functional(c))) throw new Exception("Retired ceiling visual has behavior components.");
                UnityEngine.Object.DestroyImmediate(child.gameObject);
            }
            foreach(var item in before) if(item.Key==null || EditorJsonUtility.ToJson(item.Key)!=item.Value) throw new Exception("Final cleanup changed behavior: "+item.Key);
            EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);
            var itemCamera=new GameObject("Final_Model_Review",typeof(Camera)); var camera=itemCamera.GetComponent<Camera>(); camera.CopyFrom(All(scene).Select(t=>t.GetComponent<Camera>()).First(c=>c!=null && c!=camera)); camera.enabled=false; camera.fieldOfView=55;
            var desk=BoundsOf(Named(scene,"NewModel_Industrial_Glow").gameObject);
            camera.transform.position=desk.center+new Vector3(-.7f,.45f,-.8f); camera.transform.LookAt(desk.center); Render(camera,"Artifacts/DayModels/DeskLampPlacement.png");
            var ceiling=BoundsOf(Named(scene,"CeilingFixture_ExistingModel").gameObject);
            camera.transform.position=ceiling.center+new Vector3(.7f,-.5f,-.7f); camera.transform.LookAt(ceiling.center); Render(camera,"Artifacts/DayModels/CeilingPlacement.png");
            UnityEngine.Object.DestroyImmediate(itemCamera);
            File.WriteAllText("Artifacts/DayModels/FinalReview.txt","PASS: day 4 cached inactive deleted-lamp visual removed; "+before.Count+" functional components unchanged; desk/ceiling images captured.");
            SessionState.SetInt("Undertow.DayModels.Next",4); EditorApplication.delayCall+=RunNextTest;
        }
        public static void StartRegressionChecks()
        { SessionState.SetString("Undertow.DayModels.Original",SceneManager.GetActiveScene().path); SessionState.SetInt("Undertow.DayModels.Next",2); EditorApplication.delayCall+=RunNextTest; }
        private static void RunNextTest()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling || EditorApplication.isUpdating
                || SessionState.GetBool("Undertow.DayTwoChecks",false) || SessionState.GetBool("Undertow.DayThreeChecks",false) || SessionState.GetBool("Undertow.DayFourChecks",false))
            { EditorApplication.delayCall+=RunNextTest; return; }
            int next=SessionState.GetInt("Undertow.DayModels.Next",0); if(next==0) return;
            if(SceneManager.GetActiveScene().isDirty) { File.WriteAllText("Artifacts/DayModels/PlayChecks.txt","BLOCKED: unsaved scene after test."); SessionState.SetInt("Undertow.DayModels.Next",0); return; }
            if(next>2)
            {
                string previous=next==3 ? "Artifacts/DayTwoPlayChecks.txt" : next==4 ? "Artifacts/DayThreePlayChecks.txt" : "Artifacts/DayFourPlayChecks.txt";
                if(!File.Exists(previous) || !File.ReadAllText(previous).StartsWith("PASS"))
                { File.WriteAllText("Artifacts/DayModels/PlayChecks.txt","FAIL: "+previous); SessionState.SetInt("Undertow.DayModels.Next",0); return; }
            }
            if(next==2) { EditorSceneManager.OpenScene(Scenes[1],OpenSceneMode.Single); SessionState.SetInt("Undertow.DayModels.Next",3); DayTwoPlayChecks.Start(); }
            else if(next==3) { EditorSceneManager.OpenScene(Scenes[2],OpenSceneMode.Single); SessionState.SetInt("Undertow.DayModels.Next",4); DayThreePlayChecks.Start(); }
            else if(next==4) { EditorSceneManager.OpenScene(Scenes[3],OpenSceneMode.Single); SessionState.SetInt("Undertow.DayModels.Next",5); DayFourPlayChecks.Start(); }
            else
            {
                SessionState.SetInt("Undertow.DayModels.Next",0); EditorSceneManager.OpenScene(SessionState.GetString("Undertow.DayModels.Original",Scenes[3]),OpenSceneMode.Single);
                File.WriteAllText("Artifacts/DayModels/PlayChecks.txt","PASS: visual model/lighting changes preserved day 2, day 3 and day 4/both ending flows.\n"+File.ReadAllText("Artifacts/DayTwoPlayChecks.txt")+"\n"+File.ReadAllText("Artifacts/DayThreePlayChecks.txt")+"\n"+File.ReadAllText("Artifacts/DayFourPlayChecks.txt"));
                Debug.Log("UNDERTOW_DAY_MODELS_PLAY_CHECKS_PASS");
            }
        }
        [MenuItem("Undertow/Models/Review new models for days")]
        private static void Audit()
        {
            if(EditorApplication.isCompiling || EditorApplication.isUpdating) { EditorApplication.delayCall+=Audit; return; }
            if(EditorApplication.isPlayingOrWillChangePlaymode) return;
            File.Delete("Temp/UndertowDayModelsAudit.request"); Directory.CreateDirectory("Artifacts/DayModels");
            var original=SceneManager.GetActiveScene(); var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive); SceneManager.SetActiveScene(scene);
            var root=new GameObject("Reviewed_Models"); var cameraObject=new GameObject("Review_Camera",typeof(Camera)); var camera=cameraObject.GetComponent<Camera>(); camera.clearFlags=CameraClearFlags.SolidColor; camera.backgroundColor=new Color(.18f,.2f,.23f); camera.fieldOfView=38; camera.cullingMask=1<<30;
            var lightObject=new GameObject("Review_Light",typeof(Light)); var light=lightObject.GetComponent<Light>(); light.type=LightType.Directional; light.intensity=2; light.cullingMask=1<<30; light.transform.rotation=Quaternion.Euler(42,-35,0);
            RenderSettings.ambientLight=new Color(.55f,.55f,.55f); RenderSettings.ambientIntensity=1;
            var report=new List<string>();
            for(int i=0;i<Keys.Length;i++)
            {
                string key=Keys[i]; var instance=Spawn(key,root.transform,new Vector3(i*4,0,0),new Vector3(2,1.7f,2)); var bounds=BoundsOf(instance);
                foreach(var child in instance.GetComponentsInChildren<Transform>(true)) child.gameObject.layer=30;
                var meshes=instance.GetComponentsInChildren<MeshFilter>(true).Where(m=>m.sharedMesh!=null).Select(m=>m.sharedMesh).ToArray();
                var texture=GetMaterial(key).GetTexture("_BaseMap");
                report.Add(key+" path="+ModelPath(key)+" bounds="+bounds.size+" vertices="+meshes.Sum(m=>m.vertexCount)+" triangles="+meshes.Sum(m=>m.triangles.Length/3)+" renderers="+instance.GetComponentsInChildren<Renderer>(true).Length+" texture="+texture.width+"x"+texture.height+" sourceGuid="+AssetDatabase.AssetPathToGUID(ModelPath(key)));
                camera.transform.position=bounds.center+new Vector3(1.7f,1.3f,-2.2f).normalized*Mathf.Max(bounds.size.x,bounds.size.y,bounds.size.z)*2.3f; camera.transform.LookAt(bounds.center);
                Render(camera,"Artifacts/DayModels/"+key+".png"); instance.SetActive(false);
            }
            foreach(Transform child in root.transform) child.gameObject.SetActive(true);
            Folder("Assets/_Undertow/Art/Incoming/DayModels"); EditorSceneManager.SaveScene(scene,ReviewPath); EditorSceneManager.CloseScene(scene,true); SceneManager.SetActiveScene(original);
            foreach(string path in Scenes)
            {
                var loaded=SceneManager.GetSceneByPath(path); bool wasLoaded=loaded.isLoaded; var target=wasLoaded?loaded:EditorSceneManager.OpenScene(path,OpenSceneMode.Additive);
                report.Add("SCENE "+path);
                foreach(var transform in All(target).Where(t=>t.name.Contains("Crate") || t.name.Contains("Alley") || t.name.Contains("Bench") || t.name.Contains("Practical_Fixture") || t.name.Contains("Breakfast") || t.name.Contains("Box")))
                    report.Add("  "+transform.name+" pos="+transform.position+" children="+string.Join(",",transform.Cast<Transform>().Select(t=>t.name)));
                if(!wasLoaded) EditorSceneManager.CloseScene(target,true);
            }
            File.WriteAllLines("Artifacts/DayModels/Audit.txt",report); AssetDatabase.SaveAssets(); Debug.Log("UNDERTOW_DAY_MODELS_AUDIT_PASS count=9");
        }
    }
}