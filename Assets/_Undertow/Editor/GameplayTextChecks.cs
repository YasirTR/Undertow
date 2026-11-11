using System;
using System.IO;
using System.Linq;
using Undertow.Presentation;
using Undertow.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[InitializeOnLoad]
public static class GameplayTextChecks
{
    const string Key="Undertow.GameplayTextChecks", Output="Artifacts/GameplayTextChecks";
    static readonly string[] Paths={"Assets/_Undertow/Scenes/Game/MainMenu.unity","Assets/_Undertow/Scenes/Sandbox/Yasir/day 1.unity","Assets/_Undertow/Scenes/Sandbox/Yasir/day 2.unity","Assets/_Undertow/Scenes/Sandbox/Yasir/day 3.unity","Assets/_Undertow/Scenes/Sandbox/Yasir/day 4.unity"};
    static int index,frame,stage;static double deadline;
    static T[] All<T>()where T:Component=>SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<T>(true)).ToArray();
    static GameplayTextChecks(){EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=State;}
    static void Require(bool value,string message){if(!value)throw new Exception(message);}
    static void Tick()
    {
        try
        {
            if(!EditorApplication.isPlayingOrWillChangePlaymode&&!EditorApplication.isCompiling&&!EditorApplication.isUpdating&&File.Exists("Temp/GameplayTextChecks.test"))
            {
                File.Delete("Temp/GameplayTextChecks.test");Directory.CreateDirectory(Output);
                Require(Enumerable.Range(0,SceneManager.sceneCount).All(i=>!SceneManager.GetSceneAt(i).isDirty),"Unsaved user scene preserved");
                SessionState.SetString(Key+"Return",SceneManager.GetActiveScene().path);SessionState.SetBool(Key+"Background",Application.runInBackground);
                SessionState.SetBool(Key,true);Application.runInBackground=true;EditorSceneManager.OpenScene(Paths[0],OpenSceneMode.Single);EditorApplication.EnterPlaymode();
            }
            if(!SessionState.GetBool(Key,false)||!EditorApplication.isPlaying)return;
            Require(EditorApplication.timeSinceStartup<deadline,"Test timeout");
            if(SceneManager.GetActiveScene().path!=Paths[index]||Time.frameCount-frame<15)return;
            MenuController.Instance?.Resume();
            if(stage==0)
            {
                var labels=All<TextMesh>().Where(t=>t.name.StartsWith("Label_")).ToArray();
                Require(labels.All(t=>!t.GetComponent<Renderer>().enabled),"World explanation visible");
                Require(All<Button>().Length>0&&All<MenuController>().Length==1,"Menu/buttons missing");
                foreach(var menu in All<MenuController>())Require(menu.GetComponentsInChildren<Text>(true).Any(t=>!string.IsNullOrWhiteSpace(t.text)),"Menu labels missing");
                foreach(var panel in All<Week4Sandbox>())Require(!panel.showHelp,"Effect panel starts visible");
                if(index>0) CheckPauseSettings();
                File.AppendAllText(Output+"/Result.txt","PASS "+Paths[index]+" hidden explanation labels="+labels.Length+"; menus/buttons/text preserved; effect panel starts closed\n");
                if(index==1)
                {
                    Require(All<Week4Sandbox>().Any(p=>p.isActiveAndEnabled),"Day1 effect control missing");
                    var panels=All<Week4Sandbox>().Where(p=>p.isActiveAndEnabled).ToArray();
                    foreach(var panel in panels)panel.ToggleHelp();
                    Require(panels.All(p=>p.showHelp),"Panel did not open");
                    foreach(var panel in panels)panel.ToggleHelp();
                    Require(panels.All(p=>!p.showHelp),"Panel did not close");
                    File.AppendAllText(Output+"/Result.txt","PASS Day1 F10 handler ToggleHelp opens and closes; physical key not injected\n");
                }
                Next();
            }
        }
        catch(Exception e){Directory.CreateDirectory(Output);File.WriteAllText(Output+"/Error.txt",e.ToString());Debug.LogException(e);if(EditorApplication.isPlaying&&SessionState.GetBool(Key,false))EditorApplication.ExitPlaymode();}
    }
    static void Next(){index++;stage=0;frame=Time.frameCount;if(index==Paths.Length){File.AppendAllText(Output+"/Result.txt","PASS ALL five scenes\n");EditorApplication.ExitPlaymode();}else SceneManager.LoadScene(Paths[index],LoadSceneMode.Single);}
    static void CheckPauseSettings()
    {
        var menu=MenuController.Instance;menu.Pause();
        var button=menu.pausePanel.GetComponentsInChildren<Button>(true).Single(b=>b.GetComponentInChildren<Text>(true)?.text=="Ayarlar");
        button.onClick.Invoke();
        Require(menu.CurrentPage==MenuController.Page.Settings&&Time.timeScale==0&&AudioListener.pause,"Pause Ayarlar did not open general settings while paused");
        foreach(var method in new[]{"OpenSound","OpenDisplay"})
        {
            var sub=menu.settingsPanel.GetComponentsInChildren<Button>(true).Single(b=>Enumerable.Range(0,b.onClick.GetPersistentEventCount()).Any(i=>b.onClick.GetPersistentMethodName(i)==method));
            sub.onClick.Invoke();
            Require(menu.CurrentPage==(method=="OpenSound"?MenuController.Page.Sound:MenuController.Page.Display),"Settings subpage broken");
            menu.Back();Require(menu.CurrentPage==MenuController.Page.Settings,"Subpage back broken");
        }
        menu.Back();Require(menu.CurrentPage==MenuController.Page.Pause&&Time.timeScale==0,"Settings back did not restore pause");
        menu.Resume();Require(menu.CurrentPage==MenuController.Page.Hidden&&Time.timeScale==1&&!AudioListener.pause,"Resume broken");
        File.AppendAllText(Output+"/Result.txt","PASS actual pause Ayarlar button -> Settings; actual Sound/Display buttons; back stack; paused audio/time and resume\n");
    }
    static void State(PlayModeStateChange state)
    {
        if(!SessionState.GetBool(Key,false))return;
        if(state==PlayModeStateChange.EnteredPlayMode){index=stage=0;frame=Time.frameCount;deadline=EditorApplication.timeSinceStartup+120;File.WriteAllText(Output+"/Result.txt","");}
        if(state==PlayModeStateChange.EnteredEditMode){SessionState.SetBool(Key,false);Application.runInBackground=SessionState.GetBool(Key+"Background",false);EditorSceneManager.OpenScene(SessionState.GetString(Key+"Return",Paths[0]),OpenSceneMode.Single);}
    }
}
