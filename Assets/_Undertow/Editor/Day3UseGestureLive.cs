using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Undertow.Player;
using Undertow.Progression;
using Undertow.UI;

[InitializeOnLoad] public static class Day3UseGestureLive
{
 const string Out="Artifacts/Day3UseGesture", Key="Day3UseGesture.Test";
 const string Scenes="Assets/_Undertow/Scenes/Sandbox/Yasir/";
 static float wakeMin=2,wakeMax=-1; static int stage,firstFrame,lastFrame; static double started; static float consumedTime; static bool audioSeen,smokeSeen,handSeen; static StringBuilder report;
 static Day3UseGestureLive(){EditorApplication.update+=Poll;EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=State;}
 static void Require(bool v,string msg){if(!v)throw new Exception(msg);}
 static T Find<T>() where T:UnityEngine.Object=>UnityEngine.Object.FindFirstObjectByType<T>();
 static void Poll(){if(EditorApplication.isCompiling||EditorApplication.isUpdating||EditorApplication.isPlayingOrWillChangePlaymode)return;foreach(var a in new[]{"apply","test"}){var p="Temp/Day3UseGesture."+a;if(!File.Exists(p))continue;File.Delete(p);try{Directory.CreateDirectory(Out);if(a=="apply")Apply();else Test();}catch(Exception e){File.WriteAllText(Out+"/Error.txt",e.ToString());Debug.LogException(e);}break;}}
 static T[] Components<T>(Scene s) where T:Component=>s.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<T>(true)).ToArray();
 static void Apply(){
  FixWakeControllers();
  var initial=SceneManager.GetActiveScene();var path=Scenes+"day 1.unity";var source=SceneManager.GetSceneByPath(path);bool opened=!source.isLoaded;if(opened)source=EditorSceneManager.OpenScene(path,OpenSceneMode.Additive);
  var original=Components<PowderUseGesture>(source).Single();var so=new SerializedObject(original);var assets=new UnityEngine.Object[4];var names=new[]{"firstPersonHand","handSurface","smokeShader","breathClip"};for(int i=0;i<4;i++){assets[i]=so.FindProperty(names[i]).objectReferenceValue;Require(assets[i]!=null,"Missing Day1 "+names[i]);}
  if(opened)EditorSceneManager.CloseScene(source,true);
  path=Scenes+"day 3.unity";var dest=SceneManager.GetSceneByPath(path);if(!dest.isLoaded)dest=EditorSceneManager.OpenScene(path,OpenSceneMode.Additive);SceneManager.SetActiveScene(dest);RenderSettings.ambientSkyColor=new Color(.09599999f,.11400001f,.16f,1);
  var flow=Components<DayThreeFlow>(dest).Single();var driver=flow.player.GetComponent<BlockoutFirstPerson>();var animator=(Animator)new SerializedObject(driver).FindProperty("characterAnimator").objectReferenceValue;
  if(animator==null)animator=flow.player.GetComponentInChildren<Animator>(); Require(animator!=null&&animator.isHuman,"Day3 requires humanoid Animator");
  EditorSceneManager.SaveScene(dest,Out+"/BeforeDay3.unity",true);
  var gesture=flow.player.GetComponent<PowderUseGesture>();if(gesture==null)gesture=Undo.AddComponent<PowderUseGesture>(flow.player.gameObject);Undo.RecordObject(gesture,"Reuse Day1 powder gesture");var target=new SerializedObject(gesture);target.FindProperty("animator").objectReferenceValue=animator;target.FindProperty("view").objectReferenceValue=flow.view.transform;for(int i=0;i<4;i++)target.FindProperty(names[i]).objectReferenceValue=assets[i];target.ApplyModifiedProperties();Undo.RecordObject(flow,"Connect Day3 consumption gesture");flow.useGesture=gesture;EditorUtility.SetDirty(flow);EditorSceneManager.MarkSceneDirty(dest);RenderSettings.fog=true;RenderSettings.fogColor=new Color(.0523f,.0699f,.10425f,1);RenderSettings.fogMode=FogMode.Linear;RenderSettings.fogStartDistance=16;RenderSettings.fogEndDistance=73.84615f;Require(EditorSceneManager.SaveScene(dest),"Save failed");
  File.WriteAllText(Out+"/Apply.txt","PASS same Day1 hand/material/smoke/audio assets; Day3 animator="+animator.name+" humanoid="+animator.isHuman+" view="+flow.view.name+" missingScripts="+Components<Transform>(dest).Sum(t=>GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject)));Selection.activeObject=flow;
 }
 static void Test(){
  for(int i=0;i<SceneManager.sceneCount;i++)Require(!SceneManager.GetSceneAt(i).isDirty,"Unsaved scene: "+SceneManager.GetSceneAt(i).path+"; preserve user edits before testing");
  // A single gameplay scene avoids duplicate players from additive editor inspection.
  EditorSceneManager.OpenScene(Scenes+"day 2.unity",OpenSceneMode.Single);
  SessionState.SetBool(Key,true);SessionState.SetBool(Key+"Background",Application.runInBackground);Application.runInBackground=true;EditorApplication.EnterPlaymode();
 }
 static void State(PlayModeStateChange state){if(!SessionState.GetBool(Key,false))return;if(state==PlayModeStateChange.EnteredPlayMode){stage=-2;wakeMin=2;wakeMax=-1;firstFrame=Time.frameCount;started=EditorApplication.timeSinceStartup;report=new StringBuilder();audioSeen=smokeSeen=handSeen=false;}if(state==PlayModeStateChange.EnteredEditMode){Application.runInBackground=SessionState.GetBool(Key+"Background",false);SessionState.SetBool(Key,false);}}
 static void Place(Transform t,Vector3 p){var c=t.GetComponent<CharacterController>();bool enabled=c!=null&&c.enabled;if(c)c.enabled=false;t.position=p;if(c)c.enabled=enabled;Physics.SyncTransforms();}
 static void Tick(){if(!SessionState.GetBool(Key,false)||!EditorApplication.isPlaying||report==null)return;try{
  Require(EditorApplication.timeSinceStartup-started<60,"Runtime check timeout stage "+stage+" frames="+(Time.frameCount-firstFrame));MenuController.Instance?.Resume();
  if(stage==-2){var two=Find<DayTwoFlow>();if(two==null)return;WatchWake(two.player);if(two.CurrentStep==DayTwoFlow.Step.Waking)return;Require(wakeMax>.9f&&wakeMin<.08f,"Day2 wake cut short min="+wakeMin+" max="+wakeMax);Require(two.player.GetComponent<BlockoutFirstPerson>().enabled,"Day2 movement not restored");report.AppendLine("PASS Day2 reverse wake played from 1 to 0 before playable step: "+wakeMax+" -> "+wakeMin);wakeMin=2;wakeMax=-1;stage=0;SceneManager.LoadScene(Scenes+"day 3.unity");return;}
  var f=Find<DayThreeFlow>(); if(stage==0&&f!=null)WatchWake(f.player);
  if(stage==0){if(f==null||f.CurrentStep!=DayThreeFlow.Step.LivingRoom)return;Require(!f.useGesture.IsPlaying,"Gesture played at wake");Require(wakeMax>.9f&&wakeMin<.08f,"Day3 wake cut short min="+wakeMin+" max="+wakeMax);report.AppendLine("PASS Day3 reverse wake played from 1 to 0: "+wakeMax+" -> "+wakeMin);Place(f.player,f.bedroomPoint.position+Vector3.up*.04f);typeof(DayThreeFlow).GetMethod("SetStep",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(f,new object[]{DayThreeFlow.Step.CollectPowder});Require(f.powder.TryInteract(false,out _)&&f.CurrentStep==DayThreeFlow.Step.CloseAndLock,"Collection failed");Require(!f.useGesture.IsPlaying&&f.effectProgression.CurrentLevel==1,"Collection triggered use");report.AppendLine("PASS real package collection does not animate or consume (search setup skipped).");stage=1;lastFrame=Time.frameCount;}
  else if(stage==1){if(Time.frameCount-lastFrame<3)return;Require(f.roomDoor.TryInteract(true,out _)&&f.CurrentStep==DayThreeFlow.Step.Mirror,"Door lock failed");Require(f.mirror.TryInteract(false,out _)&&f.CurrentStep==DayThreeFlow.Step.Consume,"Mirror failed");var driver=f.player.GetComponent<BlockoutFirstPerson>(); Require(driver.enabled,"Movement disabled before use"); f.useGesture.Play();Require(!driver.enabled,"Gesture did not lock movement");f.useGesture.enabled=false;Require(driver.enabled,"Interrupted gesture did not restore movement");f.useGesture.enabled=true;driver.enabled=false;f.useGesture.Play();f.useGesture.enabled=false;Require(!driver.enabled,"Gesture reenabled previously disabled movement");f.useGesture.enabled=true;driver.enabled=true;report.AppendLine("PASS movement restored after interruption; previously disabled movement stays disabled.");Require(f.powder.TryInteract(false,out _)&&f.CurrentStep==DayThreeFlow.Step.Blackout&&f.useGesture.IsPlaying,"Consumption did not play gesture");Require(f.effectProgression.CurrentLevel==2,"Consumption level failed");f.powder.completed.Invoke(f.powder.stableId,"Used");Require(f.effectProgression.CurrentLevel==2,"Duplicate consumed");consumedTime=Time.time;stage=2;report.AppendLine("PASS real lock, mirror and consumption play Day1 gesture; duplicate event leaves level 2.");}
  else if(stage==2){var gesture=f.useGesture;audioSeen|=gesture.GetComponentsInChildren<AudioSource>(true).Any(a=>a.isPlaying);smokeSeen|=gesture.GetComponentsInChildren<ParticleSystem>(true).Any(p=>p.particleCount>0);handSeen|=f.view.GetComponentsInChildren<MeshRenderer>(true).Any(r=>r.name=="Character hand"&&r.gameObject.activeInHierarchy);if(gesture.IsPlaying){Require(!f.player.GetComponent<BlockoutFirstPerson>().enabled,"Movement unlocked during gesture");Require(f.fade.alpha<.01f,"Blackout hid gesture early");Require(!f.NextSceneLoadStarted,"Day4 loaded during gesture");if(Time.time-consumedTime>.65f&&!File.Exists(Out+"/Day3_Use.png"))Capture(f.view);return;}Require(f.player.GetComponent<BlockoutFirstPerson>().enabled,"Movement not restored after gesture");Require(audioSeen&&smokeSeen&&handSeen,"Missing hand/audio/smoke "+handSeen+"/"+audioSeen+"/"+smokeSeen);report.AppendLine("PASS advancing runtime hand mesh, breath MP3, smoke; fade remains clear until gesture finishes.");stage=3;}
  else if(stage==3){if(SceneManager.GetActiveScene().path!=Scenes+"day 4.unity")return;Require(Time.frameCount-firstFrame>100,"No advancing runtime");report.AppendLine("PASS existing blackout finishes and loads Day4; frames="+(Time.frameCount-firstFrame));File.WriteAllText(Out+"/PlayChecks.txt",report.ToString());EditorApplication.ExitPlaymode();stage=4;}
 }catch(Exception e){File.WriteAllText(Out+"/PlayChecks.txt",(report==null?"":report.ToString())+"FAIL "+e);EditorApplication.ExitPlaymode();stage=4;}}
 static void Capture(Camera c){var rt=new RenderTexture(1000,700,24);var tex=new Texture2D(1000,700,TextureFormat.RGB24,false);var old=RenderTexture.active;var target=c.targetTexture;try{c.targetTexture=rt;c.Render();RenderTexture.active=rt;tex.ReadPixels(new Rect(0,0,1000,700),0,0);tex.Apply();File.WriteAllBytes(Out+"/Day3_Use.png",tex.EncodeToPNG());}finally{c.targetTexture=target;RenderTexture.active=old;rt.Release();UnityEngine.Object.DestroyImmediate(rt);UnityEngine.Object.DestroyImmediate(tex);}}
 static void WatchWake(Transform player){var a=player.GetComponentInChildren<Animator>();if(a==null)return;var state=a.GetCurrentAnimatorStateInfo(0);if(!state.IsName("Base Layer.Up"))return;if(wakeMax<0)File.AppendAllText(Out+"/WakeRuntime.txt",SceneManager.GetActiveScene().name+" norm="+state.normalizedTime+" speed="+state.speed+" multiplier="+state.speedMultiplier+" length="+state.length+" animatorSpeed="+a.speed+"\n");wakeMin=Mathf.Min(wakeMin,state.normalizedTime);wakeMax=Mathf.Max(wakeMax,state.normalizedTime);}
 static void FixWakeControllers(){var b=new StringBuilder();for(int day=2;day<=3;day++){var c=AssetDatabase.LoadAssetAtPath<AnimatorController>("Assets/_Undertow/Animasyon/Day"+day+"PlayerLocomotion.controller");var up=c.layers[0].stateMachine.states.Single(x=>x.state.name=="Up").state;Undo.RecordObject(up,"Let reversed wake finish");Require(up.speed<0,"Expected reversed Lying Down");foreach(var t in up.transitions){b.AppendLine("Day"+day+" BEFORE reversed Up exit="+t.exitTime+" duration="+t.duration);Undo.RecordObject(t,"Exit wake after full state cycle");t.hasExitTime=true;t.exitTime=1;t.duration=.1f;EditorUtility.SetDirty(t);}EditorUtility.SetDirty(up);}AssetDatabase.SaveAssets();File.WriteAllText(Out+"/WakeControllerFix.txt",b.ToString());}
}






