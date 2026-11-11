using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Undertow.Interaction;
using Undertow.UI;

namespace Undertow.EditorTools
{
    [InitializeOnLoad]
    public static class MenuChecks
    {
        [Serializable] private sealed class Saved { public string key; public bool exists; public float value; }
        [Serializable] private sealed class Snapshot { public Saved[] entries; }
        private static int stage, frames;
        private static double deadline;
        private static string gamePath;
        static MenuChecks() { EditorApplication.update+=Tick; }
        public static void Start()
        {
            EditorSceneManager.OpenScene(BuildMenuUI.MainScene);
            var snapshot=new Snapshot { entries=new[]{"Master","Music","Effects","VisualEffects"}.Select(k=>new Saved{
                key=MenuSettings.Prefix+k,exists=PlayerPrefs.HasKey(MenuSettings.Prefix+k),value=PlayerPrefs.GetFloat(MenuSettings.Prefix+k)}).ToArray() };
            SessionState.SetString("UndertowMenuSettingsBackup",JsonUtility.ToJson(snapshot));
            SessionState.SetBool("UndertowMenuChecks",true);
            Debug.Log("MENU_CHECK_START");
            EditorApplication.EnterPlaymode();
        }
        private static void Require(bool value,string message) {if(!value)throw new Exception(message);}
        private static void Click(GameObject panel,string name) => panel.transform.Find(name).GetComponent<Button>().onClick.Invoke();
        private static void RestoreSettings()
        {
            var json=SessionState.GetString("UndertowMenuSettingsBackup","");if(string.IsNullOrEmpty(json))return;
            foreach(var item in JsonUtility.FromJson<Snapshot>(json).entries)
                if(item.exists)PlayerPrefs.SetFloat(item.key,item.value);else PlayerPrefs.DeleteKey(item.key);
            MenuSettings.Apply();MenuSettings.Save();SessionState.EraseString("UndertowMenuSettingsBackup");
        }
        private static void Tick()
        {
            if(!SessionState.GetBool("UndertowMenuChecks",false)) return;
            Application.runInBackground=true;
            if(EditorApplication.isPaused) { Debug.Log("MENU_CHECK_RESUME_EDITOR_PAUSE"); EditorApplication.isPaused=false; }
            EditorApplication.QueuePlayerLoopUpdate();
            if(deadline==0)deadline=EditorApplication.timeSinceStartup+120;
            if(EditorApplication.timeSinceStartup>deadline) {Finish(new Exception("Menu test timeout"));return;}
            if(!EditorApplication.isPlaying) return;
            if(++frames==1)Debug.Log("MENU_CHECK_STAGE "+stage+" scene="+SceneManager.GetActiveScene().path+" instance="+(MenuController.Instance!=null)+" frame="+Time.frameCount);
            if(frames<12) return;
            var menu=MenuController.Instance;if(menu==null)return;
            try
            {
                switch(stage)
                {
                    case 0:
                        Require(SceneManager.GetActiveScene().path==BuildMenuUI.MainScene,"Wrong startup scene");
                        Require(menu.CurrentPage==MenuController.Page.Home && MenuController.BlocksGameplay,"Home not active");
                        CheckButtons(menu.homePanel,5); Capture("Home",menu);
                        Click(menu.homePanel,"Sound");Next();break;
                    case 1:
                        Require(menu.CurrentPage==MenuController.Page.Sound && !menu.displayPanel.activeInHierarchy,"Direct Sound button failed");
                        CheckButtons(menu.soundPanel,1);Next();break;
                    case 2:
                        menu.masterSlider.value=.4f;menu.musicSlider.value=.3f;menu.effectsSlider.value=.7f;
                        Require(Mathf.Abs(AudioListener.volume-.4f)<.001f && Mathf.Abs(MenuSettings.Music-.3f)<.001f,"Audio sliders not connected");
                        Capture("Sound",menu);Click(menu.soundPanel,"Back");Require(menu.CurrentPage==MenuController.Page.Home,"Sound back navigation failed");Click(menu.homePanel,"Display");Next();break;
                    case 3:
                        Require(menu.CurrentPage==MenuController.Page.Display && !menu.soundPanel.activeInHierarchy,"Direct Display button failed");
                        string before=menu.fullscreenValue.text;Click(menu.displayPanel,"Fullscreen");Require(menu.fullscreenValue.text!=before,"Fullscreen toggle failed");
                        Click(menu.displayPanel,"Next");Click(menu.displayPanel,"Previous");
                        menu.visualSlider.value=0f;Require(MenuSettings.VisualEffects==0,"Comfort preference failed");
                        CheckButtons(menu.displayPanel,5);Capture("Display",menu);
                        Click(menu.displayPanel,"Back");Require(menu.CurrentPage==MenuController.Page.Home,"Display back navigation failed");Click(menu.homePanel,"Credits");Next();break;
                    case 4:
                        Require(menu.CurrentPage==MenuController.Page.Credits,"Credits failed");CheckButtons(menu.creditsPanel,1);Capture("Credits",menu);
                        Click(menu.creditsPanel,"Back");gamePath=menu.gameScene;Require(Application.CanStreamedLevelBeLoaded(gamePath),"Gameplay scene not in active build list");Click(menu.homePanel,"Play");Next();break;
                    case 5:
                        if(SceneManager.GetActiveScene().path!=gamePath)return;
                        var intro=UnityEngine.Object.FindFirstObjectByType<Undertow.Progression.DayOneIntro>();
                        if(intro && intro.IsPlaying) {menu.Resume();return;}
                        menu.Resume();
                        Require(menu.gameplay && !MenuController.BlocksGameplay && Time.timeScale==1,"Gameplay blocked after loading");
                        if(gamePath==BuildInteractionBlockout.ScenePath) CheckComfort(0f);
                        var sources=UnityEngine.Object.FindObjectsByType<SettingsAudioSource>(FindObjectsSortMode.None);
                        Require(sources.Length==2,"Audio channels missing");
                        foreach(var source in sources)
                            Require(Mathf.Abs(source.GetComponent<AudioSource>().volume-(source.channel==SettingsAudioSource.Channel.Music?.3f:.7f))<.001f,"Audio channel gain wrong");
                        menu.Pause();Next();break;
                    case 6:
                        Require(menu.CurrentPage==MenuController.Page.Pause && Time.timeScale==0 && AudioListener.pause && MenuController.BlocksGameplay,"Pause state failed");
                        Require(Cursor.lockState==CursorLockMode.None,"Pause cursor still captured");
                        CheckButtons(menu.pausePanel);Capture("Pause",menu);
                        Click(menu.pausePanel,"Resume");Require(Time.timeScale==1 && !AudioListener.pause && !MenuController.BlocksGameplay,"Resume failed");
                        menu.Pause();Click(menu.pausePanel,"MainMenu");Next();break;
                    case 7:
                        if(SceneManager.GetActiveScene().path!=BuildMenuUI.MainScene)return;
                        Require(Time.timeScale==1 && !AudioListener.pause,"Pause leaked into main menu");
                        Require(UnityEngine.Object.FindObjectsByType<MenuController>(FindObjectsSortMode.None).Length==1 && UnityEngine.Object.FindObjectsByType<EventSystem>(FindObjectsSortMode.None).Length==1,"Duplicate menu or EventSystem");
                        menu.OpenSound();Require(Mathf.Abs(menu.masterSlider.value-.4f)<.001f,"Settings lost on scene return");
                        menu.SetVisual(1f);menu.Back();menu.Play();Next();break;
                    case 8:
                        if(SceneManager.GetActiveScene().path!=gamePath)return;
                        var replayIntro=UnityEngine.Object.FindFirstObjectByType<Undertow.Progression.DayOneIntro>();
                        if(replayIntro && replayIntro.IsPlaying) {menu.Resume();return;}
                        menu.Resume();if(gamePath==BuildInteractionBlockout.ScenePath) CheckComfort(1f);
                        Require(!UnityEngine.Object.FindObjectsByType<InteractionTarget>(FindObjectsSortMode.None).Single(t=>t.stableId=="home.jewelry").Collected,"New game did not reset pickup");
                        Debug.Log("MENU_PLAY_CHECKS_PASS: button wiring, all pages, audio gains, comfort 0/1, pause/resume, scene round-trip, preference reload, no duplicate UI.");
                        Finish(null);break;
                }
            }
            catch(Exception e) {Finish(e);}
        }
        private static void Next() {stage++;frames=0;}
        private static void CheckButtons(GameObject panel,int? expected=null)
        {
            var buttons=panel.GetComponentsInChildren<Button>();if(expected.HasValue)Require(buttons.Length==expected.Value,"Wrong button count: "+panel.name);
            foreach(var button in buttons)
            {
                Require(button.interactable && button.onClick.GetPersistentEventCount()>0,"Unwired button "+button.name);
                Require(button.onClick.GetPersistentTarget(0)!=null,"Missing button target "+button.name);
            }
        }
        private static void CheckComfort(float intensity)
        {
            var volume=Camera.main.transform.Find("Camera_DarkTrial").GetComponent<Volume>();
            Require(volume.profile.TryGet<FilmGrain>(out var grain) && volume.sharedProfile.TryGet<FilmGrain>(out var original),"Missing grain profile");
            volume.sharedProfile.TryGet<FilmGrain>(out var baseline);
            Require(Mathf.Abs(grain.intensity.value-baseline.intensity.value*intensity)<.001f,"Comfort intensity not applied");
            Require(Mathf.Abs(baseline.intensity.value-.26f)<.001f,"Authored profile was modified");
        }
        private static void Capture(string name,MenuController menu)
        {
            if(SystemInfo.graphicsDeviceType==UnityEngine.Rendering.GraphicsDeviceType.Null) return;
            var canvas=menu.GetComponent<Canvas>();var camera=Camera.main;
            var oldMode=canvas.renderMode;var oldCamera=canvas.worldCamera;var oldTarget=camera.targetTexture;
            var rt=new RenderTexture(1280,720,24);
            canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=camera;canvas.planeDistance=.5f;camera.targetTexture=rt;
            Canvas.ForceUpdateCanvases();camera.Render();camera.Render();RenderTexture.active=rt;
            var image=new Texture2D(1280,720,TextureFormat.RGB24,false);image.ReadPixels(new Rect(0,0,1280,720),0,0);image.Apply();
            Directory.CreateDirectory("Artifacts/MenuPlayPreview");File.WriteAllBytes("Artifacts/MenuPlayPreview/"+name+".png",image.EncodeToPNG());
            RenderTexture.active=null;camera.targetTexture=oldTarget;canvas.renderMode=oldMode;canvas.worldCamera=oldCamera;
            UnityEngine.Object.Destroy(image);UnityEngine.Object.Destroy(rt);
        }
        private static void Finish(Exception error)
        {
            SessionState.SetBool("UndertowMenuChecks",false);RestoreSettings();
            if(error!=null)Debug.LogException(error);EditorApplication.Exit(error==null?0:1);
        }
    }
}
