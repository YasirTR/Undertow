using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Undertow.Progression;
using Undertow.Player;
using Undertow.Presentation;
using Undertow.UI;

[InitializeOnLoad] public static class HospitalDay3Live
{
 const string Out="Artifacts/HospitalDay3", Days="Assets/_Undertow/Scenes/Sandbox/Yasir/", Key="HospitalDay3Test";
 static HospitalDay3Live(){EditorApplication.update+=Poll;EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=State;}
 static T[] All<T>(Scene s) where T:Component => s.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<T>(true)).ToArray();
 static void Need(bool b,string message){if(!b)throw new Exception(message);}
 static void Clean(){for(int i=0;i<SceneManager.sceneCount;i++)Need(!SceneManager.GetSceneAt(i).isDirty,"Unsaved user scene: "+SceneManager.GetSceneAt(i).path);}
 static void Poll(){if(EditorApplication.isCompiling||EditorApplication.isUpdating||EditorApplication.isPlayingOrWillChangePlaymode)return;foreach(var action in new[]{"apply","test"}){var request="Temp/HospitalDay3."+action;if(!File.Exists(request))continue;File.Delete(request);Directory.CreateDirectory(Out);try{Clean();if(action=="apply")Apply();else Test();}catch(Exception e){File.WriteAllText(Out+"/Error.txt",e.ToString());Debug.LogException(e);}return;}}
 static void Apply(){var back=SceneManager.GetActiveScene().path;var path=Days+"day 4 - Hospital.unity";File.Copy(path,Out+"/BeforeHospital.unity",true);var s=EditorSceneManager.OpenScene(path,OpenSceneMode.Single);var setting=All<SettingsAudioSource>(s).Single(x=>x.channel==SettingsAudioSource.Channel.Music&&x.gameObject.activeInHierarchy);var a=setting.GetComponent<AudioSource>();var before=EditorJsonUtility.ToJson(a);var clip=AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/_Undertow/Audio/UndertowSounds/Final.mp3");Need(clip!=null,"Final clip missing");Undo.RecordObject(a,"Restore hospital music");Undo.RecordObject(setting,"Hospital music volume");a.clip=clip;a.playOnAwake=true;a.loop=true;a.pitch=1;a.spatialBlend=0;a.mute=false;a.enabled=true;setting.baseVolume=.42f;EditorUtility.SetDirty(a);EditorUtility.SetDirty(setting);EditorSceneManager.MarkSceneDirty(s);EditorSceneManager.SaveScene(s);File.WriteAllText(Out+"/Apply.txt","PASS hospital existing Music source restored: Final, loop, playOnAwake, baseVolume=.42.\nBefore="+before+"\nAfter="+EditorJsonUtility.ToJson(a));EditorSceneManager.OpenScene(back,OpenSceneMode.Single);}
 static int step,frame,samples,level;static double start;static Quaternion dizzyRotation;
 static void Test(){SessionState.SetString(Key+"Return",SceneManager.GetActiveScene().path);SessionState.SetBool(Key+"Background",Application.runInBackground);Application.runInBackground=true;SessionState.SetBool(Key,true);EditorSceneManager.OpenScene(Days+"day 4 - Hospital.unity",OpenSceneMode.Single);EditorApplication.EnterPlaymode();}
 static void State(PlayModeStateChange s){if(!SessionState.GetBool(Key,false))return;if(s==PlayModeStateChange.EnteredPlayMode){step=0;frame=Time.frameCount;start=EditorApplication.timeSinceStartup;File.WriteAllText(Out+"/PlayChecks.txt","");}if(s==PlayModeStateChange.EnteredEditMode){SessionState.SetBool(Key,false);Application.runInBackground=SessionState.GetBool(Key+"Background",false);var path=SessionState.GetString(Key+"Return","");if(!string.IsNullOrEmpty(path))EditorSceneManager.OpenScene(path,OpenSceneMode.Single);}}
 static void Log(string s)=>File.AppendAllText(Out+"/PlayChecks.txt","PASS "+s+"\n");
 static DayThreeFlow Flow()=>All<DayThreeFlow>(SceneManager.GetActiveScene()).Single(x=>x.enabled);
 static CameraNoiseLayer Noise(DayThreeFlow f)=>f.view.GetComponentInParent<CameraNoiseLayer>();
 static void SetStep(DayThreeFlow f,DayThreeFlow.Step step)=>typeof(DayThreeFlow).GetMethod("SetStep",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(f,new object[]{step});
 static void Tick(){if(!SessionState.GetBool(Key,false)||!EditorApplication.isPlaying)return;try{Need(EditorApplication.timeSinceStartup-start<100,"Test timeout stage "+step);if(step!=4)MenuController.Instance?.Resume();if(Time.frameCount-frame<20)return;
 if(step==0){var s=SceneManager.GetActiveScene();var setting=All<SettingsAudioSource>(s).Single(x=>x.channel==SettingsAudioSource.Channel.Music&&x.gameObject.activeInHierarchy);var a=setting.GetComponent<AudioSource>();Need(a.clip!=null&&a.clip.name=="Final"&&a.loop&&a.isPlaying,"Hospital music not playing");Need(Mathf.Approximately(a.volume,.42f*MenuSettings.Music),"Music setting not applied");Need(All<AudioListener>(s).Count(x=>x.enabled&&x.gameObject.activeInHierarchy)==1,"Hospital listener count");samples=a.timeSamples;step++;frame=Time.frameCount;}
 else if(step==1){var a=All<SettingsAudioSource>(SceneManager.GetActiveScene()).Single(x=>x.channel==SettingsAudioSource.Channel.Music&&x.gameObject.activeInHierarchy).GetComponent<AudioSource>();Need(a.timeSamples!=samples,"Hospital audio cursor stalled");Log("Hospital Final music plays and sample cursor advances; existing volume setting respected; one listener.");SceneManager.LoadScene(Days+"day 3.unity");step++;frame=Time.frameCount;}
 else if(step==2){var f=Flow();if(f.CurrentStep!=DayThreeFlow.Step.LivingRoom)return;Need(Noise(f)!=null,"Day3 camera noise pivot missing");level=f.effectProgression.CurrentLevel;SetStep(f,DayThreeFlow.Step.CollectPowder);Need(f.powder.TryInteract(false,out var message),"First pickup failed: "+message);Need(f.CurrentStep==DayThreeFlow.Step.CloseAndLock,"First pickup wrong story step");Need(!f.useGesture.IsPlaying&&Noise(f).IsDizzy,"First pickup did not exclusively trigger dizziness");Need(f.effectProgression.CurrentLevel==level,"First pickup increased consumption");Log("First actual powder interaction triggers dizziness only, keeps consumption level and advances to close/lock.");step++;frame=Time.frameCount;}
 else if(step==3){var n=Noise(Flow());Need(n.IsDizzy,"Dizziness ended too early");dizzyRotation=n.transform.localRotation;Time.timeScale=0;step++;frame=Time.frameCount;}
 else if(step==4){var n=Noise(Flow());Need(n.IsDizzy&&Quaternion.Angle(dizzyRotation,n.transform.localRotation)<.01f,"Dizziness continued during pause");Time.timeScale=1;Log("Dizziness freezes during pause.");step++;frame=Time.frameCount;}
 else if(step==5){var f=Flow();if(Noise(f).IsDizzy)return;Log("Dizziness pulse completes without consuming or starting smoking.");Need(!f.useGesture.IsPlaying&&f.effectProgression.CurrentLevel==level,"Pickup changed consumption");f.roomDoor.SetLocked(true);Need(f.roomDoor.locked&&f.DoorClosed,"Door not secured for second use");SetStep(f,DayThreeFlow.Step.Consume);Need(f.powder.TryInteract(false,out var message),"Second use failed: "+message);Need(f.useGesture.IsPlaying&&f.CurrentStep==DayThreeFlow.Step.Blackout,"Second use did not start smoking");Need(f.effectProgression.CurrentLevel==level+1,"Second use did not increase level exactly once");Need(!f.player.GetComponent<BlockoutFirstPerson>().enabled,"Movement not blocked during smoking");Log("Second actual powder interaction starts smoking, blocks movement and increases consumption once.");step++;frame=Time.frameCount;}
 else if(step==6){var f=Flow();if(f.useGesture.IsPlaying)return;Need(f.effectProgression.CurrentLevel==level+1,"Consumption level changed twice");Log("Smoking completes; carried consumption level remains incremented once.");step++;EditorApplication.ExitPlaymode();}
 }catch(Exception e){Time.timeScale=1;File.AppendAllText(Out+"/PlayChecks.txt","FAIL "+e);EditorApplication.ExitPlaymode();}}
}
