using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace Undertow.EditorTools {
public static class YasirRoadAlignment {
 const string Target="Assets/_Undertow/Scenes/Sandbox/Yasir/Yasir Giydiirme.unity";
 const string Output="Artifacts/RoadAlignment";
 static Transform[] All()=>SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<Transform>(true)).ToArray();
 static string PathOf(Transform t)=>t.parent?PathOf(t.parent)+"/"+t.name:t.name;
 static string[] Contracts()=>All().SelectMany(t=>t.GetComponents<Component>()).Where(c=>c is Collider || c is MonoBehaviour).Select(c=>PathOf(c.transform)+"|"+c.GetType().FullName+"|"+EditorJsonUtility.ToJson(c)).OrderBy(x=>x).ToArray();
 [MenuItem("Undertow/Roads/Align Yasir sidewalks")]
 public static void Apply(){
  var scene=SceneManager.GetActiveScene();if(scene.path!=Target||EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Open the target scene in Edit Mode.");
  if(All().Any(t=>t.name=="Yasir_RoadAlignment_VisualOnly"))throw new InvalidOperationException("Already applied; use scene editing or Undo.");
  Directory.CreateDirectory(Output);var before=Contracts();var buildings=All().Where(t=>t.root.name=="Binalar").ToDictionary(t=>t.GetInstanceID(),t=>t.localToWorldMatrix);
  if(!EditorSceneManager.SaveScene(scene,Output+"/Before.unity",true))throw new IOException("Backup failed");
  Render("Before",new Vector3(0,0,3),103,1800,650);
  Undo.IncrementCurrentGroup();int undo=Undo.GetCurrentGroup();Undo.SetCurrentGroupName("Align Yasir roads and sidewalks");
  var all=All();Func<string,Transform> find=n=>all.Single(t=>t.name==n);
  var north=find("Sidewalk_North");var southW=find("Sidewalk_SouthWest");var southE=find("Sidewalk_SouthEast");
  var material=north.Find("Visual").GetComponent<Renderer>().sharedMaterial;
  var group=new GameObject("Yasir_RoadAlignment_VisualOnly");Undo.RegisterCreatedObjectUndo(group,"Road visual surfaces");
  // The existing colliders and play boundaries remain the owners of traversable space.
  // Split the north pavement at the new building fronts, while retaining the park/hospital connections.
  foreach(var t in new[]{north,southW,southE}){var r=t.Find("Visual").GetComponent<Renderer>();Undo.RecordObject(r,"Replace pavement visual");r.enabled=false;}
  Surface(group.transform,"North_WestExtension",-98,-24,6,6.88f,material);
  Surface(group.transform,"North_ParkConnection",-24,-4.51f,6,8,material);
  Surface(group.transform,"North_NewBuildingFronts",-4.51f,4.19f,6,6.88f,material);
  Surface(group.transform,"North_HospitalConnection",4.19f,26.9f,6,8,material);
  Surface(group.transform,"North_EastExtension",26.9f,98,6,6.88f,material);
  Surface(group.transform,"South_WestExtension",-98,-24,-2.88f,0,material);
  Surface(group.transform,"South_HomeConnection",-24,6,-2.88f,0,material);
  Surface(group.transform,"South_DealerEast",10,28,-2.88f,0,material);
  Surface(group.transform,"South_EastExtension",28,98,-2.88f,0,material);
  // There is deliberately no paving across x=6..10: this is the dealer alley mouth.
  var asphalt=find("Street_EastWest").Find("Visual").GetComponent<Renderer>().sharedMaterial;foreach(var t in all.Where(t=>t.name=="Distant_Road"||t.name=="Distant_Road_2")){var r=t.Find("Visual").GetComponent<Renderer>();Undo.RecordObject(r,"Match road material");r.sharedMaterial=asphalt;}
  Physics.SyncTransforms();
  if(!before.SequenceEqual(Contracts()))throw new InvalidOperationException("Collider/script contract changed.");
  if(All().Where(t=>buildings.ContainsKey(t.GetInstanceID())).Any(t=>t.localToWorldMatrix!=buildings[t.GetInstanceID()]))throw new InvalidOperationException("Building moved");
  var report=new List<string>{"ROAD_ALIGNMENT_PASS","Collider and MonoBehaviour serialized state unchanged: "+before.Length,"Building transforms unchanged: "+buildings.Count,"New visual surfaces: 9; new colliders: 0","North front: z=6..6.88; south front: z=-2.88..0; asphalt z=0..6","Outer paving is visual only; original closure and boundary colliders preserved."};
  int samples=0;foreach(float z in new[]{.4f,3f,5.6f})for(float x=-26;x<=26;x+=.5f){if(!Physics.Raycast(new Vector3(x,1,z),Vector3.down,out var hit,1.3f)||Mathf.Abs(hit.point.y)>.06f)throw new InvalidOperationException("Road support missing "+x+","+z);samples++;}
  report.Add("Road floor samples passed: "+samples);
  foreach(var p in new[]{new Vector3(-23,1,0),new Vector3(-23,1,-2),new Vector3(8,1,0),new Vector3(8,1,-2),new Vector3(-18,1,7),new Vector3(20,1,7)}){if(!Physics.Raycast(p,Vector3.down,out var hit,1.3f))throw new InvalidOperationException("Connection floor missing "+p);}
  report.Add("Home, dealer, park and hospital floor connections: 6/6");
  EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))throw new IOException("Scene save failed");Undo.CollapseUndoOperations(undo);
  Render("After",new Vector3(0,0,3),103,1800,650);Render("Center",new Vector3(0,0,3),32,1600,850);
  File.WriteAllLines(Output+"/Validation.txt",report);Debug.Log(string.Join("\n",report));
 }
 static void Surface(Transform parent,string name,float xmin,float xmax,float zmin,float zmax,Material material){
  var go=new GameObject(name);Undo.RegisterCreatedObjectUndo(go,"Create pavement visual");go.transform.SetParent(parent,false);go.transform.position=new Vector3((xmin+xmax)/2,-.1f,(zmin+zmax)/2);go.transform.localScale=new Vector3(xmax-xmin,.2f,zmax-zmin);go.AddComponent<MeshFilter>().sharedMesh=Resources.GetBuiltinResource<Mesh>("Cube.fbx");go.AddComponent<MeshRenderer>().sharedMaterial=material;
 }
 static void Render(string name,Vector3 center,float halfWidth,int width,int height){
  var go=new GameObject("RoadReviewCamera");var camera=go.AddComponent<Camera>();camera.enabled=false;camera.orthographic=true;camera.orthographicSize=halfWidth*height/width;camera.transform.position=center+Vector3.up*160;camera.transform.rotation=Quaternion.Euler(90,0,0);camera.nearClipPlane=.1f;camera.farClipPlane=300;camera.backgroundColor=new Color(.13f,.15f,.17f);camera.clearFlags=CameraClearFlags.SolidColor;
  var rt=new RenderTexture(width,height,24);var old=RenderTexture.active;bool fog=RenderSettings.fog;try{RenderSettings.fog=false;camera.targetTexture=rt;camera.Render();RenderTexture.active=rt;var tex=new Texture2D(width,height,TextureFormat.RGB24,false);tex.ReadPixels(new Rect(0,0,width,height),0,0);tex.Apply();File.WriteAllBytes(Output+"/"+name+".png",tex.EncodeToPNG());UnityEngine.Object.DestroyImmediate(tex);}finally{RenderSettings.fog=fog;RenderTexture.active=old;camera.targetTexture=null;rt.Release();UnityEngine.Object.DestroyImmediate(rt);UnityEngine.Object.DestroyImmediate(go);}
 }
}}


