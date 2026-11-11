using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

[InitializeOnLoad] public static class Day3MotherPoseLive
{
 const string Out="Artifacts/Day3MotherPose";
 const string Path="Assets/_Undertow/Scenes/Sandbox/Yasir/day 3.unity";
 static Day3MotherPoseLive(){EditorApplication.update+=Poll;}
 static void Poll(){if(EditorApplication.isCompiling||EditorApplication.isUpdating||EditorApplication.isPlayingOrWillChangePlaymode)return; foreach(var a in new[]{"audit","apply"}){var p="Temp/Day3MotherPose."+a;if(!File.Exists(p))continue;File.Delete(p);try{Run(a);}catch(Exception e){Directory.CreateDirectory(Out);File.WriteAllText(Out+"/Error.txt",e.ToString());Debug.LogException(e);}break;}}
 static Transform[] All(Scene s)=>s.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Transform>(true)).ToArray();
 static string P(Transform t)=>t.parent==null?t.name:P(t.parent)+"/"+t.name;
 static void Run(string action){Directory.CreateDirectory(Out);var s=SceneManager.GetSceneByPath(Path);if(!s.isLoaded)s=EditorSceneManager.OpenScene(Path,OpenSceneMode.Additive);var all=All(s);if(action=="apply"){Apply(s,all);return;}var b=new StringBuilder();b.AppendLine("scene="+s.path+" dirty="+s.isDirty);var m=all.First(t=>t.name=="Mother_Seated_Blockout"&&t.gameObject.activeInHierarchy);b.AppendLine("MOTHER "+P(m)+" pos="+m.position+" rot="+m.eulerAngles);foreach(var t in all.Where(t=>t.gameObject.activeInHierarchy&&(t.name.ToLowerInvariant().Contains("dining")||t.name.ToLowerInvariant().Contains("chair")||t.name.ToLowerInvariant().Contains("table")))){b.AppendLine("FURN "+P(t)+" pos="+t.position+" rot="+t.eulerAngles);foreach(var r in t.GetComponentsInChildren<Renderer>())b.AppendLine("BOUND "+r.name+" "+r.bounds);}foreach(var t in m.GetComponentsInChildren<Transform>(true))b.AppendLine("BONE "+P(t)+" pos="+t.position.ToString("F4")+" rot="+t.eulerAngles+" local="+t.localEulerAngles);foreach(var c in m.GetComponentsInChildren<Behaviour>(true))b.AppendLine("BEHAVIOUR "+c.GetType()+" enabled="+c.enabled+" "+EditorJsonUtility.ToJson(c));File.WriteAllText(Out+"/Audit.txt",b.ToString());Selection.activeGameObject=m.gameObject;SceneManager.SetActiveScene(s);if(SceneView.lastActiveSceneView!=null)SceneView.lastActiveSceneView.FrameSelected();}
 static void Apply(Scene s,Transform[] all){
  SceneManager.SetActiveScene(s); RenderSettings.ambientSkyColor=new Color(.09599999f,.11400001f,.16f,1); var m=all.Single(t=>t.name=="Mother_Seated_Blockout"&&t.gameObject.activeInHierarchy);
  var bones=m.GetComponentsInChildren<Transform>(true).Where(t=>t.name.StartsWith("mixamorig:")).ToDictionary(t=>t.name);
  Transform B(string n)=>bones["mixamorig:"+n];
  var chair=all.Single(t=>t.name=="Kitchen_Chair"&&t.gameObject.activeInHierarchy);
  var table=all.Single(t=>t.name=="Kitchen_Table"&&t.gameObject.activeInHierarchy);
  if(!File.Exists(Out+"/BeforeDay3.unity"))EditorSceneManager.SaveScene(s,Out+"/BeforeDay3.unity",true);
  Undo.RegisterFullObjectHierarchyUndo(m.gameObject,"Day 3 mother holds head at dining table");
  var hip=B("Hips");var localHip=m.InverseTransformPoint(hip.position);
  m.rotation=Quaternion.LookRotation(new Vector3(table.position.x-chair.position.x,0,table.position.z-chair.position.z));
  m.position=new Vector3(chair.position.x+.025f,1.30f,chair.position.z)-m.rotation*localHip;
  B("Spine").localRotation=Quaternion.identity; B("Spine1").localRotation=Quaternion.identity; B("Neck").localEulerAngles=new Vector3(-1.56f,0,0);B("Head").localRotation=Quaternion.identity; B("Spine").rotation=Quaternion.AngleAxis(25,m.right)*B("Spine").rotation;
  B("Spine1").rotation=Quaternion.AngleAxis(20,m.right)*B("Spine1").rotation;
  B("Neck").rotation=Quaternion.AngleAxis(12,m.right)*B("Neck").rotation;
  B("Head").rotation=Quaternion.AngleAxis(14,m.right)*B("Head").rotation;
  foreach(var side in new[]{"Left","Right"}){
   float sign=side=="Left"?-1:1;
   var hand=B(side+"Hand");var finger=B(side+"HandMiddle1");var index=B(side+"HandIndex1");var pinky=B(side+"HandPinky1");
   Vector3 fingerAxis=hand.InverseTransformDirection((finger.position-hand.position).normalized);
   Vector3 palmAxis=hand.InverseTransformDirection(Vector3.Cross(index.position-hand.position,pinky.position-hand.position).normalized);
   var target=B("Head").position+-Vector3.up*.10f+m.forward*.11f+m.right*sign*.12f;
   var hint=new Vector3(table.position.x-.48f,1.45f,chair.position.z)+m.right*sign*.19f;
   Solve(B(side+"Arm"),B(side+"ForeArm"),hand,target,hint);
   var pointing=(Vector3.up*.80f-m.forward*.35f).normalized;
   var palm=-m.right*sign;
   hand.rotation=Quaternion.LookRotation(pointing,palm)*Quaternion.Inverse(Quaternion.LookRotation(fingerAxis,palmAxis));
  }
  foreach(var t in m.GetComponentsInChildren<Transform>(true))PrefabUtility.RecordPrefabInstancePropertyModifications(t);
  EditorSceneManager.MarkSceneDirty(s);if(!EditorSceneManager.SaveScene(s))throw new Exception("Save failed");
  Physics.SyncTransforms();
  Render(m,new Vector3(-23.65f,2.28f,-11.85f),"DiningFront");Render(m,new Vector3(-24.1f,2.1f,-13.6f),"DiningSide");
  File.WriteAllText(Out+"/Apply.txt","PASS scene saved; mother="+m.position+" hip="+hip.position+" head="+B("Head").position+" leftHand="+B("LeftHand").position+" rightHand="+B("RightHand").position+" missingScripts="+all.Sum(t=>GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject)));
  Selection.activeGameObject=m.gameObject;SceneManager.SetActiveScene(s);if(SceneView.lastActiveSceneView!=null)SceneView.lastActiveSceneView.FrameSelected();
 }
 static void Solve(Transform upper,Transform lower,Transform end,Vector3 target,Vector3 hint){
  var root=upper.position;float a=Vector3.Distance(root,lower.position),b=Vector3.Distance(lower.position,end.position);var delta=target-root;float d=Mathf.Clamp(delta.magnitude,Mathf.Abs(a-b)+.001f,a+b-.001f);var dir=delta.normalized;var bend=Vector3.ProjectOnPlane(hint-root,dir).normalized;float x=(a*a-b*b+d*d)/(2*d);var elbow=root+dir*x+bend*Mathf.Sqrt(Mathf.Max(0,a*a-x*x));upper.rotation=Quaternion.FromToRotation(lower.position-root,elbow-root)*upper.rotation;lower.rotation=Quaternion.FromToRotation(end.position-lower.position,target-lower.position)*lower.rotation;
 }
 static void Render(Transform m,Vector3 pos,string name){var go=new GameObject("PosePreview");var cam=go.AddComponent<Camera>();cam.transform.position=pos;cam.transform.LookAt(new Vector3(-25.65f,1.65f,-13.35f));cam.fieldOfView=44;cam.nearClipPlane=.03f;var rt=new RenderTexture(1100,900,24);var tex=new Texture2D(1100,900,TextureFormat.RGB24,false);var old=RenderTexture.active;try{cam.targetTexture=rt;cam.Render();RenderTexture.active=rt;tex.ReadPixels(new Rect(0,0,1100,900),0,0);tex.Apply();File.WriteAllBytes(Out+"/"+name+".png",tex.EncodeToPNG());}finally{RenderTexture.active=old;UnityEngine.Object.DestroyImmediate(go);rt.Release();UnityEngine.Object.DestroyImmediate(rt);UnityEngine.Object.DestroyImmediate(tex);}}
}



