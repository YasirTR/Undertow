using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Undertow.Player;
using Undertow.Progression;
using Undertow.UI;

[InitializeOnLoad] public static class Day2MirrorGestureLive
{
 const string Out="Artifacts/Day2MirrorGesture",Key="Day2MirrorGesture.Test",Path="Assets/_Undertow/Scenes/Sandbox/Yasir/day 2.unity";
 static int stage,firstFrame,level;static double started;static bool audio,smoke,hand;
 static Day2MirrorGestureLive(){EditorApplication.update+=Poll;EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=State;}
 static void Require(bool v,string msg){if(!v)throw new Exception(msg);}
 static T[] All<T>(Scene s)where T:Component=>s.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<T>(true)).ToArray();
 static void Clean(){for(int i=0;i<SceneManager.sceneCount;i++){var s=SceneManager.GetSceneAt(i);if(!s.isDirty)continue;Require(s.path==Path,"Unsaved user scene: "+s.path);EditorSceneManager.SaveScene(s,Out+"/BeforeSaveDay2.unity",true);SceneManager.SetActiveScene(s);RenderSettings.ambientSkyColor=new Color(.09599999f,.11400001f,.16f,1);Require(EditorSceneManager.SaveScene(s),"Day2 save failed");}}
 static void Poll(){if(EditorApplication.isCompiling||EditorApplication.isUpdating||EditorApplication.isPlayingOrWillChangePlaymode)return;foreach(var a in new[]{"apply","test"}){var p="Temp/Day2MirrorGesture."+a;if(!File.Exists(p))continue;File.Delete(p);try{Directory.CreateDirectory(Out);Clean();if(a=="apply")Apply();else{EditorSceneManager.OpenScene(Path,OpenSceneMode.Single);SessionState.SetBool(Key,true);SessionState.SetBool(Key+"Background",Application.runInBackground);Application.runInBackground=true;EditorApplication.EnterPlaymode();}}catch(Exception e){File.WriteAllText(Out+"/Error.txt",e.ToString());Debug.LogException(e);}break;}}
 static void Apply(){
  var sourceScene=SceneManager.GetSceneByPath("Assets/_Undertow/Scenes/Sandbox/Yasir/day 3.unity");if(!sourceScene.isLoaded)sourceScene=EditorSceneManager.OpenScene("Assets/_Undertow/Scenes/Sandbox/Yasir/day 3.unity",OpenSceneMode.Single);
  var source=All<PowderUseGesture>(sourceScene).Single();var so=new SerializedObject(source);var names=new[]{"firstPersonHand","handSurface","smokeShader","breathClip"};var assets=names.Select(n=>so.FindProperty(n).objectReferenceValue).ToArray();Require(assets.All(a=>a!=null),"Missing shared gesture assets");
  var s=EditorSceneManager.OpenScene(Path,OpenSceneMode.Single);var flow=All<DayTwoFlow>(s).Single();var animator=flow.player.GetComponentInChildren<Animator>();Require(animator!=null&&animator.isHuman,"Missing humanoid Animator");EditorSceneManager.SaveScene(s,Out+"/BeforeDay2.unity",true);
  var g=flow.player.GetComponent<PowderUseGesture>();if(g==null)g=Undo.AddComponent<PowderUseGesture>(flow.player.gameObject);var target=new SerializedObject(g);target.FindProperty("animator").objectReferenceValue=animator;target.FindProperty("view").objectReferenceValue=flow.firstPersonCamera.transform;for(int i=0;i<names.Length;i++)target.FindProperty(names[i]).objectReferenceValue=assets[i];target.ApplyModifiedProperties();Undo.RecordObject(flow,"Play gesture after Day2 mirror");flow.useGesture=g;EditorUtility.SetDirty(flow);EditorSceneManager.MarkSceneDirty(s);RenderSettings.ambientSkyColor=new Color(.09599999f,.11400001f,.16f,1);Require(EditorSceneManager.SaveScene(s),"Save failed");Require(All<Transform>(s).Sum(t=>GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject))==0,"Missing scripts");File.WriteAllText(Out+"/Apply.txt","PASS Day2 mirror uses same hand/material/audio/smoke and its own humanoid Animator/camera; missing scripts 0.");Selection.activeObject=flow;
 }
 static void State(PlayModeStateChange s){if(!SessionState.GetBool(Key,false))return;if(s==PlayModeStateChange.EnteredPlayMode){stage=0;firstFrame=Time.frameCount;started=EditorApplication.timeSinceStartup;audio=smoke=hand=false;}if(s==PlayModeStateChange.EnteredEditMode){Application.runInBackground=SessionState.GetBool(Key+"Background",false);SessionState.SetBool(Key,false);}}
 static void Tick(){if(!SessionState.GetBool(Key,false)||!EditorApplication.isPlaying)return;try{
  Require(EditorApplication.timeSinceStartup-started<40,"Play test timeout");MenuController.Instance?.Resume();var f=UnityEngine.Object.FindFirstObjectByType<DayTwoFlow>();if(f==null)return;var driver=f.player.GetComponent<BlockoutFirstPerson>();var effect=UnityEngine.Object.FindFirstObjectByType<DayEffectProgression>();
  if(stage==0){if(f.CurrentStep!=DayTwoFlow.Step.Mirror)return;Require(driver.enabled&&!f.useGesture.IsPlaying,"Wrong state before mirror");level=effect.CurrentLevel;Require(f.mirror.TryInteract(false,out _)&&f.CurrentStep==DayTwoFlow.Step.Breakfast,"Mirror interaction failed");Require(f.useGesture.IsPlaying&&!driver.enabled,"Mirror did not animate/lock movement");stage=1;}
  else if(stage==1){var g=f.useGesture;audio|=g.GetComponentsInChildren<AudioSource>(true).Any(a=>a.isPlaying);smoke|=g.GetComponentsInChildren<ParticleSystem>(true).Any(p=>p.particleCount>0);hand|=f.firstPersonCamera.GetComponentsInChildren<MeshRenderer>(true).Any(r=>r.name=="Character hand"&&r.gameObject.activeInHierarchy);Require(effect.CurrentLevel==level,"Mirror changed consumption effect level");Require(f.CurrentStep==DayTwoFlow.Step.Breakfast,"Mirror changed story step unexpectedly");if(g.IsPlaying){Require(!driver.enabled,"Movement unlocked during gesture");var field=typeof(PowderUseGesture).GetField("elapsed",BindingFlags.NonPublic|BindingFlags.Instance);float before=(float)field.GetValue(g);f.mirror.completed.Invoke(f.mirror.stableId,"Used");Require((float)field.GetValue(g)==before,"Duplicate mirror restarted gesture");return;}Require(driver.enabled&&audio&&smoke&&hand,"Missing restoration/hand/audio/smoke");Require(Time.frameCount-firstFrame>100,"No runtime progress");File.WriteAllText(Out+"/PlayChecks.txt","PASS actual Day2 mirror -> Breakfast; same visible hand, breath audio, smoke; movement disabled throughout and restored after; repeat event ignored; effect level unchanged="+level+"; frames="+(Time.frameCount-firstFrame));stage=2;EditorApplication.ExitPlaymode();}
 }catch(Exception e){File.WriteAllText(Out+"/PlayChecks.txt","FAIL "+e);stage=2;EditorApplication.ExitPlaymode();}}
}

