using System;
using System.Linq;
using System.IO;
using UnityEditor;
using UnityEngine;
using Undertow.Interaction;
namespace Undertow.EditorTools {
[InitializeOnLoad] public static class YasirDressingChecks {
 static int frames;
 static YasirDressingChecks(){EditorApplication.update+=Tick;}
 [MenuItem("Undertow/Models/Test dressed interactions", true)]
 public static bool CanStart() => FinishYasirDressing.CanEditActiveScene();
 [MenuItem("Undertow/Models/Test dressed interactions")]
 public static void Start(){if(!CanStart())return;SessionState.SetBool("YasirDressingCheck",true);frames=0;EditorApplication.EnterPlaymode();}
 static void Require(bool condition,string text){if(!condition)throw new Exception(text);}
 static void Tick(){if(!SessionState.GetBool("YasirDressingCheck",false)||!EditorApplication.isPlaying||++frames<40)return;SessionState.SetBool("YasirDressingCheck",false);
  try {
   foreach(var cc in UnityEngine.Object.FindObjectsByType<CharacterController>(FindObjectsSortMode.None))cc.enabled=false;
   var targets=UnityEngine.Object.FindObjectsByType<InteractionTarget>(FindObjectsSortMode.None);int motions=0;
   foreach(var t in targets.Where(t=>t.kind==InteractionKind.Door||t.kind==InteractionKind.Drawer)) {
    t.SetAvailable(true);t.SetLocked(false);t.Initialize();var render=t.movingPart.GetComponentsInChildren<Renderer>().FirstOrDefault(r=>r.name.StartsWith("Dressed"));Require(render,"No dressed moving visual: "+t.stableId);
    var pos=render.transform.position;var rot=render.transform.rotation;int events=0;t.completed.AddListener((id,a)=>{if(a=="Opened")events++;});
    Require(t.TryInteract(false,out _),"Cannot open "+t.stableId);Require(!t.TryInteract(false,out _),"Duplicate toggle accepted");t.Tick(2);
    Require(t.IsOpen,"Opening incomplete "+t.stableId);Require(events==1,"Opening event count "+t.stableId);
    Require(Vector3.Distance(pos,render.transform.position)>.01f||Quaternion.Angle(rot,render.transform.rotation)>1,"Model did not follow motion "+t.stableId);
    Require(t.TryInteract(false,out _),"Cannot close "+t.stableId);t.Tick(2);Require(!t.IsOpen&&!t.IsMoving,"Closing incomplete "+t.stableId);
    Require(Vector3.Distance(pos,render.transform.position)<.001f&&Quaternion.Angle(rot,render.transform.rotation)<.1f,"Model failed to return "+t.stableId);motions++;
   }
   var door=targets.Single(t=>t.stableId=="home.bedroom.door");Require(door.TryInteract(true,out _)&&door.locked,"Door lock");Require(!door.TryInteract(false,out _),"Locked door opened");door.TryInteract(true,out _);
   var photo=targets.Single(t=>t.stableId=="home.search.0");photo.SetAvailable(true);Require(!photo.TryInteract(false,out _),"Closed drawer content accessible");var drawer=targets.Single(t=>t.stableId=="home.drawer.0");drawer.TryInteract(false,out _);drawer.Tick(2);Require(photo.TryInteract(false,out _),"Open drawer content inaccessible");drawer.TryInteract(false,out _);drawer.Tick(2);
   var jewel=targets.Single(t=>t.stableId=="home.jewelry");jewel.SetAvailable(true);Require(jewel.TryInteract(false,out _),"Pickup failed");Require(!jewel.TryInteract(false,out _),"Duplicate pickup");jewel.RestoreCollected(false);
   foreach(var t in targets.Where(t=>t.kind==InteractionKind.Door||t.kind==InteractionKind.Drawer)){t.TryInteract(false,out _);t.Tick(2);}
   FinishYasirDressing.CaptureOpenViews(); foreach(var t in targets.Where(t=>t.IsOpen && t.stableId!="home.entrance" && t.stableId!="home.bedroom.door")){t.TryInteract(false,out _);t.Tick(2);} Physics.SyncTransforms();
   Vector3[][] routes={
    new[]{new Vector3(-23,0,-6.8f),new Vector3(-23,0,-9.5f),new Vector3(-23,0,-10.5f),new Vector3(-19.9f,0,-10.5f)},
    new[]{new Vector3(-23,0,-9.5f),new Vector3(-25.4f,0,-9.5f)},
    new[]{new Vector3(-23,0,-10.5f),new Vector3(-23.8f,0,-12.1f)},
    new[]{new Vector3(-19.9f,0,-10.5f),new Vector3(-19.3f,0,-9.5f)},
    new[]{new Vector3(-19.9f,0,-10.5f),new Vector3(-20.15f,0,-11.4f)},
    new[]{new Vector3(-19.9f,0,-10.5f),new Vector3(-18.2f,0,-9.5f)}
   };
   int samples=0;foreach(var route in routes)for(int j=1;j<route.Length;j++){int n=Mathf.CeilToInt(Vector3.Distance(route[j-1],route[j])/.15f);for(int i=0;i<=n;i++){var p=Vector3.Lerp(route[j-1],route[j],(float)i/n);var hits=Physics.OverlapCapsule(p+Vector3.up*.34f,p+Vector3.up*1.46f,.3f,~0,QueryTriggerInteraction.Ignore);Require(hits.Length==0,"Blocked route "+p+" "+string.Join(",",hits.Select(h=>h.name)));Require(Physics.Raycast(p+Vector3.up*.2f,Vector3.down,.3f,~0,QueryTriggerInteraction.Ignore),"Missing ground "+p);samples++;}}
   foreach(var t in targets.Where(t=>t.IsOpen)){t.TryInteract(false,out _);t.Tick(2);}
   string result="YASIR_DRESSING_PLAY_PASS routeSamples="+samples+" motions="+motions+" lock, container access, single pickup, visual following and closed-pose restoration";Directory.CreateDirectory("Artifacts/YasirFinal");File.WriteAllText("Artifacts/YasirFinal/PlayChecks.txt",result);Debug.Log(result);
  }catch(Exception e){Directory.CreateDirectory("Artifacts/YasirFinal");File.WriteAllText("Artifacts/YasirFinal/PlayChecks.txt","FAIL "+e);Debug.LogException(e);}finally{EditorApplication.ExitPlaymode();}
 }
}}
