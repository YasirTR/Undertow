using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Undertow.Player;
using Undertow.Progression;
using Undertow.Presentation;
using Undertow.Interaction;
using Undertow.UI;

namespace Undertow.EditorTools
{
    [InitializeOnLoad] public static class DayEffectsLive
    {
        const string Scenes="Assets/_Undertow/Scenes/Sandbox/Yasir/";
        const string Out="Artifacts/DayEffectsLive";
        const string Key="Undertow.DayEffectsLive";
        static DayEffectsLive(){EditorApplication.update+=Poll;EditorApplication.update+=TestTick;EditorApplication.playModeStateChanged+=OnPlayState;}
        static Transform[] All(Scene scene)=>scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Transform>(true)).ToArray();
        static Transform House(Transform[] all)=>all.Single(t=>t.name=="DayOne_EV_HouseTrial"&&t.gameObject.activeInHierarchy);
        static void Require(bool value,string message){if(!value)throw new InvalidOperationException(message);}
        static void Poll()
        {
            if(EditorApplication.isCompiling||EditorApplication.isUpdating||EditorApplication.isPlayingOrWillChangePlaymode)return;
            foreach(string action in new[]{"apply","test","review","normalStart","exitCamera"})
            {
                string request="Temp/DayEffectsLive."+action;if(!File.Exists(request))continue;File.Delete(request);
                try{if(action=="apply")Apply();else if(action=="test")StartTest();else if(action=="normalStart")NormalStart();else if(action=="exitCamera")FixExitCamera();else Review();}
                catch(Exception e){Directory.CreateDirectory(Out);File.WriteAllText(Out+"/Error.txt",e.ToString());Debug.LogException(e);}break;
            }
        }
        static void Apply()
        {
            Directory.CreateDirectory(Out);var initial=SceneManager.GetActiveScene();
            foreach(var dirty in Enumerable.Range(0,SceneManager.sceneCount).Select(SceneManager.GetSceneAt).Where(s=>s.isDirty))
            {Require(dirty.path.StartsWith(Scenes),"Unrelated dirty scene preserved");EditorSceneManager.SaveScene(dirty,Out+"/BeforeOpen_"+Path.GetFileName(dirty.path),true);EditorSceneManager.SaveScene(dirty);}
            VolumeProfile mild=null,strong=null;float mildGlitch=0,strongGlitch=0,mildColor=0,strongColor=0,mildSpeed=.3f,strongSpeed=.3f;string retroJson=null;
            foreach(int day in new[]{1,3})
            {
                string path=Scenes+"day "+day+".unity";var scene=SceneManager.GetSceneByPath(path);bool opened=!scene.isLoaded;
                if(opened)scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Additive);
                var all=All(scene);var p=all.Select(t=>t.GetComponent<PhasePresentation>()).Single(t=>t!=null);
                if(day==1){mild=p.profiles[(int)VisualStage.FirstUse];mildGlitch=p.glitchIntensity;mildColor=p.colorDriftIntensity;mildSpeed=p.colorDriftSpeed;
                    retroJson=EditorJsonUtility.ToJson(all.Select(t=>t.GetComponent<RetroCameraLook>()).Single(t=>t!=null));}
                else{strong=p.profiles[(int)VisualStage.Search];strongGlitch=p.glitchIntensity;strongColor=p.colorDriftIntensity;strongSpeed=p.colorDriftSpeed;}
                if(opened)EditorSceneManager.CloseScene(scene,true);
            }
            Require(mild!=null&&strong!=null,"Existing effect profiles missing");var report=new StringBuilder();
            for(int day=1;day<=4;day++)
            {
                string path=Scenes+"day "+day+".unity";var scene=SceneManager.GetSceneByPath(path);bool opened=!scene.isLoaded;
                if(opened)scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Additive);SceneManager.SetActiveScene(scene);
                EditorSceneManager.SaveScene(scene,Out+"/BeforeDay"+day+".unity",true);
                var all=All(scene);var p=all.Select(t=>t.GetComponent<PhasePresentation>()).Single(t=>t!=null);
                var effect=all.Select(t=>t.GetComponent<DayEffectProgression>()).FirstOrDefault(t=>t!=null);
                if(effect==null){var go=new GameObject("Day_EffectProgression");Undo.RegisterCreatedObjectUndo(go,"Connect day effect continuity");effect=go.AddComponent<DayEffectProgression>();}
                effect.day=day;effect.presentation=p;effect.hasConsumption=day==1||day==3;if(day==1){p.initialStage=VisualStage.Normal;EditorUtility.SetDirty(p);}
                effect.consumptionStage=day==1?VisualStage.FirstUse:VisualStage.Search;
                effect.fallbackProfile=day==4?strong:mild;effect.fallbackStage=day==4?VisualStage.Search:VisualStage.FirstUse;effect.fallbackLevel=day==4?2:1;
                effect.fallbackGlitchIntensity=day==4?strongGlitch:mildGlitch;effect.fallbackColorIntensity=day==4?strongColor:mildColor;effect.fallbackColorSpeed=day==4?strongSpeed:mildSpeed;
                var prototype=all.Select(t=>t.GetComponent<PrototypeDayProgression>()).Single(t=>t!=null);if(day==1){prototype.effectProgression=effect;EditorUtility.SetDirty(prototype);}
                var three=all.Select(t=>t.GetComponent<DayThreeFlow>()).FirstOrDefault(t=>t!=null&&t.gameObject.activeInHierarchy);if(three!=null){three.effectProgression=effect;EditorUtility.SetDirty(three);}
                var four=all.Select(t=>t.GetComponent<DayFourCrawlQte>()).FirstOrDefault(t=>t!=null);
                var interactor=all.Select(t=>t.GetComponent<PlayerInteractor>()).Single(t=>t!=null);var camera=four!=null?four.view:interactor.view;
                if(day==2)
                {
                    var noise=camera.GetComponentInParent<CameraNoiseLayer>();Require(noise!=null,"Day 2 noise pivot missing");var rig=noise.transform.parent;
                    Require(rig.name=="Week4_ViewPivot"||rig.name=="Day2_StableView","Unexpected camera rig");
                    Undo.RegisterFullObjectHierarchyUndo(rig.gameObject,"Stabilize day two first-person camera");
                    rig.SetParent(interactor.transform,false);rig.name="Day2_StableView";rig.localPosition=Vector3.up*1.62f;rig.localRotation=Quaternion.identity;rig.localScale=Vector3.one;
                    noise.transform.localPosition=Vector3.zero;noise.transform.localRotation=Quaternion.identity;camera.transform.localPosition=Vector3.zero;camera.transform.localRotation=Quaternion.identity;
                    foreach(var renderer in interactor.GetComponentsInChildren<Renderer>(true))renderer.gameObject.layer=31;
                    camera.cullingMask&=~(1<<31);
                    var two=all.Select(t=>t.GetComponent<DayTwoFlow>()).Single(t=>t!=null);two.exitCamera.cullingMask|=1<<31;
                    two.exitCamera.transform.position=two.exitPlane.position-two.exitPlane.forward*2.8f+Vector3.up*1.65f;
                    two.exitCamera.transform.LookAt(two.exitPlane.position+two.exitPlane.forward*.6f+Vector3.up*1.05f);
                    InstallRetro(two.exitCamera,retroJson);
                }
                if(day!=1)InstallRetro(camera,retroJson);
                EditorUtility.SetDirty(effect);EditorSceneManager.MarkSceneDirty(scene);Require(EditorSceneManager.SaveScene(scene),"Scene save failed");
                report.AppendLine("PASS day="+day+" fallbackLevel="+effect.fallbackLevel+" fallback="+effect.fallbackStage+" realConsumption="+effect.hasConsumption+" camera="+camera.name);
                if(opened)EditorSceneManager.CloseScene(scene,true);
            }
            SceneManager.SetActiveScene(initial);AssetDatabase.SaveAssets();File.WriteAllText(Out+"/Apply.txt",report.ToString());
        }
        static void InstallRetro(Camera camera,string json)
        {
            var retro=camera.GetComponent<RetroCameraLook>();if(retro==null)retro=Undo.AddComponent<RetroCameraLook>(camera.gameObject);
            EditorJsonUtility.FromJsonOverwrite(json,retro);retro.enabled=true;EditorUtility.SetDirty(retro);
        }
        static void Review()
        {
            var scene=SceneManager.GetActiveScene();var all=All(scene);var report=new StringBuilder();
            report.AppendLine("LIVE "+scene.path+" dirty="+scene.isDirty);
            foreach(var p in all.Select(t=>t.GetComponent<PhasePresentation>()).Where(t=>t!=null))report.AppendLine("PRESENTATION "+EditorJsonUtility.ToJson(p));
            foreach(var t in all.Where(t=>t.GetComponent<Camera>()!=null||t.GetComponent<DayEffectProgression>()!=null))report.AppendLine(t.name+" pos="+t.position+" rot="+t.eulerAngles+" parent="+t.parent?.name);
            Directory.CreateDirectory(Out);File.WriteAllText(Out+"/Review.txt",report.ToString());
        }
        static void NormalStart()
        {
            var initial=SceneManager.GetActiveScene();var scene=SceneManager.GetSceneByPath(Scenes+"day 1.unity");bool opened=!scene.isLoaded;
            if(opened)scene=EditorSceneManager.OpenScene(Scenes+"day 1.unity",OpenSceneMode.Additive);
            var p=All(scene).Select(t=>t.GetComponent<PhasePresentation>()).Single(t=>t!=null);p.initialStage=VisualStage.Normal;
            EditorUtility.SetDirty(p);EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
            if(opened)EditorSceneManager.CloseScene(scene,true);SceneManager.SetActiveScene(initial);
        }
        static void FixExitCamera()
        {
            var initial=SceneManager.GetActiveScene();var scene=SceneManager.GetSceneByPath(Scenes+"day 2.unity");bool opened=!scene.isLoaded;
            if(opened)scene=EditorSceneManager.OpenScene(Scenes+"day 2.unity",OpenSceneMode.Additive);
            var two=All(scene).Select(t=>t.GetComponent<DayTwoFlow>()).Single(t=>t!=null);
            Undo.RecordObject(two.exitCamera.transform,"Centre exit shot in corridor");
            two.exitCamera.transform.position=two.exitPlane.position-two.exitPlane.forward*2.8f+Vector3.up*1.65f;
            two.exitCamera.transform.LookAt(two.exitPlane.position+two.exitPlane.forward*.6f+Vector3.up*1.05f);
            EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
            if(opened)EditorSceneManager.CloseScene(scene,true);SceneManager.SetActiveScene(initial);
        }
        static int step,lastFrame,heldFrame;static double deadline;static StringBuilder report;
        static PhasePresentation.EffectState firstState,strongState;
        static T Find<T>() where T:UnityEngine.Object=>UnityEngine.Object.FindFirstObjectByType<T>();
        static void StartTest()
        {
            var initial=SceneManager.GetActiveScene();Require(SceneManager.sceneCount==1,"Other open scenes preserved; test requires one scene");
            if(initial.isDirty){EditorSceneManager.SaveScene(initial,Out+"/BeforeTestOpen.unity",true);EditorSceneManager.SaveScene(initial);}
            SessionState.SetString(Key+"Original",initial.path);SessionState.SetFloat(Key+"Comfort",MenuSettings.VisualEffects);
            SessionState.SetBool(Key+"Background",Application.runInBackground);
            foreach(string prior in new[]{"Undertow.DayTwoChecks","Undertow.DayThreeChecks","Undertow.DayFourChecks","SeatBed.Preview"})SessionState.SetBool(prior,false);
            EditorSceneManager.OpenScene(Scenes+"day 1.unity");SessionState.SetBool(Key,true);Application.runInBackground=true;
            File.WriteAllText(Out+"/PlayChecks.txt","RUNNING: actual consumption, carry-over, camera, bed exit and day transitions.");
            EditorApplication.EnterPlaymode();
        }
        static void OnPlayState(PlayModeStateChange state)
        {
            if(state==PlayModeStateChange.EnteredPlayMode&&SessionState.GetBool(Key,false))
            {step=0;lastFrame=-1;heldFrame=Time.frameCount;deadline=EditorApplication.timeSinceStartup+150;report=new StringBuilder();}
            if(state==PlayModeStateChange.ExitingPlayMode&&SessionState.GetBool(Key,false))
            {
                SessionState.SetBool(Key,false);MenuSettings.Set("VisualEffects",SessionState.GetFloat(Key+"Comfort",1));
                Application.runInBackground=SessionState.GetBool(Key+"Background",false);SessionState.SetBool(Key+"Restore",true);
            }
            if(state==PlayModeStateChange.EnteredEditMode&&SessionState.GetBool(Key+"Restore",false))
            {
                SessionState.SetBool(Key+"Restore",false);
                EditorApplication.delayCall+=()=>{EditorSceneManager.OpenScene(SessionState.GetString(Key+"Original",Scenes+"day 2.unity"));Application.runInBackground=false;};
            }
        }
        static void Place(Transform player,Vector3 position)
        {var cc=player.GetComponent<CharacterController>();bool active=cc.enabled;cc.enabled=false;player.position=position;cc.enabled=active;Physics.SyncTransforms();}
        static void SameEffect(DayEffectProgression effects,PhasePresentation.EffectState expected,int level)
        {
            var p=effects.presentation;Require(effects.CurrentLevel==level,"Wrong carried effect level");Require(p.EffectStage==expected.stage&&p.EffectProfile==expected.profile,"Carried profile changed at scene boundary");
            Require(Mathf.Abs(p.ShakeStrength-expected.shake)<.001f&&Mathf.Abs(p.GlitchStrength-expected.glitch)<.001f&&Mathf.Abs(p.MirrorStrength-expected.mirror)<.001f,"Carried effect strengths changed");
        }
        static void BedExit(BlockoutFirstPerson player)
        {
            var clearance=player.GetComponent<BedStartClearance>();Require(clearance!=null,"Bed clearance missing");
            Require(clearance.bedColliders.All(c=>Physics.GetIgnoreCollision(clearance.controller,c)),"Player/bed pair was not released for spawning");
            player.enabled=false;var goal=new Vector3(-19.75f,.83f,-11.85f);
            for(int i=0;i<350;i++){var delta=goal-player.transform.position;delta.y=0;if(delta.magnitude<.12f)break;clearance.controller.Move(Vector3.ClampMagnitude(delta,.05f)+Vector3.down*.05f);Physics.SyncTransforms();}
            var remaining=goal-player.transform.position;remaining.y=0;Require(remaining.magnitude<.15f,"Player trapped in bed, remaining="+remaining.magnitude);
        }
        static void Capture(Camera camera,string name)
        {
            var rt=new RenderTexture(960,720,24);var tex=new Texture2D(960,720,TextureFormat.RGB24,false);var active=RenderTexture.active;var target=camera.targetTexture;
            try{camera.targetTexture=rt;camera.Render();RenderTexture.active=rt;tex.ReadPixels(new Rect(0,0,960,720),0,0);tex.Apply();File.WriteAllBytes(Out+"/"+name+".png",tex.EncodeToPNG());}
            finally{camera.targetTexture=target;RenderTexture.active=active;rt.Release();UnityEngine.Object.DestroyImmediate(rt);UnityEngine.Object.DestroyImmediate(tex);}
        }
        static void TestTick()
        {
            if(!SessionState.GetBool(Key,false)||!EditorApplication.isPlaying||Time.frameCount==lastFrame)return;lastFrame=Time.frameCount;
            try
            {
                Require(EditorApplication.timeSinceStartup<deadline,"Timeout step="+step);
                if(Time.frameCount-heldFrame<12)return;
                MenuController.Instance?.Resume();var path=SceneManager.GetActiveScene().path;
                if(step==0)
                {
                    if(path!=Scenes+"day 1.unity")return;var e=Find<DayEffectProgression>();Require(e!=null&&e.CurrentLevel==0&&e.presentation.EffectStage==VisualStage.Normal,"New game did not clear effects");
                    var target=UnityEngine.Object.FindObjectsByType<InteractionTarget>(FindObjectsSortMode.None).Single(t=>t.stableId=="home.drug.use");
                    Require(target.TryInteract(false,out _)&&Find<PrototypeDayProgression>().DrugConsumed,"Actual day one consumption failed");
                    Require(e.CurrentLevel==1&&e.presentation.EffectStage==VisualStage.FirstUse,"Consumption did not enable level one");
                    firstState=e.presentation.CaptureEffects(VisualStage.FirstUse);e.RecordConsumption();Require(e.CurrentLevel==1,"Duplicate consumption increased level");
                    var player=Find<PlayerInteractor>();player.GetComponent<BlockoutFirstPerson>().enabled=false;
                    var observe=All(SceneManager.GetActiveScene()).Single(t=>t.name=="Mirror_ObservePoint");Place(player.transform,observe.position+Vector3.up*.04f);
                    report.AppendLine("PASS Day1 normal/new-game reset; actual package use enables existing FirstUse level 1 once.");step=1;heldFrame=Time.frameCount;
                }
                else if(step==1)
                {
                    var e=Find<DayEffectProgression>();SameEffect(e,firstState,1);e.presentation.TickPresentation(2);Capture(Find<PlayerInteractor>().view,"Day1_AfterUse");
                    MenuSettings.Set("VisualEffects",0);e.presentation.TickPresentation(1);
                    Require(e.presentation.RuntimeProfile.TryGet<FilmGrain>(out var g)&&g.intensity.value==0,"Comfort did not clear grain");
                    Require(e.presentation.RuntimeProfile.TryGet<ChromaticAberration>(out var ca)&&ca.intensity.value==0,"Comfort did not clear CA");MenuSettings.Set("VisualEffects",SessionState.GetFloat(Key+"Comfort",1));
                    var mirror=UnityEngine.Object.FindObjectsByType<InteractionTarget>(FindObjectsSortMode.None).Single(t=>t.stableId=="home.mirror");
                    Require(mirror.available&&mirror.TryInteract(false,out _),"Day one mirror transition blocked");step=2;
                }
                else if(step==2)
                {
                    if(path!=Scenes+"day 2.unity")return;SameEffect(Find<DayEffectProgression>(),firstState,1);step=3;heldFrame=Time.frameCount;
                }
                else if(step==3)
                {
                    var two=Find<DayTwoFlow>();if(two==null||two.CurrentStep!=DayTwoFlow.Step.Mirror)return;
                    var driver=two.player.GetComponent<BlockoutFirstPerson>();var animator=driver.GetComponentInChildren<Animator>();
                    Require(!two.firstPersonCamera.transform.IsChildOf(animator.transform),"Day two camera still follows animated head");
                    var relative=two.player.InverseTransformPoint(two.firstPersonCamera.transform.position);Require(Mathf.Abs(relative.y-1.62f)<.06f&&new Vector2(relative.x,relative.z).magnitude<.06f,"Day two eye position drifted: "+relative);
                    Require((two.firstPersonCamera.cullingMask&(1<<31))==0,"Own body clips into first-person camera");Capture(two.firstPersonCamera,"Day2_Start_Carried");
                    BedExit(driver);report.AppendLine("PASS Day2 starts with exact Day1 profile/strengths and level 1; independent 1.62m eye pivot; actual controller leaves bed.");
                    Require(two.mirror.TryInteract(false,out _),"Day two mirror failed");Place(two.player,two.breakfastPoint.position+Vector3.up*.04f);step=4;
                }
                else if(step==4)
                {
                    var two=Find<DayTwoFlow>();if(two.CurrentStep!=DayTwoFlow.Step.Search)return;
                    var clearance=two.player.GetComponent<BedStartClearance>();Require(clearance.bedColliders.All(c=>!Physics.GetIgnoreCollision(clearance.controller,c)),"Bed collision not restored after leaving");
                    Require(two.jewelry.TryInteract(false,out _)&&two.CurrentStep==DayTwoFlow.Step.ExitReady,"Jewelry sequence failed");
                    Place(two.player,two.exitPlane.position-two.exitPlane.forward*1.4f);Require(two.entrance.TryInteract(false,out _),"Exit failed");two.entrance.Tick(2);step=5;heldFrame=Time.frameCount;
                }
                else if(step==5)
                {
                    var two=Find<DayTwoFlow>();Require(two.CurrentStep==DayTwoFlow.Step.Exiting&&!two.firstPersonCamera.enabled&&two.exitCamera.enabled,"Exit camera cut failed");
                    int outputs=UnityEngine.Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None).Count(c=>c.name=="Retro world image"&&c.gameObject.activeInHierarchy);
                    Require(outputs==1,"Disabled first-person retro output obscures exit camera: "+outputs);Capture(two.exitCamera,"Day2_Exit_Camera");
                    Place(two.player,two.exitPlane.position+two.exitPlane.forward*2.2f+Vector3.up*.04f);report.AppendLine("PASS bed collision restored; Day2 camera cut has exactly one retro output and keeps correct exit flow.");step=6;
                }
                else if(step==6)
                {
                    if(path!=Scenes+"day 3.unity")return;SameEffect(Find<DayEffectProgression>(),firstState,1);step=7;
                }
                else if(step==7)
                {
                    var three=Find<DayThreeFlow>();if(three==null||three.CurrentStep!=DayThreeFlow.Step.LivingRoom)return;
                    SameEffect(Find<DayEffectProgression>(),firstState,1);Require(three.presentation.Stage==VisualStage.Search,"Story stage changed with carried visuals");
                    BedExit(three.player.GetComponent<BlockoutFirstPerson>());Place(three.player,three.livingRoomPoint.position+Vector3.up*.04f);step=8;
                }
                else if(step==8)
                {
                    var three=Find<DayThreeFlow>();if(three.CurrentStep!=DayThreeFlow.Step.ReturnToRoom)return;Place(three.player,three.bedroomPoint.position+Vector3.up*.04f);step=9;
                }
                else if(step==9)
                {
                    var f=Find<DayThreeFlow>();if(f.CurrentStep!=DayThreeFlow.Step.Searching)return;
                    Require(f.roomDoor.TryInteract(false,out _),"Room door failed");f.roomDoor.Tick(2);
                    foreach(var target in f.searchTargets)
                    {
                        var container=target.requiredContainer;if(container!=null&&!container.IsOpen){Require(container.TryInteract(false,out _),"Search container blocked");container.Tick(2);}
                        if(container==null||container.kind!=InteractionKind.Drawer)Require(target.TryInteract(false,out _),"Wardrobe search failed");
                    }
                    Require(f.SearchesCompleted==4&&f.CurrentStep==DayThreeFlow.Step.CollectPowder,"Four searches failed");
                    Require(f.powder.TryInteract(false,out _)&&f.CurrentStep==DayThreeFlow.Step.CloseAndLock,"Powder pickup failed");
                    Require(Find<DayEffectProgression>().CurrentLevel==1,"Merely taking powder increased effects");
                    Require(f.roomDoor.TryInteract(false,out _),"Door close failed");f.roomDoor.Tick(2);step=10;
                }
                else if(step==10)
                {
                    var f=Find<DayThreeFlow>();if(!f.roomDoor.CanToggleLock)return;
                    Require(f.roomDoor.TryInteract(true,out _)&&f.CurrentStep==DayThreeFlow.Step.Mirror,"F lock failed");
                    Require(f.mirror.TryInteract(false,out _)&&f.CurrentStep==DayThreeFlow.Step.Consume,"Mirror gate failed");
                    Require(f.powder.TryInteract(false,out _)&&f.CurrentStep==DayThreeFlow.Step.Blackout,"Actual day three consumption failed");
                    var e=Find<DayEffectProgression>();Require(e.CurrentLevel==2&&e.presentation.EffectStage==VisualStage.Search,"Day three use did not raise level");
                    strongState=e.presentation.CaptureEffects(VisualStage.Search);Require(strongState.glitch>firstState.glitch&&strongState.shake>firstState.shake,"Existing strong effects did not increase");
                    e.RecordConsumption();Require(e.CurrentLevel==2,"Day three consumption counted twice");e.presentation.TickPresentation(2);Capture(f.view,"Day3_AfterUse");
                    report.AppendLine("PASS Day3 retains level 1 before use; searches/taking package do not increase effects; real post-mirror consumption raises existing Search effects to level 2 once.");step=11;
                }
                else if(step==11)
                {
                    if(path!=Scenes+"day 4.unity")return;SameEffect(Find<DayEffectProgression>(),strongState,2);step=12;
                }
                else if(step==12)
                {
                    var four=Find<DayFourCrawlQte>();if(four==null||four.CurrentStage!=DayFourCrawlQte.Stage.Crawling)return;
                    SameEffect(Find<DayEffectProgression>(),strongState,2);Require(four.presentation.Stage==VisualStage.Collapse,"Day four story stage changed");
                    var bed=House(All(SceneManager.GetActiveScene())).Find("Interior/Bedroom_Bed").GetComponentsInChildren<Renderer>(true).First(r=>r.name=="Visual_Model").bounds;
                    Require(Vector2.Distance(new Vector2(four.startPoint.position.x,four.startPoint.position.z),new Vector2(bed.center.x,bed.center.z))<.15f,"Day four crawl does not start in bed centre");Capture(four.view,"Day4_Start_Carried");
                    for(int i=0;i<four.requiredPresses;i++)Require(four.Press(),"QTE press rejected");Require(four.Success,"QTE did not succeed");
                    report.AppendLine("PASS Day4 starts with exact Day3 profile/strengths, level 2 and bed-centred crawl; existing QTE succeeds.");step=13;
                }
                else if(step==13)
                {
                    if(!path.EndsWith("day 4 - Hospital.unity"))return;var p=Find<PhasePresentation>();Require(p!=null&&p.EffectStage==VisualStage.Hospital&&p.MirrorStrength==0,"Hospital inherited gameplay distortion");
                    report.AppendLine("PASS actual hospital transition clears gameplay distortion.");step=14;SceneManager.LoadScene(Scenes+"day 1.unity");
                }
                else if(step==14)
                {
                    if(path!=Scenes+"day 1.unity")return;var e=Find<DayEffectProgression>();if(e==null)return;
                    Require(e.CurrentLevel==0&&e.presentation.EffectStage==VisualStage.Normal,"New game leaked previous run's level 2");
                    report.AppendLine("PASS returning to Day1 resets previous level 2 in the same session; comfort zero clears distortion; total frames="+Time.frameCount);
                    File.WriteAllText(Out+"/PlayChecks.txt",report.ToString());EditorApplication.ExitPlaymode();
                }
            }
            catch(Exception e){File.WriteAllText(Out+"/PlayChecks.txt",report+"\nFAIL step="+step+": "+e);Debug.LogException(e);EditorApplication.ExitPlaymode();}
        }
    }
}
