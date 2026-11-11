using System;
using Undertow.Presentation;
using Undertow.UI;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace Undertow.Progression
{
    [DefaultExecutionOrder(-20)]
    public sealed class DayFourCrawlQte : MonoBehaviour
    {
        public enum Stage { Waking, Crawling, Blackout, Finished }
        public Camera view;
        public Transform startPoint, doorPoint;
        public PhasePresentation presentation;
        public DayThreeSoundscape soundscape;
        public AudioSource heartbeat;
        public CanvasGroup fade, qteHud;
        public RectTransform timeFill, progressFill;
        public UnityEngine.UI.Text keyText;
        public Key key=Key.Space;
        [Min(1)] public int requiredPresses=8;
        [Min(.1f)] public float durationSeconds=6;
        public string successScene, failureScene;
        public Stage CurrentStage { get; private set; }
        public int Presses { get; private set; }
        public float Remaining { get; private set; }
        public bool Success { get; private set; }
        public bool LoadStarted { get; private set; }
        public event Action<bool> Resolved;
        public event Action<bool> EndingLoadRequested;
        private float stageTime, motionTime;
        private Vector3 cameraPosition;
        private void Start()
        {
            if(view==null || startPoint==null || doorPoint==null || fade==null || qteHud==null)
            { Debug.LogError("DayFourCrawlQte references are incomplete.",this); enabled=false; return; }
            Presses=0; Remaining=Mathf.Max(.1f,durationSeconds); CurrentStage=Stage.Waking;
            cameraPosition=startPoint.position; view.transform.position=cameraPosition;
            view.transform.LookAt(doorPoint.position+Vector3.up*.22f);
            fade.alpha=1; qteHud.alpha=0;
            if(keyText!=null) keyText.text=key==Key.Space ? "SPACE" : key.ToString().ToUpperInvariant();
            presentation?.SetStage(VisualStage.Collapse); UpdateBars();
        }
        private void Update()
        {
            Tick(Time.deltaTime);
            if(CurrentStage==Stage.Crawling && Application.isFocused && Keyboard.current!=null && Keyboard.current[key].wasPressedThisFrame)
                Press();
        }
        public bool Press()
        {
            if(CurrentStage!=Stage.Crawling || MenuController.BlocksGameplay || Time.timeScale<=0 || Remaining<=0) return false;
            Presses=Mathf.Min(Presses+1,Mathf.Max(1,requiredPresses)); UpdateBars();
            if(Presses>=Mathf.Max(1,requiredPresses)) Resolve(true);
            return true;
        }
        public void Tick(float delta)
        {
            if(MenuController.BlocksGameplay || Time.timeScale<=0 || delta<=0) return;
            stageTime+=delta; motionTime+=delta;
            if(CurrentStage==Stage.Waking)
            {
                fade.alpha=1-Mathf.Clamp01(stageTime/2);
                if(stageTime>=2) { CurrentStage=Stage.Crawling; stageTime=0; qteHud.alpha=1; }
            }
            else if(CurrentStage==Stage.Crawling)
            {
                Remaining=Mathf.Max(0,Remaining-delta); UpdateBars();
                if(Remaining<=0) Resolve(false);
            }
            else if(CurrentStage==Stage.Blackout)
            {
                fade.alpha=Mathf.Clamp01(stageTime/2.2f);
                if(stageTime>=2.2f && !LoadStarted)
                {
                    fade.alpha=1; LoadStarted=true; CurrentStage=Stage.Finished;
                    string path=Success ? successScene : failureScene;
                    if(!Application.CanStreamedLevelBeLoaded(path)) { Debug.LogError("Day-four ending missing from Build Settings: "+path,this); return; }
                    EndingLoadRequested?.Invoke(Success);
                    SceneManager.LoadSceneAsync(path,LoadSceneMode.Single);
                }
            }
        }
        private void LateUpdate()
        {
            if(view==null || startPoint==null || doorPoint==null || MenuController.BlocksGameplay || Time.timeScale<=0) return;
            float progress=(float)Presses/Mathf.Max(1,requiredPresses);
            Vector3 goal=Vector3.Lerp(startPoint.position,doorPoint.position,progress);
            cameraPosition=Vector3.Lerp(cameraPosition,goal,1-Mathf.Exp(-Time.deltaTime*7));
            float comfort=MenuSettings.VisualEffects;
            view.transform.position=cameraPosition+Vector3.up*(Mathf.Sin(motionTime*4)*.012f*comfort);
            var rotation=Quaternion.LookRotation(doorPoint.position+Vector3.up*.22f-cameraPosition);
            float collapse=CurrentStage==Stage.Blackout ? Mathf.Clamp01(stageTime/2.2f) : 0;
            view.transform.rotation=rotation*Quaternion.Euler(0,0,(Mathf.Sin(motionTime*2)*1.3f+collapse*12)*comfort);
            if(presentation!=null) presentation.glitchIntensity=.55f+.45f*(1-Remaining/Mathf.Max(.1f,durationSeconds));
        }
        private void Resolve(bool success)
        {
            if(CurrentStage!=Stage.Crawling) return;
            Success=success; CurrentStage=Stage.Blackout; stageTime=0; qteHud.alpha=0;
            soundscape?.StopSounds(); heartbeat?.Stop(); Resolved?.Invoke(success);
        }
        private void UpdateBars()
        {
            if(timeFill!=null) timeFill.anchorMax=new Vector2(Mathf.Clamp01(Remaining/Mathf.Max(.1f,durationSeconds)),1);
            if(progressFill!=null) progressFill.anchorMax=new Vector2((float)Presses/Mathf.Max(1,requiredPresses),1);
        }
    }
}
