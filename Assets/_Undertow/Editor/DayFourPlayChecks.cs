using System;
using System.IO;
using System.Linq;
using Undertow.Endings;
using Undertow.Progression;
using Undertow.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering.Universal;

namespace Undertow.EditorTools
{
    [InitializeOnLoad]
    public static class DayFourPlayChecks
    {
        private const string Key="Undertow.DayFourChecks";
        private static DayFourCrawlQte flow;
        private static DayFourEnding ending;
        private static int frame,step,scenario,resolved,loads,hospitalLoads,emptyLoads,menuLoads,captureFrame;
        private static float blackAtLoad,pausedRemaining;
        private static Vector3 pausedCamera;
        private static Quaternion pausedRotation;
        private static double deadline,pauseStarted;
        private static bool qtePaused,finalPaused,windowCaptured,captionCaptured;
        private static string loaded;
        static DayFourPlayChecks()
        {
            EditorApplication.update+=Tick;
            SceneManager.sceneLoaded+=(scene,mode)=>
            {
                if(!SessionState.GetBool(Key,false)) return;
                loaded=scene.path;
                if(scene.path==DayFourSceneSetup.HospitalPath) hospitalLoads++;
                if(scene.path==DayFourSceneSetup.EmptyChairPath) emptyLoads++;
                if(scene.path=="Assets/_Undertow/Scenes/Game/MainMenu.unity") menuLoads++;
            };
            if(File.Exists("Temp/UndertowDayFourTest.request") && !File.Exists("Temp/UndertowDayFourSetup.request") && !File.Exists("Temp/UndertowDayFourPresentation.request")) EditorApplication.delayCall+=Start;
        }
        [MenuItem("Undertow/Progression/Check Yasir day 4 and both endings")]
        public static void Start()
        {
            if(SessionState.GetBool(Key,false)) return;
            if(EditorApplication.isCompiling || EditorApplication.isUpdating) { EditorApplication.delayCall+=Start; return; }
            if(EditorApplication.isPlayingOrWillChangePlaymode) return;
            var scene=SceneManager.GetSceneByPath(DayFourSceneSetup.ScenePath);
            if(!scene.isLoaded || SceneManager.sceneCount!=1) throw new InvalidOperationException("Open only Yasir day 4 before its Play check.");
            File.Delete("Temp/UndertowDayFourTest.request"); EditorSceneManager.SaveScene(scene);
            SessionState.SetFloat(Key+"Visual",MenuSettings.VisualEffects); SessionState.SetFloat(Key+"Effects",MenuSettings.Effects);
            SessionState.SetBool(Key+"Background",Application.runInBackground); Application.runInBackground=true;
            SessionState.SetBool(Key,true); SessionState.SetBool(Key+"Done",false);
            File.WriteAllText("Artifacts/DayFourPlayChecks.txt","RUNNING: QTE success, failure, both finals and menu return.");
            EditorApplication.EnterPlaymode();
        }
        private static void Require(bool value,string message) { if(!value) throw new Exception(message); }
        private static void Restore()
        { MenuSettings.Set("VisualEffects",SessionState.GetFloat(Key+"Visual",1)); MenuSettings.Set("Effects",SessionState.GetFloat(Key+"Effects",.8f)); }
        private static void Tick()
        {
            if(!SessionState.GetBool(Key,false)) return;
            if(!EditorApplication.isPlaying)
            {
                if(!EditorApplication.isPlayingOrWillChangePlaymode)
                {
                    if(!SessionState.GetBool(Key+"Done",false)) File.WriteAllText("Artifacts/DayFourPlayChecks.txt","CANCELLED before completion.");
                    Restore(); Application.runInBackground=SessionState.GetBool(Key+"Background",false); SessionState.SetBool(Key,false);
                }
                return;
            }
            if(frame==Time.frameCount) return; frame=Time.frameCount;
            try
            {
                if(deadline==0) deadline=EditorApplication.timeSinceStartup+180;
                Require(EditorApplication.timeSinceStartup<deadline,"Day-four check timed out at step "+step+" scenario="+scenario);
                if(step!=2 && step!=12 && MenuController.Instance!=null && MenuController.BlocksGameplay) MenuController.Instance.Resume();
                if(step==0)
                {
                    flow=UnityEngine.Object.FindFirstObjectByType<DayFourCrawlQte>(); if(flow==null) return;
                    flow.Resolved+=result=>{ Require(result==(scenario==0),"Wrong QTE result."); resolved++; };
                    flow.EndingLoadRequested+=result=>{ blackAtLoad=flow.fade.alpha; loads++; };
                    Require(!flow.Press(),"QTE accepts input during waking.");
                    Require(flow.key==UnityEngine.InputSystem.Key.Space && flow.requiredPresses>=1 && flow.durationSeconds>0,"Invalid inherited QTE settings.");
                    step=1;
                }
                else if(step==1)
                {
                    if(flow.CurrentStage!=DayFourCrawlQte.Stage.Crawling) return;
                    Require(UnityEngine.Object.FindObjectsByType<Undertow.Player.BlockoutFirstPerson>(FindObjectsSortMode.None).All(p=>!p.enabled),"FPS input is active during crawl.");
                    Require(flow.qteHud.alpha>.99f && flow.keyText.text=="SPACE","QTE key HUD is hidden.");
                    Require(UnityEngine.Object.FindObjectsByType<AudioListener>(FindObjectsSortMode.None).Count(a=>a.enabled)==1,"Crawl has multiple listeners.");
                    if(scenario==0 && !qtePaused)
                    {
                        pausedRemaining=flow.Remaining; pausedCamera=flow.view.transform.position; pauseStarted=EditorApplication.timeSinceStartup;
                        MenuController.Instance.Pause(); qtePaused=true; step=2;
                    }
                    else { captureFrame=frame; step=3; }
                }
                else if(step==2)
                {
                    if(EditorApplication.timeSinceStartup-pauseStarted<.3) return;
                    Require(Mathf.Abs(flow.Remaining-pausedRemaining)<.001f && Vector3.Distance(pausedCamera,flow.view.transform.position)<.001f,"Paused QTE moved or used time.");
                    Require(!flow.Press(),"QTE accepted paused press."); MenuController.Instance.Resume();
                    MenuSettings.Set("VisualEffects",0); flow.presentation.Evaluate(100);
                    Require(flow.presentation.RuntimeProfile.TryGet<ChromaticAberration>(out var chromatic) && chromatic.intensity.value<.001f,"Zero visual effect setting failed.");
                    MenuSettings.Set("Effects",0); Require(flow.soundscape.GetComponentsInChildren<AudioSource>().All(a=>a.volume<.001f),"QTE sound ignores Effects mute.");
                    Restore(); captureFrame=frame; step=3;
                }
                else if(step==3)
                {
                    if(frame-captureFrame<3) return;
                    if(scenario==0) ScreenCapture.CaptureScreenshot("Artifacts/DayFourQteHud.png");
                    if(scenario==0) step=4;
                    else { Require(flow.Press(),"Failure route did not accept first crawl press."); step=5; }
                }
                else if(step==4)
                {
                    if(flow.CurrentStage==DayFourCrawlQte.Stage.Crawling) { Require(flow.Press(),"Crawl press rejected."); return; }
                    Require(flow.Success && resolved==1 && !flow.Press(),"Success repeated or not resolved once."); step=5;
                }
                else if(step==5)
                {
                    if(scenario==1 && flow!=null && flow.CurrentStage==DayFourCrawlQte.Stage.Blackout)
                        Require(!flow.Success && resolved==1 && !flow.Press(),"Timeout result incorrect.");
                    string target=scenario==0 ? DayFourSceneSetup.HospitalPath : DayFourSceneSetup.EmptyChairPath;
                    if(loaded!=target) return;
                    Require(loads==1 && blackAtLoad>=.999f,"Ending loaded before full black or more than once.");
                    ending=UnityEngine.Object.FindFirstObjectByType<DayFourEnding>(); Require(ending!=null,"Final cinematic missing.");
                    Require(!ending.ReturnToMenu(),"Final can be skipped before it starts.");
                    Require(UnityEngine.Object.FindObjectsByType<AudioListener>(FindObjectsSortMode.None).Count(a=>a.enabled)==1,"Final has multiple listeners.");
                    step=10;
                }
                else if(step==10)
                {
                    if(scenario==0 && ending.CurrentShot==DayFourEnding.Shot.Window && Quaternion.Angle(ending.view.transform.rotation,ending.windowView.rotation)<1 && !windowCaptured)
                    { ScreenCapture.CaptureScreenshot("Artifacts/DayFourHospitalRuntime.png"); windowCaptured=true; }
                    if(scenario==0 && ending.CurrentShot==DayFourEnding.Shot.Window && !finalPaused)
                    {
                        pausedRotation=ending.view.transform.rotation; pausedCamera=ending.view.transform.position; pauseStarted=EditorApplication.timeSinceStartup;
                        MenuController.Instance.Pause(); finalPaused=true; step=12; return;
                    }
                    if(scenario==1 && ending.CurrentShot==DayFourEnding.Shot.Caption && !captionCaptured)
                    { Require(ending.caption.text=="O sabah aynanın karşısına kimse geçmedi.","Wrong final quote."); ScreenCapture.CaptureScreenshot("Artifacts/DayFourEmptyChairRuntime.png"); captionCaptured=true; }
                    if(!ending.Complete) return;
                    Require(ending.fade.alpha>=.999f && ending.endKey.text=="ENTER","Ending did not close to black with return key.");
                    if(scenario==0)
                    {
                        Require(GameObject.Find("Window_Bird_StandIn")==null,"Removed bird remains in hospital final.");
                        Require(Quaternion.Angle(ending.view.transform.rotation,ending.ceilingView.rotation)<.1f,"Hospital view did not return to ceiling.");
                        Require(ending.ReturnToMenu() && !ending.ReturnToMenu(),"Menu return is missing or repeated."); step=20;
                    }
                    else
                    {
                        Require(hospitalLoads==1 && emptyLoads==1 && menuLoads==1 && captionCaptured && windowCaptured,"A branch or final shot was not visited.");
                        Require(ending.ReturnToMenu(),"Failure ending did not offer return."); step=21;
                    }
                }
                else if(step==12)
                {
                    if(EditorApplication.timeSinceStartup-pauseStarted<.3) return;
                    Require(Vector3.Distance(ending.view.transform.position,pausedCamera)<.001f && Quaternion.Angle(ending.view.transform.rotation,pausedRotation)<.01f,"Paused final still moved.");
                    MenuController.Instance.Resume(); step=10;
                }
                else if(step==20)
                {
                    if(loaded!="Assets/_Undertow/Scenes/Game/MainMenu.unity") return;
                    scenario=1; step=0; flow=null; ending=null; resolved=loads=0; blackAtLoad=0;
                    SceneManager.LoadSceneAsync(DayFourSceneSetup.ScenePath,LoadSceneMode.Single);
                }
                else if(step==21)
                {
                    if(loaded!="Assets/_Undertow/Scenes/Game/MainMenu.unity" || menuLoads!=2) return;
                    Restore(); File.WriteAllText("Artifacts/DayFourPlayChecks.txt","PASS: wake gating; Space crawl; pause freezes time/input/camera; zero visual effects; Effects mute; success and timeout resolve once; full black before each actual ending load; hospital window/pause/ceiling return without bird; empty chair quote; both final blackouts and menu returns. Frames="+frame);
                    Debug.Log("UNDERTOW_DAY_FOUR_PLAY_CHECKS_PASS"); SessionState.SetBool(Key+"Done",true); EditorApplication.ExitPlaymode();
                }
            }
            catch(Exception error)
            {
                Restore(); File.WriteAllText("Artifacts/DayFourPlayChecks.txt","FAIL step="+step+" scenario="+scenario+": "+error); Debug.LogException(error);
                SessionState.SetBool(Key+"Done",true); EditorApplication.ExitPlaymode();
            }
        }
    }
}