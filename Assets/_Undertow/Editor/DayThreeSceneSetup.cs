using System;
using System.IO;
using System.Linq;
using Undertow.Interaction;
using Undertow.NPC;
using Undertow.Player;
using Undertow.Presentation;
using Undertow.Progression;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Undertow.EditorTools
{
    public static class DayThreeSceneSetup
    {
        public const string ScenePath="Assets/_Undertow/Scenes/Sandbox/Yasir/day 3.unity";
        public const string NextPath="Assets/_Undertow/Scenes/Sandbox/Yasir/day 4.unity";
        private const string Request="Temp/UndertowDayThreeSetup.request";
        [InitializeOnLoadMethod] private static void OnReload()
        {
            if(File.Exists(Request)) EditorApplication.delayCall+=ApplyRequested;
            EditorApplication.playModeStateChanged+=state=>
            { if(state==PlayModeStateChange.EnteredEditMode && File.Exists(Request)) EditorApplication.delayCall+=ApplyRequested; };
        }
        private static void ApplyRequested()
        {
            if(EditorApplication.isCompiling || EditorApplication.isUpdating) { EditorApplication.delayCall+=ApplyRequested; return; }
            if(EditorApplication.isPlayingOrWillChangePlaymode) return;
            File.Delete(Request);
            try { Setup(); }
            catch(Exception error) { Directory.CreateDirectory("Artifacts"); File.WriteAllText("Artifacts/DayThreeSetup.txt","FAIL: "+error); Debug.LogException(error); }
        }
        [MenuItem("Undertow/Progression/Set up Yasir day 3")]
        public static void Setup()
        {
            if(EditorApplication.isPlaying) throw new InvalidOperationException("Exit Play Mode before day-three setup.");
            var scene=SceneManager.GetSceneByPath(ScenePath);
            if(!scene.isLoaded || SceneManager.sceneCount!=1)
            {
                for(int i=0;i<SceneManager.sceneCount;i++)
                {
                    var open=SceneManager.GetSceneAt(i);
                    if(open.path!=ScenePath && open.isDirty) throw new InvalidOperationException("Save the other open scene first; its changes are preserved.");
                    if(open.path==ScenePath && open.isDirty) EditorSceneManager.SaveScene(open);
                }
                scene=EditorSceneManager.OpenScene(ScenePath,OpenSceneMode.Single);
            }
            SceneManager.SetActiveScene(scene);
            var all=UnityEngine.Object.FindObjectsByType<Transform>(FindObjectsInactive.Include,FindObjectsSortMode.None).Where(t=>t.gameObject.scene==scene).ToArray();
            Transform Find(string name)=>all.Single(t=>t.name==name);
            var targets=all.Select(t=>t.GetComponent<InteractionTarget>()).Where(t=>t!=null).ToArray();
            InteractionTarget Target(string id)=>targets.Single(t=>t.stableId==id);
                        var existing=all.Select(t=>t.GetComponent<DayThreeFlow>()).FirstOrDefault(f=>f!=null);
            if(existing!=null)
            {
                EnableSearchComponents(existing);
                Review(existing);
                EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);
                if(File.Exists("Temp/UndertowDayThreeTest.request")) EditorApplication.delayCall+=DayThreePlayChecks.Start;
                return;
            }
            var player=all.Select(t=>t.GetComponent<BlockoutFirstPerson>()).Single(p=>p!=null);
            var interactor=player.GetComponent<PlayerInteractor>(); var camera=interactor.view;
            var presentation=all.Select(t=>t.GetComponent<PhasePresentation>()).Single(p=>p!=null);
            var mirrorEffect=all.Select(t=>t.GetComponent<PlanarMirror>()).Single(p=>p!=null);
            foreach(var t in all)
            {
                var old=t.GetComponent<DayTwoFlow>(); if(old!=null) old.gameObject.SetActive(false);
                var rules=t.GetComponent<GddInteractionConditionsPrototype>(); if(rules!=null) rules.enabled=false;
                var sandbox=t.GetComponent<Week4Sandbox>(); if(sandbox!=null) { sandbox.showHelp=false; sandbox.enabled=false; }
                var look=t.GetComponent<MotherDayTwoLook>(); if(look!=null) look.enabled=false;
                var drug=t.GetComponent<DrugUseOnInteraction>(); if(drug!=null) drug.enabled=false;
            }
            foreach(var rootObject in scene.GetRootGameObjects())
                if(rootObject.name.StartsWith("Phase01_") && (rootObject.name.Contains("LightGuidance") || rootObject.name.Contains("VisibleRoute"))) rootObject.SetActive(false);
            var root=new GameObject("DayThree_GDD_Flow"); Undo.RegisterCreatedObjectUndo(root,"Set up GDD day three");
            var flow=root.AddComponent<DayThreeFlow>(); root.AddComponent<DayThreeSoundscape>();
            flow.soundscape=root.GetComponent<DayThreeSoundscape>(); flow.player=player.transform; flow.view=camera;
            flow.roomDoor=Target("home.bedroom.door"); flow.entrance=Target("home.entrance"); flow.mirror=Target("home.mirror");
            flow.presentation=presentation; flow.mirrorEffect=mirrorEffect; flow.nextScenePath=NextPath;
            flow.searchTargets=new[]{Target("home.search.0"),Target("home.search.1"),Target("home.wardrobe.search.0"),Target("home.wardrobe.search.1")};
            Undo.RecordObject(presentation,"Use day-three search presentation"); presentation.initialStage=VisualStage.Search;
            presentation.colorDriftIntensity=.1f; presentation.glitchIntensity=1;
            mirrorEffect.distortionGain=1;
            player.enabled=true; player.GetComponent<CharacterController>().enabled=true; interactor.enabled=true; interactor.onlyInteractionKey=true;
            camera.enabled=true;
            Undo.RecordObject(player.transform,"Set day-three bedside start");
            player.transform.SetPositionAndRotation(new Vector3(-19.1f,.05f,-10.7f),Quaternion.Euler(0,75,0));
            flow.livingRoomPoint=Point(root.transform,"Observe_LivingRoom",new Vector3(-22.4f,0,-11f));
            flow.bedroomPoint=Point(root.transform,"Return_To_Bedroom",new Vector3(-19.4f,0,-10.8f));
            flow.roomDoor.locked=false; flow.roomDoor.canLock=false;
            var grip=all.FirstOrDefault(t=>t.name=="home.bedroom.door_Handle_1");
            var lockObject=new GameObject("DayThree_E_LockHandle"); lockObject.transform.SetParent(flow.roomDoor.movingPart,false);
            lockObject.transform.position=(grip!=null ? grip.position : flow.roomDoor.transform.position+Vector3.up)+flow.roomDoor.transform.forward*.1f;
            var lockCollider=lockObject.AddComponent<SphereCollider>(); lockCollider.radius=.11f;
            var lockTarget=lockObject.AddComponent<InteractionTarget>(); lockTarget.stableId="day3.room.lock";
            lockTarget.displayName="Kapıyı kilitle"; lockTarget.kind=InteractionKind.Action; lockTarget.available=false;
            flow.lockHandle=lockTarget; lockObject.SetActive(false);
            var model=Find("pudrapaketi");
            Undo.RegisterFullObjectHierarchyUndo(model.gameObject,"Use placed powder model for day three");
            var powderRoot=new GameObject("DayThree_PowderInteraction");
            powderRoot.transform.position=model.position; powderRoot.transform.SetParent(model.parent,true); model.SetParent(powderRoot.transform,true);
            model.gameObject.SetActive(true);
            var renderers=model.GetComponentsInChildren<Renderer>(true); var bounds=renderers[0].bounds;
            foreach(var renderer in renderers.Skip(1)) bounds.Encapsulate(renderer.bounds);
            var collider=powderRoot.AddComponent<BoxCollider>(); collider.center=powderRoot.transform.InverseTransformPoint(bounds.center);
            collider.size=bounds.size+Vector3.one*.04f;
            var powder=powderRoot.AddComponent<InteractionTarget>(); powder.stableId="day3.powder"; powder.displayName="Pudra şekeri";
            powder.kind=InteractionKind.Action; powder.visual=model.gameObject; powder.available=false;
            flow.powder=powder; flow.powderObject=powderRoot; powderRoot.SetActive(false);
            for(int i=0;i<2;i++)
            {
                var target=flow.searchTargets[i]; target.kind=InteractionKind.Action;
                var body=target.GetComponent<Rigidbody>(); if(body==null) body=target.gameObject.AddComponent<Rigidbody>();
                body.mass=.15f; body.isKinematic=true; body.useGravity=true;
                var push=target.GetComponent<PushableSearchProp>(); if(push==null) push=target.gameObject.AddComponent<PushableSearchProp>();
                push.viewer=camera;
            }
            foreach(var target in targets)
                if(target.stableId=="home.jewelry" || target.stableId=="street.dealer" || target.stableId=="home.bed") target.available=false;
            var jewelry=Target("home.jewelry"); if(jewelry.visual!=null) jewelry.visual.SetActive(false);
            foreach(var c in jewelry.GetComponentsInChildren<Collider>(true)) c.enabled=false;
            var dust=all.Select(t=>t.GetComponent<PickupDustTrace>()).Single(t=>t!=null && t.item==jewelry); dust.forceMissing=true; dust.Refresh();
            var television=all.FirstOrDefault(t=>t.name=="TV");
            var stand=all.FirstOrDefault(t=>t.name=="TV_Stand");
            if(television!=null && stand!=null)
            {
                television.gameObject.SetActive(false);
                var trace=UnityEngine.Object.Instantiate(dust.trace,root.transform); trace.name="DustTrace_MissingTV";
                var standCollider=stand.GetComponent<Collider>();
                trace.transform.position=stand.position+Vector3.up*.29f;
                if(standCollider!=null) trace.transform.position=new Vector3(stand.position.x,standCollider.bounds.max.y+.006f,stand.position.z);
                trace.transform.rotation=Quaternion.Euler(90,0,0); trace.transform.localScale=new Vector3(.48f,.23f,1); trace.SetActive(true);
            }
            PoseMother(Find("Mother_Seated_Blockout"),Find("anne"),Find("BreakfastTable"));
            var music=all.Select(t=>t.GetComponent<AudioSource>()).FirstOrDefault(a=>a!=null && a.name=="Music");
            flow.previousMusic=music; if(music!=null) { music.playOnAwake=false; music.Stop(); }
            var canvasObject=new GameObject("DayThree_Fade",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(CanvasGroup));
            canvasObject.transform.SetParent(root.transform,false);
            var canvas=canvasObject.GetComponent<Canvas>(); canvas.renderMode=RenderMode.ScreenSpaceOverlay; canvas.sortingOrder=400;
            var scaler=canvasObject.GetComponent<CanvasScaler>(); scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize; scaler.referenceResolution=new Vector2(1920,1080);
            var imageObject=new GameObject("Black",typeof(RectTransform),typeof(Image)); imageObject.transform.SetParent(canvasObject.transform,false);
            var rect=imageObject.GetComponent<RectTransform>(); rect.anchorMin=Vector2.zero; rect.anchorMax=Vector2.one; rect.offsetMin=rect.offsetMax=Vector2.zero;
            var image=imageObject.GetComponent<Image>(); image.color=Color.black; image.raycastTarget=false;
            flow.fade=canvasObject.GetComponent<CanvasGroup>(); flow.fade.alpha=0; flow.fade.blocksRaycasts=false;
            var guidance=new GameObject("DayThree_LightGuidance"); guidance.transform.SetParent(root.transform,false);
            flow.guidanceGroups=new GameObject[5];
            var goals=new[]{flow.livingRoomPoint.position,flow.bedroomPoint.position,model.position,lockTarget.transform.position,flow.mirror.transform.position};
            for(int i=0;i<5;i++)
            {
                var group=new GameObject("Goal_"+i); group.transform.SetParent(guidance.transform,false); flow.guidanceGroups[i]=group;
                Spot(group.transform,"Goal",goals[i],1.5f);
                if(i==1) foreach(var target in flow.searchTargets) Spot(group.transform,target.stableId,target.transform.position,1.4f);
                group.SetActive(false);
            }
            if(AssetDatabase.LoadAssetAtPath<SceneAsset>(NextPath)==null) throw new InvalidOperationException("Yasir/day 4 is missing.");
            var build=EditorBuildSettings.scenes.ToList(); int next=build.FindIndex(s=>s.path==NextPath);
            if(next<0) build.Add(new EditorBuildSettingsScene(NextPath,true)); else build[next]=new EditorBuildSettingsScene(NextPath,true);
            EditorBuildSettings.scenes=build.ToArray();
            EnableSearchComponents(flow);
            EditorSceneManager.MarkSceneDirty(scene); if(!EditorSceneManager.SaveScene(scene)) throw new InvalidOperationException("Day 3 save failed.");
            Directory.CreateDirectory("Artifacts"); File.WriteAllText("Artifacts/DayThreeSetup.txt","PASS: day 3 saved from existing scene; current powder model reused; 4 search targets; E lock; mother at table; missing jewelry/TV traces; procedural sounds; day 4 enabled.");
            Debug.Log("UNDERTOW_DAY_THREE_SETUP_PASS");
            if(File.Exists("Temp/UndertowDayThreeTest.request")) EditorApplication.delayCall+=DayThreePlayChecks.Start;
        }
        private static void Review(DayThreeFlow flow)
        {
            var scene=flow.gameObject.scene;
            var transforms=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Transform>(true)).ToArray();
                        int missing=transforms.Sum(t=>GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject));
            var interactor=flow.player.GetComponent<PlayerInteractor>();
            var oldPosition=flow.view.transform.position; var oldRotation=flow.view.transform.rotation;
            bool lockActive=flow.lockHandle.gameObject.activeSelf,powderActive=flow.powderObject.activeSelf;
            bool lockRay=false,powderRay=false; string powderHit="";
            try
            {
                flow.lockHandle.gameObject.SetActive(true); flow.powderObject.SetActive(true); Physics.SyncTransforms();
                var lockPoint=flow.lockHandle.GetComponent<Collider>().bounds.center;
                flow.view.transform.position=lockPoint+flow.roomDoor.transform.forward*.8f+Vector3.up*.3f;
                flow.view.transform.LookAt(lockPoint); lockRay=interactor.FindTarget()==flow.lockHandle;
                var powderPoint=flow.powder.GetComponent<Collider>().bounds.center;
                flow.view.transform.position=powderPoint+Vector3.up*.65f+Vector3.back*.55f;
                flow.view.transform.LookAt(powderPoint); var found=interactor.FindTarget(); powderRay=found==flow.powder;
                if(Physics.Raycast(flow.view.transform.position,flow.view.transform.forward,out var hit,interactor.reach)) powderHit=hit.collider.name+" parent="+(found==null ? "none" : found.stableId)+" point="+powderPoint;
            }
            finally
            {
                flow.view.transform.SetPositionAndRotation(oldPosition,oldRotation);
                flow.lockHandle.gameObject.SetActive(lockActive); flow.powderObject.SetActive(powderActive);
            }
            var cameraObject=new GameObject("DayThree_ReviewCamera"); cameraObject.hideFlags=HideFlags.HideAndDontSave;
            var camera=cameraObject.AddComponent<Camera>(); camera.CopyFrom(flow.view); camera.enabled=false;
            camera.transform.SetPositionAndRotation(new Vector3(-22.2f,1.7f,-11.6f),Quaternion.identity);
            camera.transform.LookAt(new Vector3(-24.6f,1f,-13.3f)); camera.fieldOfView=48;
            var texture=new RenderTexture(1280,720,24); var pixels=new Texture2D(1280,720,TextureFormat.RGB24,false);
            var previous=RenderTexture.active;
            try
            {
                camera.targetTexture=texture; camera.Render(); RenderTexture.active=texture;
                pixels.ReadPixels(new Rect(0,0,1280,720),0,0); pixels.Apply();
                File.WriteAllBytes("Artifacts/DayThreeMother.png",pixels.EncodeToPNG());
                File.WriteAllText("Artifacts/DayThreeSceneReview.txt","Lock ray="+lockRay+"; powder ray="+powderRay+"; searches="+string.Join(",",flow.searchTargets.Select(t=>t.stableId+"="+t.transform.position))+"; hit="+powderHit+"; missing scripts="+missing+"; search containers enabled="+flow.searchTargets.All(t=>t.enabled && (t.requiredContainer==null || t.requiredContainer.enabled)));
            }
            finally
            { RenderTexture.active=previous; UnityEngine.Object.DestroyImmediate(cameraObject); UnityEngine.Object.DestroyImmediate(texture); UnityEngine.Object.DestroyImmediate(pixels); }
        }
        private static void EnableSearchComponents(DayThreeFlow flow)
        {
            flow.powderObject.transform.position=new Vector3(-19.337f,.985f,-8.415f);
            var powderLight=flow.guidanceGroups[2].GetComponentInChildren<Light>(true);
            powderLight.transform.position=flow.powderObject.transform.position+Vector3.up*1.5f;
            powderLight.transform.LookAt(flow.powderObject.transform.position);
            foreach(var target in flow.searchTargets.Concat(new[]{flow.roomDoor,flow.mirror,flow.powder,flow.lockHandle}))
            {
                target.enabled=true;
                if(target.requiredContainer!=null) { target.requiredContainer.enabled=true; target.requiredContainer.available=true; }
            }
            foreach(var spill in UnityEngine.Object.FindObjectsByType<SearchPhysicsSpill>(FindObjectsInactive.Include,FindObjectsSortMode.None))
            { spill.enabled=true; spill.drawer.enabled=true; spill.drawer.available=true; }
        }
        private static Transform Point(Transform parent,string name,Vector3 position)
        { var go=new GameObject(name); go.transform.SetParent(parent,false); go.transform.position=position; return go.transform; }
        private static void Spot(Transform parent,string name,Vector3 goal,float height)
        {
            var go=new GameObject(name); go.transform.SetParent(parent,false); go.transform.position=goal+Vector3.up*height;
            go.transform.LookAt(goal); var light=go.AddComponent<Light>(); light.type=LightType.Spot; light.color=new Color(1,.66f,.3f);
            light.intensity=3; light.range=height+2; light.spotAngle=68; light.innerSpotAngle=38; light.shadows=LightShadows.None;
        }
        private static void Aim(Transform bone,Transform child,Vector3 direction)
        { if(bone!=null && child!=null) bone.rotation=Quaternion.FromToRotation(child.position-bone.position,direction)*bone.rotation; }
        private static void PoseMother(Transform root,Transform model,Transform table)
        {
            Undo.RegisterFullObjectHierarchyUndo(root.gameObject,"Pose mother with head on her arms");
            root.SetPositionAndRotation(new Vector3(-25,0,-13.3f),Quaternion.Euler(0,90,0));
            model.localPosition+=Vector3.down*.42f;
            var bones=model.GetComponentsInChildren<Transform>(true);
            Transform Bone(string name)=>bones.FirstOrDefault(t=>t.name=="mixamorig:"+name);
            foreach(var side in new[]{"Left","Right"})
            { Aim(Bone(side+"UpLeg"),Bone(side+"Leg"),root.forward); Aim(Bone(side+"Leg"),Bone(side+"Foot"),Vector3.down); }
            Aim(Bone("Spine"),Bone("Neck"),Vector3.up*.85f+root.forward*.52f);
            var head=Bone("Head"); if(head!=null) head.rotation=Quaternion.AngleAxis(35,root.right)*head.rotation;
            foreach(var side in new[]{"Left","Right"})
            {
                Aim(Bone(side+"Arm"),Bone(side+"ForeArm"),root.forward-Vector3.up*.15f);
                var fore=Bone(side+"ForeArm"); if(fore!=null && head!=null) Aim(fore,Bone(side+"Hand"),head.position+root.forward*.1f-Vector3.up*.09f-fore.position);
            }
            if(head!=null) model.position+=Vector3.up*(table.position.y+.16f-head.position.y);
            foreach(var skin in model.GetComponentsInChildren<SkinnedMeshRenderer>(true)) skin.updateWhenOffscreen=true;
            var capsule=root.GetComponent<CapsuleCollider>(); if(capsule!=null) { capsule.height=1.1f; capsule.center=Vector3.up*.55f; }
        }
    }
}
