using System;
using System.IO;
using System.Linq;
using Undertow.Interaction;
using Undertow.Player;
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
    public static class DayTwoPlayChecks
    {
        private const string Key="Undertow.DayTwoChecks";
        private static int step,lastFrame,finished;
        private static float stageTime;
        private static DayTwoFlow flow;
        private static Quaternion closed;
        private static Vector3 waitingPosition;
        private static double deadline;
        private static string expectedScenePath,loadedScenePath;
        private static float fadeAtFinish;
        private static bool controlsAtFinish;
        private static int loadCount;
        static DayTwoPlayChecks()
        {
            EditorApplication.update+=Tick;
            SceneManager.sceneLoaded+=OnSceneLoaded;
            if(File.Exists("Temp/UndertowDayTwoTest.request") &&
                !File.Exists("Temp/UndertowDayTwoRepair.request") &&
                !File.Exists("Temp/UndertowDayTwoGuidance.request") &&
                !File.Exists("Temp/UndertowDayTwoInsideCamera.request") &&
                !File.Exists("Temp/UndertowDayTwoNextScene.request")) EditorApplication.delayCall+=Start;
        }
        [MenuItem("Undertow/Progression/Check Yasir day-two flow in Play Mode")]
        public static void Start()
        {
            if(SessionState.GetBool(Key,false)) return;
            if(EditorApplication.isCompiling || EditorApplication.isUpdating)
            { EditorApplication.delayCall+=Start; return; }
            if(EditorApplication.isPlayingOrWillChangePlaymode) return;
            if(File.Exists("Temp/UndertowDayTwoTest.request")) File.Delete("Temp/UndertowDayTwoTest.request");
            var scene=SceneManager.GetSceneByPath(DayTwoSceneSetup.Path);
            if(!scene.isLoaded) throw new InvalidOperationException("Open day 2 before testing.");
            if(SceneManager.sceneCount!=1) { File.WriteAllText("Artifacts/DayTwoPlayChecks.txt","BLOCKED: other scenes are open; open only day 2 before testing."); return; }
            EditorSceneManager.SaveScene(scene);
            SessionState.SetBool(Key,true); SessionState.SetBool(Key+"Finished",false);
            SessionState.SetBool(Key+"Background",Application.runInBackground); Application.runInBackground=true;
            File.WriteAllText("Artifacts/DayTwoPlayChecks.txt","RUNNING: player-controlled exit and black fade before loading the Day 2 street scene.");
            EditorApplication.EnterPlaymode();
        }
        private static void OnSceneLoaded(Scene scene,LoadSceneMode mode)
        {
            if(SessionState.GetBool(Key,false) && scene.path==expectedScenePath)
            { loadedScenePath=scene.path; loadCount++; }
        }
        private static void Require(bool value,string message) { if(!value) throw new Exception(message); }
        private static void Place(Vector3 position)
        {
            var controller=flow.player.GetComponent<CharacterController>();
            controller.enabled=false; flow.player.position=position; controller.enabled=true; Physics.SyncTransforms();
        }
        private static void Tick()
        {
            if(!SessionState.GetBool(Key,false)) return;
            if(!EditorApplication.isPlaying)
            {
                if(!EditorApplication.isPlayingOrWillChangePlaymode)
                {
                    if(!SessionState.GetBool(Key+"Finished",false)) File.WriteAllText("Artifacts/DayTwoPlayChecks.txt","CANCELLED: Play Mode ended before checks finished.");
                    SessionState.SetBool(Key,false); Application.runInBackground=SessionState.GetBool(Key+"Background",false);
                }
                return;
            }
            if(Time.frameCount==lastFrame) return;
            lastFrame=Time.frameCount;
            try
            {
                if(deadline==0) deadline=EditorApplication.timeSinceStartup+45;
                Require(EditorApplication.timeSinceStartup<deadline,"Day-two check timed out at step "+step);
                if(!string.IsNullOrEmpty(expectedScenePath) && loadedScenePath==expectedScenePath)
                {
                    Require(step==5,"Another scene loaded before the closed-door completion.");
                    Require(finished==1 && loadCount==1,"Day end or scene load occurred more than once.");
                    Require(fadeAtFinish>=.999f,"Next scene loaded before the fade reached full black.");
                    Require(controlsAtFinish,"The camera shot disabled player movement before loading.");
                    File.WriteAllText("Artifacts/DayTwoPlayChecks.txt","PASS: E-only HUD; light/objective gates; one pickup/dust trace; INSIDE camera with player controls; waits for manual exit; door closes; full-black fade; one day-finished event; Day 2 street scene loaded once. Frames="+Time.frameCount);
                    Debug.Log("UNDERTOW_DAY_TWO_HOUSE_TO_STREET_PLAY_CHECKS_PASS");
                    SessionState.SetBool(Key+"Finished",true); EditorApplication.ExitPlaymode(); step=6;
                    return;
                }
                if(flow==null)
                {
                    flow=UnityEngine.Object.FindFirstObjectByType<DayTwoFlow>();
                    if(flow==null) return;
                    expectedScenePath=flow.nextScenePath;
                    Require(expectedScenePath==DayTwoSceneSetup.NextPath,"Day-two next scene is not the street sequence.");
                    flow.dayFinished.AddListener(()=>
                    {
                        finished++; fadeAtFinish=flow.fade!=null ? flow.fade.alpha : 0;
                        controlsAtFinish=flow.player.GetComponent<BlockoutFirstPerson>().enabled && flow.interactor.enabled;
                    });
                    closed=flow.entrance.movingPart.localRotation;
                }
                if(MenuController.Instance!=null && MenuController.BlocksGameplay) MenuController.Instance.Resume();
                if(step==0)
                {
                    if(flow.CurrentStep!=DayTwoFlow.Step.Mirror) return;
                    Require(flow.interactor.onlyInteractionKey,"Day two still displays text labels.");
                    Require(flow.guidanceGroups[0].activeSelf && !flow.guidanceGroups[1].activeSelf,"Mirror light is incorrect.");
                    Require(!flow.jewelry.TryInteract(false,out _),"Jewelry could be taken before breakfast.");
                    Require(!flow.entrance.TryInteract(false,out _),"Exit was usable before jewelry.");
                    Require(flow.mirror.TryInteract(false,out _),"Mirror interaction failed.");
                    Require(flow.CurrentStep==DayTwoFlow.Step.Breakfast,"Mirror did not unlock breakfast.");
                    Require(flow.guidanceGroups[1].activeSelf && !flow.guidanceGroups[0].activeSelf,"Breakfast light did not replace mirror light.");
                    Require(!flow.mirror.TryInteract(false,out _),"Mirror could retrigger the day flow.");
                    Place(flow.breakfastPoint.position+Vector3.up*.05f); step=1;
                }
                else if(step==1)
                {
                    if(flow.CurrentStep!=DayTwoFlow.Step.Search) return;
                    Require(flow.jewelry.TryInteract(false,out _),"Jewelry collection failed.");
                    Require(flow.jewelry.Collected && flow.CurrentStep==DayTwoFlow.Step.ExitReady,"Jewelry did not unlock exit.");
                    Require(flow.guidanceGroups[3].activeSelf && !flow.guidanceGroups[2].activeSelf,"Exit light did not replace jewelry light.");
                    Require(!flow.jewelry.TryInteract(false,out _),"Jewelry was collected twice.");
                    var trace=UnityEngine.Object.FindObjectsByType<PickupDustTrace>(FindObjectsSortMode.None).Single(t=>t.item==flow.jewelry);
                    trace.Refresh(); Require(trace.trace.activeSelf,"Pickup did not expose the dust trace.");
                    Place(flow.exitPlane.position-flow.exitPlane.forward*1.4f);
                    Require(flow.player.GetComponent<BlockoutFirstPerson>().enabled,"Wake-up did not return FPS controls.");
                    Require(flow.entrance.TryInteract(false,out _),"Exit interaction failed."); step=2;
                }
                else if(step==2)
                {
                    if(flow.CurrentStep!=DayTwoFlow.Step.Exiting) return;
                    Require(!flow.firstPersonCamera.enabled && flow.exitCamera.enabled,"Viewing camera did not switch.");
                    Require(Vector3.Dot(flow.exitCamera.transform.position-flow.exitPlane.position,flow.exitPlane.forward)<0,"Exit camera is not inside the house.");
                    Require(flow.player.GetComponent<BlockoutFirstPerson>().enabled && flow.interactor.enabled && flow.player.GetComponent<CharacterController>().enabled,"Camera cut took away player controls.");
                    waitingPosition=flow.player.position; stageTime=Time.time; step=3;
                }
                else if(step==3)
                {
                    if(Time.time-stageTime<.9f) return;
                    Require(flow.CurrentStep==DayTwoFlow.Step.Exiting && finished==0,"Day ended before player movement.");
                    var offset=flow.player.position-waitingPosition; offset.y=0;
                    Require(offset.sqrMagnitude<.01f,"Player was moved automatically during the camera shot.");
                    ScreenCapture.CaptureScreenshot("Artifacts/DayTwoExitCamera.png");
                    Place(flow.exitPlane.position+flow.exitPlane.forward*2.2f+Vector3.up*.05f); step=4;
                }
                else if(step==4)
                {
                    if(flow.CurrentStep!=DayTwoFlow.Step.Complete) return;
                    Require(Quaternion.Angle(flow.entrance.movingPart.localRotation,closed)<.5f,"Day ended before door closed.");
                    stageTime=Time.time; step=5;
                }
                // Step 5 waits for the actual SceneManager.sceneLoaded callback.
            }
            catch(Exception error)
            {
                File.WriteAllText("Artifacts/DayTwoPlayChecks.txt","FAIL step="+step+": "+error);
                Debug.LogException(error); SessionState.SetBool(Key+"Finished",true); EditorApplication.ExitPlaymode(); step=6;
            }
        }
    }
}
