using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Rendering.Universal;
using Undertow.Interaction;
using Undertow.Progression;
using Undertow.Presentation;
using Undertow.Player;
using Undertow.NPC;

namespace Undertow.EditorTools
{
    public static class DayTwoSceneSetup
    {
        public const string Path="Assets/_Undertow/Scenes/Sandbox/Yasir/day 2.unity";
        public const string NextPath="Assets/_Undertow/Scenes/Sandbox/Ege/Day2_StreetCutscenes.unity";
        [InitializeOnLoadMethod] private static void OnReload()
        {
            EditorApplication.playModeStateChanged+=state=>
            {
                if(state==PlayModeStateChange.EnteredEditMode && File.Exists("Temp/UndertowDayTwoNextScene.request"))
                    EditorApplication.delayCall+=ConnectNextScene;
                else if(state==PlayModeStateChange.EnteredEditMode && File.Exists("Temp/UndertowDayTwoInsideCamera.request"))
                    EditorApplication.delayCall+=UseInsideCamera;
            };
            if(File.Exists("Temp/UndertowDayTwoNextScene.request")) EditorApplication.delayCall+=ConnectNextScene;
            else if(File.Exists("Temp/UndertowDayTwoInsideCamera.request")) EditorApplication.delayCall+=UseInsideCamera;
            else if(File.Exists("Temp/UndertowDayTwoGuidance.request")) EditorApplication.delayCall+=ApplyLightGuidance;
            else if(File.Exists("Temp/UndertowDayTwoRepair.request")) EditorApplication.delayCall+=Repair;
            else if(File.Exists("Temp/UndertowDayTwoSetup.request")) EditorApplication.delayCall+=SetupRequested;
            else if(File.Exists("Temp/UndertowDayTwoInspect.request")) EditorApplication.delayCall+=Inspect;
        }
        [MenuItem("Undertow/Progression/Load street sequence after day-two fade")]
        public static void ConnectNextScene()
        {
            if(EditorApplication.isCompiling || EditorApplication.isUpdating)
            { EditorApplication.delayCall+=ConnectNextScene; return; }
            if(EditorApplication.isPlayingOrWillChangePlaymode) return;
            if(AssetDatabase.LoadAssetAtPath<SceneAsset>(NextPath)==null)
                throw new InvalidOperationException("Day 2 street scene is missing; source scene was not changed.");
            var scene=SceneManager.GetSceneByPath(Path);
            if(!scene.isLoaded || SceneManager.sceneCount!=1)
            {
                for(int i=0;i<SceneManager.sceneCount;i++)
                {
                    var open=SceneManager.GetSceneAt(i);
                    if(open.path!=Path && open.isDirty)
                        throw new InvalidOperationException("Save the currently open scene before connecting day 2; its changes were preserved.");
                    if(open.path==Path && open.isDirty) EditorSceneManager.SaveScene(open);
                }
                scene=EditorSceneManager.OpenScene(Path,OpenSceneMode.Single);
            }
            var flow=UnityEngine.Object.FindObjectsByType<DayTwoFlow>(FindObjectsInactive.Include,FindObjectsSortMode.None).Single(f=>f.gameObject.scene==scene);
            Undo.RecordObject(flow,"Load Day 2 street sequence after fade"); flow.nextScenePath=NextPath;
            var scenes=EditorBuildSettings.scenes.ToList();
            int index=scenes.FindIndex(entry=>entry.path==NextPath);
            if(index<0) scenes.Add(new EditorBuildSettingsScene(NextPath,true));
            else scenes[index]=new EditorBuildSettingsScene(NextPath,true);
            EditorBuildSettings.scenes=scenes.ToArray();
            EditorUtility.SetDirty(flow); EditorSceneManager.MarkSceneDirty(scene);
            if(!EditorSceneManager.SaveScene(scene)) throw new InvalidOperationException("Could not save day 2 next-scene reference.");
            if(File.Exists("Temp/UndertowDayTwoNextScene.request")) File.Delete("Temp/UndertowDayTwoNextScene.request");
            File.AppendAllText("Artifacts/DayTwoSetup-result.txt","\nNEXT_SCENE connected="+NextPath+"; Build Settings enabled.");
            Debug.Log("UNDERTOW_DAY_TWO_NEXT_SCENE_CONNECTED");
            if(File.Exists("Temp/UndertowDayTwoTest.request")) EditorApplication.delayCall+=DayTwoPlayChecks.Start;
        }
        [MenuItem("Undertow/Progression/Move day-two exit camera indoors")]
        public static void UseInsideCamera()
        {
            if(EditorApplication.isCompiling || EditorApplication.isUpdating)
            { EditorApplication.delayCall+=UseInsideCamera; return; }
            if(EditorApplication.isPlayingOrWillChangePlaymode) return;
            if(File.Exists("Temp/UndertowDayTwoInsideCamera.request")) File.Delete("Temp/UndertowDayTwoInsideCamera.request");
            var scene=SceneManager.GetSceneByPath(Path);
            if(!scene.isLoaded) throw new InvalidOperationException("Open day 2 before positioning its camera.");
            var flow=UnityEngine.Object.FindObjectsByType<DayTwoFlow>(FindObjectsInactive.Include,FindObjectsSortMode.None).Single(f=>f.gameObject.scene==scene);
            Undo.RecordObject(flow.exitCamera.transform,"Move exit shot indoors");
            flow.exitCamera.transform.position=flow.exitPlane.position-flow.exitPlane.forward*2.8f-flow.exitPlane.right+Vector3.up*1.65f;
            flow.exitCamera.transform.LookAt(flow.exitPlane.position+flow.exitPlane.forward*.6f+Vector3.up*1.05f);
            Undo.RecordObject(flow.player.GetComponent<BlockoutFirstPerson>(),"Keep player in control");
            flow.player.GetComponent<BlockoutFirstPerson>().enabled=true;
            flow.interactor.enabled=true; flow.player.GetComponent<CharacterController>().enabled=true;
            flow.firstPersonCamera.enabled=true; flow.exitCamera.enabled=false;
            EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);
            File.AppendAllText("Artifacts/DayTwoSetup-result.txt","\nINSIDE_CAMERA saved; FPS movement remains player-controlled.");
            Debug.Log("UNDERTOW_DAY_TWO_INSIDE_CAMERA_SAVED");
            if(File.Exists("Temp/UndertowDayTwoTest.request")) EditorApplication.delayCall+=DayTwoPlayChecks.Start;
        }
        [MenuItem("Undertow/Progression/Use lights and E only in day 2")]
        public static void ApplyLightGuidance()
        {
            if(EditorApplication.isCompiling || EditorApplication.isUpdating)
            { EditorApplication.delayCall+=ApplyLightGuidance; return; }
            if(EditorApplication.isPlaying) throw new InvalidOperationException("Exit Play Mode before scene setup.");
            if(File.Exists("Temp/UndertowDayTwoGuidance.request")) File.Delete("Temp/UndertowDayTwoGuidance.request");
            var scene=SceneManager.GetSceneByPath(Path);
            var flow=UnityEngine.Object.FindObjectsByType<DayTwoFlow>(FindObjectsInactive.Include,FindObjectsSortMode.None).Single(f=>f.gameObject.scene==scene);
            Undo.RecordObject(flow.interactor,"Show E only in day two"); flow.interactor.onlyInteractionKey=true;
            var existing=flow.transform.Find("Light_Guidance");
            var root=existing!=null ? existing.gameObject : new GameObject("Light_Guidance");
            if(existing==null) { root.transform.SetParent(flow.transform,false); Undo.RegisterCreatedObjectUndo(root,"Add day-two light guidance"); }
            var goals=new[]{flow.mirror.transform.position,flow.breakfastPoint.position+Vector3.up*.7f,
                flow.jewelry.transform.position,flow.exitPlane.position+Vector3.up*.7f};
            var names=new[]{"01_Mirror","02_Breakfast","03_Jewelry","04_Exit"};
            Undo.RecordObject(flow,"Connect day-two guidance sequence"); flow.guidanceGroups=new GameObject[4];
            for(int i=0;i<4;i++)
            {
                var found=root.transform.Find(names[i]);
                var group=found!=null ? found.gameObject : new GameObject(names[i]); group.transform.SetParent(root.transform,false);
                flow.guidanceGroups[i]=group;
                SetGuide(group.transform,"Destination",goals[i],i==2?1.35f:1.8f);
                if(i==1) SetGuide(group.transform,"BedroomDoor_Approach",new Vector3(-21.2f,.4f,-10.5f),1.5f);
                if(i==3) SetGuide(group.transform,"Outside_Approach",flow.exitPlane.position+flow.exitPlane.forward*1.5f,1.7f);
                group.SetActive(i==0);
            }
            foreach(var rootObject in scene.GetRootGameObjects())
                if(rootObject.name.StartsWith("Phase01_") && (rootObject.name.Contains("LightGuidance") || rootObject.name.Contains("VisibleRoute")))
                { Undo.RecordObject(rootObject,"Remove first-day guidance conflict"); rootObject.SetActive(false); }
            EditorUtility.SetDirty(flow); EditorUtility.SetDirty(flow.interactor);
            EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);
            File.AppendAllText("Artifacts/DayTwoSetup-result.txt","\nLIGHT_GUIDANCE E-only HUD enabled; 4 sequenced light groups saved.");
            Debug.Log("UNDERTOW_DAY_TWO_LIGHT_GUIDANCE_PASS");
            if(File.Exists("Temp/UndertowDayTwoTest.request")) EditorApplication.delayCall+=DayTwoPlayChecks.Start;
        }
        private static void SetGuide(Transform parent,string name,Vector3 destination,float height)
        {
            var found=parent.Find(name); var go=found!=null ? found.gameObject : new GameObject(name);
            go.transform.SetParent(parent,false); go.transform.position=destination+Vector3.up*height;
            go.transform.rotation=Quaternion.LookRotation(destination-go.transform.position);
            var light=go.GetComponent<Light>(); if(light==null) light=go.AddComponent<Light>();
            light.type=LightType.Spot; light.color=new Color(1f,.66f,.31f); light.intensity=3.2f;
            light.range=height+2f; light.spotAngle=72; light.innerSpotAngle=40; light.shadows=LightShadows.None;
        }
        [MenuItem("Undertow/Progression/Finalize day-two controls")]
        public static void Repair()
        {
            if(EditorApplication.isPlaying) throw new InvalidOperationException("Exit Play Mode before finalizing.");
            if(File.Exists("Temp/UndertowDayTwoRepair.request")) File.Delete("Temp/UndertowDayTwoRepair.request");
            var scene=SceneManager.GetSceneByPath(Path);
            var flow=UnityEngine.Object.FindObjectsByType<DayTwoFlow>(FindObjectsInactive.Include,FindObjectsSortMode.None).Single(f=>f.gameObject.scene==scene);
            var player=flow.player.GetComponent<BlockoutFirstPerson>();
            Undo.RecordObject(player,"Enable day-two FPS controls"); player.enabled=true;
            Undo.RecordObject(flow.interactor,"Enable day-two interactions"); flow.interactor.enabled=true;
            flow.player.GetComponent<CharacterController>().enabled=true;
            flow.firstPersonCamera.enabled=true; flow.exitCamera.enabled=false;
            var mother=UnityEngine.Object.FindObjectsByType<Transform>(FindObjectsInactive.Include,FindObjectsSortMode.None).Single(t=>t.gameObject.scene==scene && t.name=="anne");
            Undo.RegisterFullObjectHierarchyUndo(mother.gameObject,"Set mother's relaxed standing pose");
            foreach(string side in new[]{"Left","Right"})
            {
                var bones=mother.GetComponentsInChildren<Transform>(true);
                var arm=bones.FirstOrDefault(t=>t.name=="mixamorig:"+side+"Arm");
                var elbow=bones.FirstOrDefault(t=>t.name=="mixamorig:"+side+"ForeArm");
                var hand=bones.FirstOrDefault(t=>t.name=="mixamorig:"+side+"Hand");
                if(arm!=null && elbow!=null) arm.rotation=Quaternion.FromToRotation(elbow.position-arm.position,Vector3.down+mother.forward*.08f)*arm.rotation;
                if(elbow!=null && hand!=null) elbow.rotation=Quaternion.FromToRotation(hand.position-elbow.position,Vector3.down+mother.forward*.15f)*elbow.rotation;
            }
            EditorUtility.SetDirty(player); EditorUtility.SetDirty(flow.interactor);
            EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);
            File.AppendAllText("Artifacts/DayTwoSetup-result.txt","\nFINALIZED FPS="+player.enabled+" interaction="+flow.interactor.enabled+" firstCamera="+flow.firstPersonCamera.enabled);
            File.AppendAllText("Artifacts/DayTwoSetup-result.txt","\nLoaded scenes="+SceneManager.sceneCount);
            Debug.Log("UNDERTOW_DAY_TWO_CONTROLS_ENABLED");
            if(File.Exists("Temp/UndertowDayTwoTest.request")) EditorApplication.delayCall+=DayTwoPlayChecks.Start;
        }
        private static void SetupRequested()
        {
            if(EditorApplication.isCompiling || EditorApplication.isUpdating)
            { EditorApplication.delayCall+=SetupRequested; return; }
            File.Delete("Temp/UndertowDayTwoSetup.request");
            try { Setup(); }
            catch(Exception error)
            {
                Directory.CreateDirectory("Artifacts");
                File.WriteAllText("Artifacts/DayTwoSetup-result.txt","FAIL: "+error);
                Debug.LogException(error);
            }
        }
        [MenuItem("Undertow/Progression/Set up Yasir day 2")]
        public static void Setup()
        {
            Inspect();
            var scene=SceneManager.GetSceneByPath(Path);
            var transforms=UnityEngine.Object.FindObjectsByType<Transform>(FindObjectsInactive.Include,FindObjectsSortMode.None)
                .Where(t=>t.gameObject.scene==scene).ToArray();
            Transform Find(string name) => transforms.Single(t=>t.name==name);
            var targets=transforms.Select(t=>t.GetComponent<InteractionTarget>()).Where(t=>t!=null).ToArray();
            InteractionTarget Target(string id) => targets.Single(t=>t.stableId==id);
            if(transforms.Any(t=>t.GetComponent<DayTwoFlow>()!=null))
                throw new InvalidOperationException("DayTwoFlow is already installed. Edit its references instead of installing again.");
            var player=transforms.Select(t=>t.GetComponent<BlockoutFirstPerson>()).Single(p=>p!=null);
            var interactor=player.GetComponent<PlayerInteractor>();
            Undo.RecordObject(player,"Keep FPS movement enabled"); player.enabled=true;
            Undo.RecordObject(interactor,"Keep interaction enabled"); interactor.enabled=true;
            player.GetComponent<CharacterController>().enabled=true;
            var first=interactor.view; first.enabled=true;
            var presentation=transforms.Select(t=>t.GetComponent<PhasePresentation>()).Single(p=>p!=null);
            var mirror=Target("home.mirror"); var jewelry=Target("home.jewelry"); var entrance=Target("home.entrance");
            foreach(var t in transforms)
            {
                var sandbox=t.GetComponent<Week4Sandbox>();
                if(sandbox!=null) { Undo.RecordObject(sandbox,"Disable day-two debug shortcuts"); sandbox.showHelp=false; sandbox.enabled=false; }
                var old=t.GetComponent<GddInteractionConditionsPrototype>();
                if(old!=null) { Undo.RecordObject(old,"Use day-two story gates"); old.enabled=false; }
                var drug=t.GetComponent<DrugUseOnInteraction>();
                if(drug!=null) { Undo.RecordObject(drug.gameObject,"Hide first-day drug prop"); drug.gameObject.SetActive(false); }
            }
            foreach(var target in targets)
                if(target.stableId=="street.dealer" || target.stableId=="home.bed" || target.stableId=="home.drug.use")
                { Undo.RecordObject(target,"Disable other-day interaction"); target.available=false; }
            Undo.RecordObject(presentation,"Start day two with withdrawal presentation");
            presentation.initialStage=VisualStage.Withdrawal;
            Undo.RecordObject(player.transform,"Place day-two bedside start");
            player.transform.SetPositionAndRotation(new Vector3(-19.1f,.05f,-10.7f),Quaternion.Euler(0,75,0));
            var root=new GameObject("DayTwo_GDD_Flow");
            Undo.RegisterCreatedObjectUndo(root,"Set up day-two flow");
            var flow=root.AddComponent<DayTwoFlow>();
            flow.player=player.transform; flow.interactor=interactor; flow.firstPersonCamera=first;
            flow.presentation=presentation; flow.mirror=mirror; flow.jewelry=jewelry; flow.entrance=entrance;
            flow.breakfastPoint=Point(root.transform,"Breakfast_Approach",new Vector3(-23.2f,0,-11.8f));
            var doorCollider=entrance.GetComponentInChildren<Collider>();
            var center=doorCollider!=null ? doorCollider.bounds.center : entrance.transform.position;
            center.y=.05f;
            var outward=entrance.transform.forward; outward.y=0; outward.Normalize();
            if(Vector3.Dot(outward,center-Find("BreakfastTable").position)<0) outward=-outward;
            flow.exitPlane=Point(root.transform,"Exit_Threshold",center);
            flow.exitPlane.rotation=Quaternion.LookRotation(outward);
            var cameraObject=new GameObject("DayTwo_ExitCamera"); cameraObject.transform.SetParent(root.transform,false);
            var cinema=cameraObject.AddComponent<Camera>(); cinema.CopyFrom(first);
            cinema.tag="Untagged"; cinema.depth=first.depth+10; cinema.cullingMask=first.cullingMask | (1<<31);
            cinema.fieldOfView=52; cinema.nearClipPlane=.05f;
            cinema.transform.position=center-outward*2.8f-flow.exitPlane.right+Vector3.up*1.65f;
            cinema.transform.LookAt(center+outward*.6f+Vector3.up*1.05f);
            var cinemaData=cinema.GetUniversalAdditionalCameraData();
            cinemaData.renderPostProcessing=true; cinemaData.volumeLayerMask=first.GetUniversalAdditionalCameraData().volumeLayerMask;
            cinema.enabled=false; flow.exitCamera=cinema;
            var canvasObject=new GameObject("DayTwo_Overlay",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler));
            canvasObject.transform.SetParent(root.transform,false);
            canvasObject.GetComponent<Canvas>().renderMode=RenderMode.ScreenSpaceOverlay;
            canvasObject.GetComponent<Canvas>().sortingOrder=400;
            var scaler=canvasObject.GetComponent<CanvasScaler>(); scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution=new Vector2(1920,1080); scaler.matchWidthOrHeight=.5f;
            var barsObject=new GameObject("Cinema_Bars",typeof(RectTransform),typeof(CanvasGroup));
            barsObject.transform.SetParent(canvasObject.transform,false); Stretch(barsObject.GetComponent<RectTransform>());
            flow.cinemaBars=barsObject.GetComponent<CanvasGroup>(); flow.cinemaBars.alpha=0; flow.cinemaBars.blocksRaycasts=false;
            foreach(bool top in new[]{true,false})
            {
                var bar=Image(barsObject.transform,top?"Top":"Bottom");
                var rect=bar.rectTransform; rect.anchorMin=new Vector2(0,top?1:0); rect.anchorMax=new Vector2(1,top?1:0);
                rect.pivot=new Vector2(.5f,top?1:0); rect.sizeDelta=new Vector2(0,90); rect.anchoredPosition=Vector2.zero;
            }
            var fade=Image(canvasObject.transform,"Day_Fade"); Stretch(fade.rectTransform);
            flow.fade=fade.gameObject.AddComponent<CanvasGroup>(); flow.fade.alpha=0; flow.fade.blocksRaycasts=false;
            var music=transforms.Select(t=>t.GetComponent<AudioSource>()).FirstOrDefault(a=>a!=null && a.name=="Music");
            flow.music=music;
            var motherRoot=Find("Mother_Seated_Blockout"); var mother=Find("anne");
            Undo.RegisterFullObjectHierarchyUndo(motherRoot.gameObject,"Stand mother in living room");
            motherRoot.position=new Vector3(-24.7f,0,-11.3f);
            var facing=Target("home.bedroom.door").transform.position-motherRoot.position; facing.y=0;
            motherRoot.rotation=Quaternion.LookRotation(facing);
            foreach(var renderer in motherRoot.GetComponentsInChildren<Renderer>(true))
                if(!renderer.transform.IsChildOf(mother)) renderer.enabled=false;
            foreach(var collider in motherRoot.GetComponentsInChildren<Collider>(true)) collider.enabled=false;
            mother.localPosition=Vector3.zero; mother.localRotation=Quaternion.identity;
            var motherRenderers=mother.GetComponentsInChildren<Renderer>(true);
            var motherBounds=motherRenderers[0].bounds;
            foreach(var renderer in motherRenderers.Skip(1)) motherBounds.Encapsulate(renderer.bounds);
            if(motherBounds.size.y>.01f) mother.localScale*=1.7f/motherBounds.size.y;
            motherBounds=motherRenderers[0].bounds;
            foreach(var renderer in motherRenderers.Skip(1)) motherBounds.Encapsulate(renderer.bounds);
            mother.position+=Vector3.up*(-motherBounds.min.y);
            var body=motherRoot.gameObject.AddComponent<CapsuleCollider>(); body.height=1.7f; body.radius=.26f; body.center=Vector3.up*.85f;
            var look=motherRoot.gameObject.AddComponent<MotherDayTwoLook>(); look.body=motherRoot; look.playerEye=first.transform;
            look.head=mother.GetComponentsInChildren<Transform>(true).First(t=>t.name=="mixamorig:Head");
            foreach(var target in new[]{mirror,jewelry,entrance}) { Undo.RecordObject(target,"Set day-two initial gate"); target.available=false; }
            mirror.unavailableMessage="Önce uyanmalısın."; jewelry.unavailableMessage="Önce aynaya bak ve kahvaltıya git.";
            entrance.unavailableMessage="Çıkmadan önce satacak bir şey bul.";
            EditorSceneManager.MarkSceneDirty(scene);
            if(!EditorSceneManager.SaveScene(scene)) throw new InvalidOperationException("Could not save day 2.");
            File.WriteAllText("Artifacts/DayTwoSetup-result.txt","PASS: day 2 saved. FPS controller enabled="+player.enabled+
                "; exit camera disabled="+!cinema.enabled+"; mother head="+look.head.name+
                "; music clip="+(music!=null && music.clip!=null ? music.clip.name : "MISSING - assign first-day music to Music source")+
                "; existing mirror and dust trace retained.");
            Selection.activeGameObject=root;
            Debug.Log("UNDERTOW_DAY_TWO_SETUP_PASS");
        }
        private static Transform Point(Transform parent,string name,Vector3 position)
        { var go=new GameObject(name); go.transform.SetParent(parent,false); go.transform.position=position; return go.transform; }
        private static UnityEngine.UI.Image Image(Transform parent,string name)
        {
            var go=new GameObject(name,typeof(RectTransform),typeof(UnityEngine.UI.Image)); go.transform.SetParent(parent,false);
            var image=go.GetComponent<UnityEngine.UI.Image>(); image.color=Color.black; image.raycastTarget=false; return image;
        }
        private static void Stretch(RectTransform rect)
        { rect.anchorMin=Vector2.zero; rect.anchorMax=Vector2.one; rect.offsetMin=rect.offsetMax=Vector2.zero; }
        [MenuItem("Undertow/Progression/Inspect Yasir day 2")]
        public static void Inspect()
        {
            if(EditorApplication.isPlaying) throw new InvalidOperationException("Exit Play Mode before scene setup.");
            if(File.Exists("Temp/UndertowDayTwoInspect.request")) File.Delete("Temp/UndertowDayTwoInspect.request");
            var scene=SceneManager.GetSceneByPath(Path);
            if(!scene.isLoaded) scene=EditorSceneManager.OpenScene(Path,OpenSceneMode.Additive);
            SceneManager.SetActiveScene(scene);
            var transforms=UnityEngine.Object.FindObjectsByType<Transform>(FindObjectsInactive.Include,FindObjectsSortMode.None)
                .Where(t=>t.gameObject.scene==scene).ToArray();
            string[] keys={"Player","Mother","anne","Bed","Mirror","Breakfast","Jewelry","mirror","jewelry","entrance","standing","Head","Camera"};
            var lines=transforms.Where(t=>keys.Any(k=>t.name.IndexOf(k,StringComparison.OrdinalIgnoreCase)>=0))
                .Select(t=>t.name+" | "+t.position+" | rot="+t.eulerAngles+" | active="+t.gameObject.activeInHierarchy+" | parent="+(t.parent!=null?t.parent.name:"ROOT")+" | components="+string.Join(",",t.GetComponents<Component>().Where(c=>c!=null).Select(c=>c.GetType().Name)));
            Directory.CreateDirectory("Artifacts");
            File.WriteAllLines("Artifacts/DayTwoSceneInspection.txt",lines);
            File.AppendAllLines("Artifacts/DayTwoSceneInspection.txt",transforms.SelectMany(t=>t.GetComponents<AudioSource>()).Select(a=>"AUDIO "+a.name+" clip="+(a.clip!=null?a.clip.name:"NONE")));
            Debug.Log("UNDERTOW_DAY_TWO_INSPECTED");
        }
    }
}
