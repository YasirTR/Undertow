using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Undertow.Interaction;
using Undertow.Progression;
using Undertow.Presentation;
using Undertow.Endings;
using Undertow.Player;
using Undertow.UI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Undertow.EditorTools
{
    public static class DayFourSceneSetup
    {
        public const string ScenePath="Assets/_Undertow/Scenes/Sandbox/Yasir/day 4.unity";
        public const string HospitalPath="Assets/_Undertow/Scenes/Sandbox/Yasir/day 4 - Hospital.unity";
        public const string EmptyChairPath="Assets/_Undertow/Scenes/Sandbox/Yasir/day 4 - EmptyChair.unity";
        [InitializeOnLoadMethod] private static void Reload()
        {
            if(File.Exists("Temp/UndertowDayFourAudit.request")) EditorApplication.delayCall+=Audit;
            if(File.Exists("Temp/UndertowDayFourReview.request")) EditorApplication.delayCall+=ReviewScenes;
            EditorApplication.playModeStateChanged+=state=>
            {
                if(state==PlayModeStateChange.EnteredEditMode && SessionState.GetBool("Undertow.RestoreDayFour",false))
                {
                    SessionState.SetBool("Undertow.RestoreDayFour",false);
                    EditorApplication.delayCall+=()=>
                    { if(!SceneManager.GetActiveScene().isDirty) EditorSceneManager.OpenScene(ScenePath,OpenSceneMode.Single); };
                }
            };
            if(File.Exists("Temp/UndertowDayFourSetup.request")) EditorApplication.delayCall+=RequestedSetup;
            if(File.Exists("Temp/UndertowDayFourPresentation.request")) EditorApplication.delayCall+=RepairPresentation;
        }
        private static void RequestedSetup()
        {
            if(EditorApplication.isCompiling || EditorApplication.isUpdating) { EditorApplication.delayCall+=RequestedSetup; return; }
            if(EditorApplication.isPlayingOrWillChangePlaymode) return;
            File.Delete("Temp/UndertowDayFourSetup.request");
            try { Setup(); }
            catch(Exception error) { Directory.CreateDirectory("Artifacts"); File.WriteAllText("Artifacts/DayFourSetup.txt","FAIL: "+error); Debug.LogException(error); }
        }
        private static Transform[] All(Scene scene)=>scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Transform>(true)).ToArray();
        private static Transform Named(Scene scene,string name)=>All(scene).Single(t=>t.name==name);
        [MenuItem("Undertow/Progression/Set up Yasir day 4 and endings")]
        public static void Setup()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Exit Play Mode before setup.");
            for(int i=0;i<SceneManager.sceneCount;i++) if(SceneManager.GetSceneAt(i).isDirty) throw new InvalidOperationException("Save open scene changes before setup.");
            var source=EditorSceneManager.OpenScene(ScenePath,OpenSceneMode.Single);
            if(All(source).Any(t=>t.GetComponent<DayFourCrawlQte>()!=null)) throw new InvalidOperationException("Day four is already configured; preserve its edits.");
            if(File.Exists(HospitalPath) || File.Exists(EmptyChairPath)) throw new InvalidOperationException("A day-four ending already exists; inspect before modifying.");
            EditorSceneManager.SaveScene(source,HospitalPath,true); EditorSceneManager.SaveScene(source,EmptyChairPath,true);
            ConfigureEnding(EditorSceneManager.OpenScene(HospitalPath,OpenSceneMode.Single),true);
            ConfigureEnding(EditorSceneManager.OpenScene(EmptyChairPath,OpenSceneMode.Single),false);
            source=EditorSceneManager.OpenScene(ScenePath,OpenSceneMode.Single); ConfigureCrawl(source);
            var build=EditorBuildSettings.scenes.ToList();
            foreach(var path in new[]{ScenePath,HospitalPath,EmptyChairPath})
            { int i=build.FindIndex(s=>s.path==path); if(i<0) build.Add(new EditorBuildSettingsScene(path,true)); else build[i]=new EditorBuildSettingsScene(path,true); }
            EditorBuildSettings.scenes=build.ToArray(); AssetDatabase.SaveAssets();
            File.WriteAllText("Artifacts/DayFourSetup.txt","PASS: existing day 4 configured; two Yasir ending copies; QTE crawl; Space HUD; door light; seated mother/empty chair; hospital camera/window/ceiling; existing layout retained.");
            Debug.Log("UNDERTOW_DAY_FOUR_SETUP_PASS");
            if(File.Exists("Temp/UndertowDayFourTest.request")) EditorApplication.delayCall+=DayFourPlayChecks.Start;
        }
        private static (GameObject root,Camera view,PhasePresentation presentation) Prepare(Scene scene)
        {
            var all=All(scene); var original=all.Select(t=>t.GetComponent<Camera>()).First(c=>c!=null && c.name=="Main Camera");
            var root=new GameObject("DayFour_Story"); Undo.RegisterCreatedObjectUndo(root,"Set up day four");
            var cameraObject=new GameObject("DayFour_Camera",typeof(Camera),typeof(AudioListener)); cameraObject.transform.SetParent(root.transform,false);
            var view=cameraObject.GetComponent<Camera>(); view.CopyFrom(original); view.enabled=true; view.tag="MainCamera"; view.fieldOfView=58;
            view.GetUniversalAdditionalCameraData().renderPostProcessing=true;
            foreach(var t in all)
            {
                var camera=t.GetComponent<Camera>(); if(camera!=null) camera.enabled=false;
                var listener=t.GetComponent<AudioListener>(); if(listener!=null) listener.enabled=false;
                var old=t.GetComponent<DayTwoFlow>(); if(old!=null) old.gameObject.SetActive(false);
                var oldThree=t.GetComponent<DayThreeFlow>(); if(oldThree!=null) oldThree.gameObject.SetActive(false);
                foreach(var component in t.GetComponents<MonoBehaviour>())
                {
                    if(component is PrototypeQte || component is PrototypeEndingScreen || component is PlayerInteractor || component is GddInteractionConditionsPrototype
                        || component is DrugUseOnInteraction || component is Week4Sandbox || component is CameraNoiseLayer || component is PlanarMirror
                        || component is Undertow.NPC.MotherDayTwoLook || component is InteractionTarget) component.enabled=false;
                }
                var player=t.GetComponent<BlockoutFirstPerson>(); if(player!=null) player.gameObject.SetActive(false);
                var audio=t.GetComponent<AudioSource>(); if(audio!=null) { audio.Stop(); audio.playOnAwake=false; }
            }
            foreach(var item in scene.GetRootGameObjects())
                if(item.name.StartsWith("Phase01_") && (item.name.Contains("LightGuidance") || item.name.Contains("VisibleRoute"))) item.SetActive(false);
            var presentation=all.Select(t=>t.GetComponent<PhasePresentation>()).Single(p=>p!=null);
            presentation.colorDriftIntensity=.08f; presentation.glitchIntensity=.7f;
            return (root,view,presentation);
        }
        private static void ConfigureCrawl(Scene scene)
        {
            var old=All(scene).Select(t=>t.GetComponent<PrototypeQte>()).FirstOrDefault(q=>q!=null);
            int presses=old!=null ? old.requiredPresses : 8; float duration=old!=null ? old.durationSeconds : 6;
            var key=old!=null ? old.key : UnityEngine.InputSystem.Key.Space;
            var prepared=Prepare(scene); var flow=prepared.root.AddComponent<DayFourCrawlQte>();
            flow.view=prepared.view; flow.presentation=prepared.presentation; prepared.presentation.initialStage=VisualStage.Collapse;
            flow.requiredPresses=presses; flow.durationSeconds=duration; flow.key=key; flow.successScene=HospitalPath; flow.failureScene=EmptyChairPath;
            flow.startPoint=Point(prepared.root.transform,"Crawl_Start",new Vector3(-19.1f,.5f,-10.7f),new Vector3(-20.6f,.55f,-10.5f));
            flow.doorPoint=Point(prepared.root.transform,"Crawl_Door",new Vector3(-20.6f,.4f,-10.5f),new Vector3(-21,.6f,-10.5f));
            prepared.view.transform.SetPositionAndRotation(flow.startPoint.position,flow.startPoint.rotation);
            flow.soundscape=prepared.root.AddComponent<DayThreeSoundscape>();
            var canvas=Overlay(prepared.root.transform); flow.fade=Black(canvas);
            var hud=new GameObject("Qte_KeyAndBars",typeof(RectTransform),typeof(CanvasGroup)); hud.transform.SetParent(canvas,false); Stretch(hud.GetComponent<RectTransform>());
            flow.qteHud=hud.GetComponent<CanvasGroup>(); flow.qteHud.alpha=0;
            flow.keyText=Label(hud.transform,"Key","SPACE",new Vector2(.5f,.21f),new Vector2(220,64),32);
            flow.timeFill=Bar(hud.transform,"Time",new Vector2(.5f,.145f),new Color(.92f,.65f,.32f));
            flow.progressFill=Bar(hud.transform,"Progress",new Vector2(.5f,.12f),new Color(.65f,.85f,.91f));
            LightAt(prepared.root.transform,"Door_Guidance",new Vector3(-20.5f,2.1f,-10.5f),new Vector3(-21,1,-10.5f),new Color(1,.7f,.4f),4,5);
            EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);
            Render(prepared.view,"Artifacts/DayFourCrawl.png");
        }
        private static void ConfigureEnding(Scene scene,bool hospital)
        {
            var prepared=Prepare(scene); var ending=prepared.root.AddComponent<DayFourEnding>(); ending.view=prepared.view;
            ending.kind=hospital ? DayFourEnding.EndingKind.Hospital : DayFourEnding.EndingKind.EmptyChair;
            prepared.presentation.initialStage=hospital ? VisualStage.Hospital : VisualStage.Normal;
            var overlay=Overlay(prepared.root.transform); ending.fade=Black(overlay);
            ending.caption=Label(overlay,"ClosingLine","",new Vector2(.5f,.19f),new Vector2(1400,130),34);
            ending.endKey=Label(overlay,"ReturnKey","",new Vector2(.5f,.13f),new Vector2(240,60),24);
            var audioObject=new GameObject("Final_Effects",typeof(AudioSource),typeof(SettingsAudioSource)); audioObject.transform.SetParent(prepared.root.transform,false);
            ending.effects=audioObject.GetComponent<AudioSource>(); ending.effects.playOnAwake=false;
            var settings=audioObject.GetComponent<SettingsAudioSource>(); settings.channel=SettingsAudioSource.Channel.Effects; settings.baseVolume=.4f; settings.Apply();
            if(hospital)
            {
                RenderSettings.ambientMode=AmbientMode.Flat; RenderSettings.ambientLight=new Color(.65f,.7f,.75f); RenderSettings.ambientIntensity=1;
                ending.view.clearFlags=CameraClearFlags.SolidColor; ending.view.backgroundColor=Color.white; ending.view.fieldOfView=60;
                var eye=new Vector3(21,.96f,17.8f);
                ending.initialView=Point(prepared.root.transform,"Hospital_OpenEyes",eye,new Vector3(21,3,17.2f));
                ending.windowView=Point(prepared.root.transform,"Hospital_LookWindow",eye,new Vector3(21,1.65f,19.8f));
                ending.ceilingView=Point(prepared.root.transform,"Hospital_ReturnCeiling",eye,new Vector3(21,3,17.2f));
                LightAt(prepared.root.transform,"Hospital_WhiteLight",new Vector3(21,2.8f,17),new Vector3(21,.7f,17),new Color(.9f,.96f,1),4,7);
                var window=Named(scene,"Hospital_Window_Placeholder");
                var pane=Shape(prepared.root.transform,"Hospital_DaylightPane",PrimitiveType.Cube,new Vector3(21,1.65f,19.73f),new Vector3(1.65f,1.18f,.025f),Material("Daylight",new Color(.88f,.96f,1),true));
            }
            else
            {
                var shot=Named(scene,"Ending_EmptyChair_View");
                ending.initialView=Point(prepared.root.transform,"EmptyChair_EstablishedView",shot.position,Named(scene,"Breakfast_PlayerEmptyChair").position+Vector3.up*.55f);
                SeatMother(scene);
                var bread=Material("Bread",new Color(.56f,.32f,.13f),false);
                for(int i=0;i<3;i++) Shape(prepared.root.transform,"Breakfast_Bread_"+i,PrimitiveType.Sphere,new Vector3(-23.9f+i*.14f,.81f,-13.28f),new Vector3(.22f,.09f,.15f),bread);
                LightAt(prepared.root.transform,"Breakfast_FinalLight",new Vector3(-23.8f,2.6f,-13.1f),new Vector3(-23.8f,.6f,-13.2f),new Color(1,.83f,.62f),4,6);
            }
            prepared.view.transform.SetPositionAndRotation(ending.initialView.position,ending.initialView.rotation);
            EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);
            Render(prepared.view,hospital ? "Artifacts/DayFourHospitalCeiling.png" : "Artifacts/DayFourEmptyChair.png");
            if(hospital) { prepared.view.transform.SetPositionAndRotation(ending.windowView.position,ending.windowView.rotation); Render(prepared.view,"Artifacts/DayFourHospitalWindow.png"); prepared.view.transform.SetPositionAndRotation(ending.initialView.position,ending.initialView.rotation); }
        }
        private static Transform Point(Transform parent,string name,Vector3 position,Vector3 look)
        { var item=new GameObject(name); item.transform.SetParent(parent,false); item.transform.position=position; item.transform.LookAt(look); return item.transform; }
        private static RectTransform Overlay(Transform parent)
        {
            var item=new GameObject("DayFour_Overlay",typeof(RectTransform),typeof(Canvas),typeof(UnityEngine.UI.CanvasScaler)); item.transform.SetParent(parent,false);
            var canvas=item.GetComponent<Canvas>(); canvas.renderMode=RenderMode.ScreenSpaceOverlay; canvas.sortingOrder=400;
            var scaler=item.GetComponent<UnityEngine.UI.CanvasScaler>(); scaler.uiScaleMode=UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize; scaler.referenceResolution=new Vector2(1920,1080); scaler.matchWidthOrHeight=.5f;
            return item.GetComponent<RectTransform>();
        }
        private static void Stretch(RectTransform rect) { rect.anchorMin=Vector2.zero; rect.anchorMax=Vector2.one; rect.offsetMin=rect.offsetMax=Vector2.zero; }
        private static CanvasGroup Black(Transform parent)
        {
            var item=new GameObject("BlackFade",typeof(RectTransform),typeof(UnityEngine.UI.Image),typeof(CanvasGroup)); item.transform.SetParent(parent,false); Stretch(item.GetComponent<RectTransform>());
            var image=item.GetComponent<UnityEngine.UI.Image>(); image.color=Color.black; image.raycastTarget=false;
            var group=item.GetComponent<CanvasGroup>(); group.alpha=1; group.blocksRaycasts=false; return group;
        }
        private static UnityEngine.UI.Text Label(Transform parent,string name,string value,Vector2 anchor,Vector2 size,int fontSize)
        {
            var item=new GameObject(name,typeof(RectTransform),typeof(UnityEngine.UI.Text)); item.transform.SetParent(parent,false);
            var rect=item.GetComponent<RectTransform>(); rect.anchorMin=rect.anchorMax=anchor; rect.sizeDelta=size; rect.anchoredPosition=Vector2.zero;
            var text=item.GetComponent<UnityEngine.UI.Text>(); text.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); text.fontSize=fontSize; text.alignment=TextAnchor.MiddleCenter; text.color=Color.white; text.raycastTarget=false; text.text=value;
            return text;
        }
        private static RectTransform Bar(Transform parent,string name,Vector2 anchor,Color color)
        {
            var back=new GameObject(name,typeof(RectTransform),typeof(UnityEngine.UI.Image)); back.transform.SetParent(parent,false);
            var rect=back.GetComponent<RectTransform>(); rect.anchorMin=rect.anchorMax=anchor; rect.sizeDelta=new Vector2(300,9); rect.anchoredPosition=Vector2.zero;
            var image=back.GetComponent<UnityEngine.UI.Image>(); image.color=new Color(.07f,.07f,.09f,.9f); image.raycastTarget=false;
            var fill=new GameObject("Fill",typeof(RectTransform),typeof(UnityEngine.UI.Image)); fill.transform.SetParent(back.transform,false); var fillRect=fill.GetComponent<RectTransform>(); Stretch(fillRect);
            fill.GetComponent<UnityEngine.UI.Image>().color=color; fill.GetComponent<UnityEngine.UI.Image>().raycastTarget=false; return fillRect;
        }
        private static void LightAt(Transform parent,string name,Vector3 position,Vector3 look,Color color,float intensity,float range)
        { var point=Point(parent,name,position,look); var light=point.gameObject.AddComponent<Light>(); light.type=LightType.Point; light.color=color; light.intensity=intensity; light.range=range; light.shadows=LightShadows.Soft; }
        private static Material Material(string name,Color color,bool unlit)
        {
            if(!AssetDatabase.IsValidFolder("Assets/_Undertow/Art/DayFour")) AssetDatabase.CreateFolder("Assets/_Undertow/Art","DayFour");
            string path="Assets/_Undertow/Art/DayFour/"+name+".mat"; var material=AssetDatabase.LoadAssetAtPath<Material>(path); if(material!=null) return material;
            material=new Material(Shader.Find(unlit?"Universal Render Pipeline/Unlit":"Universal Render Pipeline/Lit")); material.color=color; AssetDatabase.CreateAsset(material,path); return material;
        }
        private static GameObject Shape(Transform parent,string name,PrimitiveType type,Vector3 position,Vector3 scale,Material material,bool local=false)
        {
            var item=GameObject.CreatePrimitive(type); item.name=name; item.transform.SetParent(parent,false);
            if(local) item.transform.localPosition=position; else item.transform.position=position; item.transform.localScale=scale;
            item.GetComponent<Renderer>().sharedMaterial=material; UnityEngine.Object.DestroyImmediate(item.GetComponent<Collider>()); return item;
        }
        private static void SeatMother(Scene scene)
        {
            var root=Named(scene,"Mother_Seated_Blockout"); var model=Named(scene,"anne"); root.SetPositionAndRotation(new Vector3(-25,0,-13.3f),Quaternion.Euler(0,90,0));
            var bones=model.GetComponentsInChildren<Transform>(true);
            Transform Bone(string value)=>bones.FirstOrDefault(t=>t.name=="mixamorig:"+value);
            void Aim(Transform bone,Transform child,Vector3 direction) { if(bone!=null && child!=null) bone.rotation=Quaternion.FromToRotation(child.position-bone.position,direction)*bone.rotation; }
            foreach(var side in new[]{"Left","Right"})
            { Aim(Bone(side+"UpLeg"),Bone(side+"Leg"),root.forward); Aim(Bone(side+"Leg"),Bone(side+"Foot"),Vector3.down); Aim(Bone(side+"Arm"),Bone(side+"ForeArm"),Vector3.down); }
            var head=Bone("Head"); if(head!=null) model.position+=Vector3.up*(1.32f-head.position.y);
            foreach(var skin in model.GetComponentsInChildren<SkinnedMeshRenderer>(true)) skin.updateWhenOffscreen=true;
        }
        private static void Render(Camera camera,string path)
        {
            var texture=new RenderTexture(1280,720,24); var pixels=new Texture2D(1280,720,TextureFormat.RGB24,false);
            var previous=RenderTexture.active; var old=camera.targetTexture;
            try { camera.targetTexture=texture; camera.Render(); RenderTexture.active=texture; pixels.ReadPixels(new Rect(0,0,1280,720),0,0); pixels.Apply(); File.WriteAllBytes(path,pixels.EncodeToPNG()); }
            finally { camera.targetTexture=old; RenderTexture.active=previous; UnityEngine.Object.DestroyImmediate(texture); UnityEngine.Object.DestroyImmediate(pixels); }
        }
        [MenuItem("Undertow/Progression/Refresh Yasir day 4 final presentation")]
        private static void RepairPresentation()
        {
            if(EditorApplication.isCompiling || EditorApplication.isUpdating) { EditorApplication.delayCall+=RepairPresentation; return; }
            if(EditorApplication.isPlayingOrWillChangePlaymode) return;
            for(int i=0;i<SceneManager.sceneCount;i++) if(SceneManager.GetSceneAt(i).isDirty) throw new InvalidOperationException("Save scene changes before final presentation repair.");
            File.Delete("Temp/UndertowDayFourPresentation.request");
            var scene=EditorSceneManager.OpenScene(HospitalPath,OpenSceneMode.Single);
            var ending=All(scene).Select(t=>t.GetComponent<DayFourEnding>()).Single(e=>e!=null);
            var window=Named(scene,"Dressed_Hospital_Window_Placeholder").GetComponent<Renderer>();
            var bounds=window.bounds;
            File.WriteAllLines("Artifacts/DayFourHospitalGeometry.txt",All(scene).Select(t=>t.GetComponent<Renderer>()).Where(r=>r!=null && r.bounds.center.x>11 && r.bounds.center.z>8).Select(r=>r.name+" bounds="+r.bounds+" materials="+string.Join(",",r.sharedMaterials.Select(m=>m!=null?m.name:"none"))));
            var pane=Named(scene,"Hospital_DaylightPane");
            pane.position=new Vector3(bounds.center.x,bounds.center.y,bounds.min.z-.025f);
            pane.localScale=new Vector3(bounds.size.x*.78f,bounds.size.y*.74f,.02f);

            foreach(var name in new[]{"Window_Bird_StandIn","Bird_FlightEnd"})
            {
                var obsolete=All(scene).FirstOrDefault(t=>t.name==name);
                if(obsolete!=null) UnityEngine.Object.DestroyImmediate(obsolete.gameObject);
            }
            if(AssetDatabase.LoadAssetAtPath<Material>("Assets/_Undertow/Art/DayFour/Bird.mat")!=null)
                AssetDatabase.DeleteAsset("Assets/_Undertow/Art/DayFour/Bird.mat");
            var white=Material("Hospital_WhiteWalls",new Color(.9f,.94f,.96f),false);
            foreach(var renderer in All(scene).Select(t=>t.GetComponent<Renderer>()).Where(r=>r!=null))
            {
                if(renderer.bounds.center.x<11 || renderer.bounds.center.z<8) continue;
                if(renderer.name.Contains("Wall") || renderer.name.Contains("Ceiling")
                    || renderer.sharedMaterials.Any(m=>m!=null && m.name.Contains("HospitalWalls"))
                    || renderer.GetComponentsInParent<Transform>().Any(t=>t.name=="Ceiling_Hospital"))
                    renderer.sharedMaterials=renderer.sharedMaterials.Select(m=>white).ToArray();
            }
            ending.view.transform.SetPositionAndRotation(ending.initialView.position,ending.initialView.rotation);
            EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene); Render(ending.view,"Artifacts/DayFourHospitalCeiling.png");
            ending.view.transform.SetPositionAndRotation(ending.windowView.position,ending.windowView.rotation); Render(ending.view,"Artifacts/DayFourHospitalWindow.png");
            ending.view.transform.SetPositionAndRotation(ending.initialView.position,ending.initialView.rotation);
            scene=EditorSceneManager.OpenScene(EmptyChairPath,OpenSceneMode.Single);
            ending=All(scene).Select(t=>t.GetComponent<DayFourEnding>()).Single(e=>e!=null);
            if(ending.chairView==null) ending.chairView=ending.initialView;
            ending.initialView=All(scene).FirstOrDefault(t=>t.name=="EmptyChair_WideView") ?? Point(ending.transform,"EmptyChair_WideView",new Vector3(-22.2f,1.7f,-11.6f),new Vector3(-23.8f,1,-13.3f));
            ending.view.transform.SetPositionAndRotation(ending.initialView.position,ending.initialView.rotation);
            EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene); Render(ending.view,"Artifacts/DayFourEmptyChairWide.png");
            EditorSceneManager.OpenScene(ScenePath,OpenSceneMode.Single); AssetDatabase.SaveAssets();
            Debug.Log("UNDERTOW_DAY_FOUR_PRESENTATION_PASS");
            if(File.Exists("Temp/UndertowDayFourTest.request")) EditorApplication.delayCall+=DayFourPlayChecks.Start;
        }
        private static void ReviewScenes()
        {
            if(EditorApplication.isCompiling || EditorApplication.isUpdating) { EditorApplication.delayCall+=ReviewScenes; return; }
            if(EditorApplication.isPlayingOrWillChangePlaymode) return;
            for(int i=0;i<SceneManager.sceneCount;i++) if(SceneManager.GetSceneAt(i).isDirty) throw new InvalidOperationException("Save scene changes before day-four review.");
            File.Delete("Temp/UndertowDayFourReview.request");
            var report=new System.Collections.Generic.List<string>();
            foreach(var path in new[]{ScenePath,HospitalPath,EmptyChairPath})
            {
                var scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Single); var all=All(scene);
                int missing=all.Sum(t=>GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject));
                int cameras=all.Select(t=>t.GetComponent<Camera>()).Count(c=>c!=null && c.enabled && c.gameObject.activeInHierarchy);
                int listeners=all.Select(t=>t.GetComponent<AudioListener>()).Count(a=>a!=null && a.enabled && a.gameObject.activeInHierarchy);
                if(missing!=0 || cameras!=1 || listeners!=1) throw new InvalidOperationException(path+" has missing scripts or invalid cameras/listeners.");
                if(path==ScenePath)
                {
                    var flow=all.Select(t=>t.GetComponent<DayFourCrawlQte>()).Single(f=>f!=null);
                    if(flow.startPoint==null || flow.doorPoint==null || flow.fade==null || flow.qteHud==null || flow.keyText==null || flow.timeFill==null || flow.progressFill==null) throw new InvalidOperationException("Crawl reference missing.");
                }
                else
                {
                    var ending=all.Select(t=>t.GetComponent<DayFourEnding>()).Single(e=>e!=null);
                    if(ending.initialView==null || ending.view==null || ending.fade==null || ending.caption==null || ending.endKey==null) throw new InvalidOperationException("Ending reference missing.");
                    if(path==HospitalPath && (ending.windowView==null || ending.ceilingView==null || all.Any(t=>t.name=="Window_Bird_StandIn"))) throw new InvalidOperationException("Hospital reference or removed bird check failed.");
                    if(path==EmptyChairPath && ending.chairView==null) throw new InvalidOperationException("Empty-chair camera target missing.");
                }
                report.Add("PASS "+path+": missing scripts=0; one camera; one listener; story references assigned.");
            }
            File.WriteAllLines("Artifacts/DayFourSceneReview.txt",report);
            EditorSceneManager.OpenScene(DayThreeSceneSetup.ScenePath,OpenSceneMode.Single);
            SessionState.SetBool("Undertow.RestoreDayFour",true); DayThreePlayChecks.Start();
        }
        private static void Audit()
        {
            if(EditorApplication.isCompiling || EditorApplication.isUpdating) { EditorApplication.delayCall+=Audit; return; }
            if(EditorApplication.isPlayingOrWillChangePlaymode) return;
            for(int i=0;i<SceneManager.sceneCount;i++) if(SceneManager.GetSceneAt(i).isDirty) throw new InvalidOperationException("Save current scene changes before day-four audit.");
            File.Delete("Temp/UndertowDayFourAudit.request");
            var scene=EditorSceneManager.OpenScene(ScenePath,OpenSceneMode.Single);
            var all=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Transform>(true)).ToArray();
            var lines=all.Where(t=>t.name.Contains("Hospital") || t.name.Contains("Mother") || t.name.Contains("Breakfast") || t.name.Contains("Ending") || t.GetComponent<InteractionTarget>()!=null || t.GetComponent<Camera>()!=null)
                .Select(t=>t.name+" pos="+t.position+" euler="+t.eulerAngles+" active="+t.gameObject.activeInHierarchy+" components="+string.Join(",",t.GetComponents<Component>().Select(c=>c==null?"MISSING":c.GetType().Name)));
            Directory.CreateDirectory("Artifacts"); File.WriteAllLines("Artifacts/DayFourAudit.txt",lines);
            Debug.Log("UNDERTOW_DAY_FOUR_AUDIT_PASS");
        }
    }
}