using System;
using System.IO;
using System.Linq;
using Undertow.Interaction;
using Undertow.Presentation;
using Undertow.Progression;
using Undertow.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Undertow.EditorTools
{
    [InitializeOnLoad]
    public static class DayThreePlayChecks
    {
        private const string Key="Undertow.DayThreeChecks";
        private static DayThreeFlow flow;
        private static int step,frame,finishes,loads,holdFrame;
        private static Vector3 doorAimPosition,doorAimPoint;
        private static string loaded;
        private static float blackAtFinish;
        private static double deadline,pauseStarted;
        private static float pausedAlpha;
        static DayThreePlayChecks()
        {
            EditorApplication.update+=Tick;
            SceneManager.sceneLoaded+=(scene,mode)=>
            { if(SessionState.GetBool(Key,false) && scene.path==DayThreeSceneSetup.NextPath) { loaded=scene.path; loads++; } };
            if(File.Exists("Temp/UndertowDayThreeTest.request") && !File.Exists("Temp/UndertowDayThreeSetup.request")) EditorApplication.delayCall+=Start;
        }
        [MenuItem("Undertow/Progression/Check Yasir day 3 in Play Mode")]
        public static void Start()
        {
            if(SessionState.GetBool(Key,false)) return;
            if(EditorApplication.isCompiling || EditorApplication.isUpdating) { EditorApplication.delayCall+=Start; return; }
            if(EditorApplication.isPlayingOrWillChangePlaymode) return;
            if(File.Exists("Temp/UndertowDayThreeTest.request")) File.Delete("Temp/UndertowDayThreeTest.request");
            var scene=SceneManager.GetSceneByPath(DayThreeSceneSetup.ScenePath);
            if(!scene.isLoaded || SceneManager.sceneCount!=1) throw new InvalidOperationException("Open only Yasir/day 3 before its Play checks.");
            EditorSceneManager.SaveScene(scene);
            SessionState.SetFloat(Key+"Visual",MenuSettings.VisualEffects); SessionState.SetFloat(Key+"Effects",MenuSettings.Effects);
            SessionState.SetBool(Key+"Background",Application.runInBackground); Application.runInBackground=true;
            SessionState.SetBool(Key,true); SessionState.SetBool(Key+"Done",false);
            File.WriteAllText("Artifacts/DayThreePlayChecks.txt","RUNNING: day-three progression and day-four transition.");
            EditorApplication.EnterPlaymode();
        }
        private static void Require(bool value,string message) { if(!value) throw new Exception(message); }
        private static void RestoreSettings()
        { MenuSettings.Set("VisualEffects",SessionState.GetFloat(Key+"Visual",1)); MenuSettings.Set("Effects",SessionState.GetFloat(Key+"Effects",.8f)); }
        private static void Place(Vector3 position)
        {
            var controller=flow.player.GetComponent<CharacterController>(); controller.enabled=false;
            flow.player.position=position; controller.enabled=true; Physics.SyncTransforms();
        }
        private static void Tick()
        {
            if(!SessionState.GetBool(Key,false)) return;
            if(!EditorApplication.isPlaying)
            {
                if(!EditorApplication.isPlayingOrWillChangePlaymode)
                {
                    if(!SessionState.GetBool(Key+"Done",false)) File.WriteAllText("Artifacts/DayThreePlayChecks.txt","CANCELLED before completion.");
                    RestoreSettings(); Application.runInBackground=SessionState.GetBool(Key+"Background",false); SessionState.SetBool(Key,false);
                }
                return;
            }
            if(frame==Time.frameCount) return; frame=Time.frameCount;
            try
            {
                if(deadline==0) deadline=EditorApplication.timeSinceStartup+50;
                Require(EditorApplication.timeSinceStartup<deadline,"Day-three check timed out at step "+step+(flow==null ? "" : " containers: "+string.Join(",",flow.searchTargets.Select(t=>t.requiredContainer==null ? "none" : t.requiredContainer.stableId+" open="+t.requiredContainer.IsOpen+" moving="+t.requiredContainer.IsMoving))));
                if(loaded==DayThreeSceneSetup.NextPath)
                {
                    Require(step==8 && loads==1 && finishes==1 && blackAtFinish>=.999f,"Early/repeated scene load or incomplete blackout.");
                    RestoreSettings();
                    File.WriteAllText("Artifacts/DayThreePlayChecks.txt","PASS: living room then bedroom; gated unique searches; drawers count on full open without floor pickup; completed drawer lights off; wardrobe light on; mirror ray target; drawers spill; existing powder model; F lock on actual door after close; F prompt capture; mirror before consumption; stronger mirror and zero-effect setting; effects audio/mute; no first-day music; paused blackout; full black; one day 4 load. Frames="+frame);
                    Debug.Log("UNDERTOW_DAY_THREE_PLAY_CHECKS_PASS"); SessionState.SetBool(Key+"Done",true); EditorApplication.ExitPlaymode(); return;
                }
                if(flow==null)
                {
                    flow=UnityEngine.Object.FindFirstObjectByType<DayThreeFlow>(); if(flow==null) return;
                    flow.dayFinished.AddListener(()=>{ finishes++; blackAtFinish=flow.fade.alpha; });
                }
                if(step!=7 && MenuController.Instance!=null && MenuController.BlocksGameplay) MenuController.Instance.Resume();
                if(step==0)
                {
                    if(flow.CurrentStep!=DayThreeFlow.Step.LivingRoom) return;
                    Require(flow.player.GetComponent<Undertow.Interaction.PlayerInteractor>().onlyInteractionKey,"E-only setting missing.");
                    Require(flow.presentation.Stage==VisualStage.Search,"Wrong day-three presentation.");
                    Require(flow.soundscape.SoundCount==3,"Three sound layers were not prepared.");
                    Require(flow.previousMusic==null || !flow.previousMusic.isPlaying,"First-day music is playing.");
                    Require(!flow.mirror.TryInteract(false,out _) && !flow.powder.TryInteract(false,out _),"Late-day interactions were available early.");
                    Place(flow.livingRoomPoint.position+Vector3.up*.05f); step=1;
                }
                else if(step==1)
                {
                    if(flow.CurrentStep!=DayThreeFlow.Step.ReturnToRoom) return;
                    Require(flow.SearchesCompleted==0,"Search counted before returning to bedroom.");
                    Place(flow.bedroomPoint.position+Vector3.up*.05f); step=2;
                }
                else if(step==2)
                {
                    if(flow.CurrentStep!=DayThreeFlow.Step.Searching) return;
                    Place(new Vector3(-17.8f,.05f,-11.2f));
                    Require(flow.roomDoor.TryInteract(false,out _),"Bedroom door did not open for lock prerequisite check.");
                    foreach(var target in flow.searchTargets)
                        if(target.requiredContainer!=null && !target.requiredContainer.IsOpen && !target.requiredContainer.IsMoving)
                            Require(target.requiredContainer.TryInteract(false,out _),"Search container did not open.");
                    foreach(var spill in UnityEngine.Object.FindObjectsByType<SearchPhysicsSpill>(FindObjectsSortMode.None))
                        if(!spill.drawer.IsOpen && !spill.drawer.IsMoving) spill.drawer.TryInteract(false,out _);
                    step=3;
                }
                else if(step==3)
                {
                    if(flow.roomDoor.IsMoving || flow.searchTargets.Any(t=>t.requiredContainer!=null && !t.requiredContainer.IsOpen)) return;
                    Require(UnityEngine.Object.FindObjectsByType<SearchPhysicsSpill>(FindObjectsSortMode.None).Any(s=>s.HasSpilled),"Drawer contents did not spill.");
                    Require(flow.SearchesCompleted==2,"Fully opened drawers did not count without picking up floor props.");
                    Require(!flow.powderObject.activeSelf,"Powder appeared before wardrobe searches.");
                    Require(!flow.guidanceGroups[1].transform.Find(flow.searchTargets[0].stableId).gameObject.activeSelf,"Completed drawer light remained on.");
                    Require(!flow.guidanceGroups[1].transform.Find(flow.searchTargets[1].stableId).gameObject.activeSelf,"Second completed drawer light remained on.");
                    Require(flow.guidanceGroups[1].transform.Find(flow.searchTargets[2].stableId).gameObject.activeSelf,"Unfinished wardrobe light was hidden.");
                    Require(flow.searchTargets[2].TryInteract(false,out _),"First wardrobe search failed.");
                    Require(flow.SearchesCompleted==3 && !flow.powderObject.activeSelf,"Powder was revealed before all searches.");
                    Require(!flow.searchTargets[0].TryInteract(false,out _),"Repeated search was counted.");
                    Require(flow.searchTargets[3].TryInteract(false,out _),"Last search point failed.");
                    Require(flow.CurrentStep==DayThreeFlow.Step.CollectPowder && flow.powderObject.activeSelf,"Existing powder model not revealed.");
                    Require(flow.powder.visual!=null && flow.powder.visual.name=="pudrapaketi","Powder model was replaced with a placeholder.");
                    Require(flow.powder.TryInteract(false,out _) && flow.CurrentStep==DayThreeFlow.Step.CloseAndLock,"Powder could not be taken.");
                    Require(!flow.roomDoor.TryInteract(true,out _) && !flow.mirror.TryInteract(false,out _),"Door locked or mirror used before closing.");
                    Require(flow.roomDoor.TryInteract(false,out _),"Bedroom door could not close."); step=4;
                }
                else if(step==4)
                {
                    if(!flow.DoorClosed || flow.roomDoor.IsMoving) return;
                                        Require(flow.roomDoor.CanToggleLock,"Closed bedroom door does not offer F lock.");
                    Require(!flow.lockHandle.gameObject.activeSelf,"Old E lock proxy is still active.");
                    var doorPoint=flow.roomDoor.GetComponentsInChildren<Collider>().First(c=>c.enabled && c.gameObject.activeInHierarchy && c.GetComponentInParent<InteractionTarget>()==flow.roomDoor).bounds.center;
                    flow.view.transform.position=doorPoint+flow.roomDoor.movingPart.forward*1.2f+Vector3.up*.25f;
                    flow.view.transform.LookAt(doorPoint); Physics.SyncTransforms();
                    Require(flow.player.GetComponent<PlayerInteractor>().FindTarget()==flow.roomDoor,"Door F target is obstructed.");
                    doorAimPosition=flow.view.transform.position; doorAimPoint=doorPoint;
                    flow.player.GetComponent<Undertow.Player.BlockoutFirstPerson>().enabled=false;
                    EditorWindow.GetWindow(typeof(EditorWindow).Assembly.GetType("UnityEditor.GameView")).Focus();
                    Cursor.lockState=CursorLockMode.Locked; Cursor.visible=false;
                    holdFrame=Time.frameCount; step=41;
                }
                else if(step==41)
                {
                    flow.view.transform.position=doorAimPosition; flow.view.transform.LookAt(doorAimPoint);
                    Cursor.lockState=CursorLockMode.Locked;
                    if(Time.frameCount-holdFrame<12) return;
                    ScreenCapture.CaptureScreenshot("Artifacts/DayThreeFReady.png"); holdFrame=Time.frameCount; step=42;
                }
                else if(step==42)
                {
                    flow.view.transform.position=doorAimPosition; flow.view.transform.LookAt(doorAimPoint);
                    Cursor.lockState=CursorLockMode.Locked;
                    if(Time.frameCount-holdFrame<4) return;
                    Require(flow.roomDoor.TryInteract(true,out _) && flow.roomDoor.locked,"F lock action failed.");
                    Require(flow.CurrentStep==DayThreeFlow.Step.Mirror,"Lock did not unlock mirror.");
                    MenuSettings.Set("VisualEffects",0); MenuSettings.Set("Effects",0); step=5;
                }
                else if(step==5)
                {
                    Require(flow.mirrorEffect.AppliedDistortion<.001f,"Zero effect setting did not remove mirror distortion.");
                    Require(flow.soundscape.GetComponentsInChildren<AudioSource>().All(a=>a.volume<.001f),"Effects mute did not affect day-three sound layers.");
                    MenuSettings.Set("VisualEffects",1); MenuSettings.Set("Effects",SessionState.GetFloat(Key+"Effects",.8f)); step=6;
                }
                else if(step==6)
                {
                    Require(flow.mirrorEffect.AppliedDistortion>.85f,"Final mirror distortion was not intensified.");
                                        var mirrorPoint=flow.mirror.transform.position;
                    flow.view.transform.position=mirrorPoint+flow.mirrorEffect.transform.forward*1.2f+Vector3.up*.12f;
                    flow.view.transform.LookAt(mirrorPoint); Physics.SyncTransforms();
                    Require(flow.player.GetComponent<PlayerInteractor>().FindTarget()==flow.mirror,"Visible mirror does not resolve to its interaction target.");
                    Require(flow.mirror.TryInteract(false,out _) && flow.CurrentStep==DayThreeFlow.Step.Consume,"Mirror did not unlock object consumption.");
                    Require(flow.powder.TryInteract(false,out _) && flow.CurrentStep==DayThreeFlow.Step.Blackout,"Object did not start blackout.");
                    Require(flow.soundscape.GetComponentsInChildren<AudioSource>().All(a=>!a.isPlaying),"Blackout left ambient sounds playing.");
                    pausedAlpha=flow.fade.alpha; pauseStarted=EditorApplication.timeSinceStartup;
                    if(MenuController.Instance!=null) MenuController.Instance.Pause(); step=7;
                }
                else if(step==7)
                {
                    if(EditorApplication.timeSinceStartup-pauseStarted<.3) return;
                    Require(Mathf.Abs(flow.fade.alpha-pausedAlpha)<.001f && !flow.NextSceneLoadStarted,"Blackout advanced while paused.");
                    if(MenuController.Instance!=null) MenuController.Instance.Resume(); RestoreSettings(); step=8;
                }
            }
            catch(Exception error)
            {
                RestoreSettings(); File.WriteAllText("Artifacts/DayThreePlayChecks.txt","FAIL step="+step+": "+error);
                Debug.LogException(error); SessionState.SetBool(Key+"Done",true); EditorApplication.ExitPlaymode();
            }
        }
    }
}
