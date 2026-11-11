using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace Undertow.EditorTools {
public static class DayOneEnvironmentPolish {
 const string ScenePath="Assets/_Undertow/Scenes/Sandbox/Yasir/day 1.unity";
 const string Output="Artifacts/Day1Environment";
 static Bounds BoundsOf(GameObject g) { var rs=g.GetComponentsInChildren<Renderer>().Where(r=>r.enabled).ToArray(); if(rs.Length==0)throw new Exception("No geometry: "+g.name); var b=rs[0].bounds;foreach(var r in rs)b.Encapsulate(r.bounds);return b; }
 public static void Run() {
 var scene=EditorSceneManager.OpenScene(ScenePath);Directory.CreateDirectory(Output);
 if(GameObject.Find("Day1_Environment_Ege"))throw new Exception("Already applied; use scene backup before rebuilding.");
 var all=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Component>(true)).Where(c=>c).ToArray();
 var protectedComponents=all.Where(c=>c is Collider||c is MonoBehaviour||c is Light||c is Camera||c is Rigidbody||c is Animator||c is AudioSource).ToDictionary(c=>c,c=>EditorJsonUtility.ToJson(c));
 var house=GameObject.Find("House");var houseSnapshot=house.GetComponentsInChildren<Component>(true).Where(c=>c).ToDictionary(c=>c,c=>EditorJsonUtility.ToJson(c));
 Capture("Before",new Vector3(-39,35,40),new Vector3(0,0,1));
 AlignFences(all.OfType<Transform>().ToArray());
 var container=new GameObject("Day1_Environment_Ege");
 string[] models={"PSX_Apartment","Concrete_1","Panel_Apartment","Concrete_4","Balcony_Apartment","Concrete_5"};
 var originalColliders=all.OfType<Collider>().Where(c=>c.enabled&&c.gameObject.activeInHierarchy&&!c.isTrigger&&c.bounds.max.y>.4f).ToArray();
 var report=new List<string>();int count=0;
 var placements=new List<Vector3>();
 foreach(float x in new[]{-27f,-20,-13,-6,1,8,15,22,29})placements.Add(new Vector3(x,0,29));
 foreach(float x in new[]{-8f,-1,6})placements.Add(new Vector3(x,0,17));
 foreach(float x in new[]{-12f,-5,1,16,23,30})placements.Add(new Vector3(x,0,-15));
 foreach(float z in new[]{-16f,16})placements.Add(new Vector3(-33,0,z));
 foreach(float x in new[]{-11f,29})placements.Add(new Vector3(x,0,-5));
 foreach(var p in placements) {
 var footprint=new Bounds(p+Vector3.up*4,new Vector3(5.5f,8,5.5f));
 var blocked=originalColliders.FirstOrDefault(c=>c.bounds.Intersects(footprint));
 if(blocked){report.Add("SKIP occupied: "+p+" / "+blocked.name);continue;}
 int index=count%models.Length;var asset=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Undertow/Prefabs/DayBuildings/"+models[index]+".prefab");if(!asset)throw new Exception("Missing prefab");
 var g=(GameObject)PrefabUtility.InstantiatePrefab(asset,container.transform);g.name="Infill_"+count.ToString("00")+"_"+models[index];
 g.transform.rotation=Quaternion.Euler(0,p.z>0?180:0,0);var b=BoundsOf(g);
 float height=new[]{9f,8f,12f,8.5f,10f,9f}[index];g.transform.localScale=Vector3.Scale(g.transform.localScale,new Vector3(5.5f/b.size.x,height/b.size.y,5.5f/b.size.z));
 b=BoundsOf(g);g.transform.position+=new Vector3(p.x-b.center.x,-b.min.y,p.z-b.center.z);
 // Separate collision root, retaining the prefab as a replaceable visual.
 var collision=new GameObject(g.name+"_Collision");collision.transform.SetParent(container.transform);b=BoundsOf(g);collision.transform.position=b.center;collision.AddComponent<BoxCollider>().size=b.size;
 report.Add("ADD "+g.name+" "+b);count++;
 }
 foreach(var kv in protectedComponents)if(!kv.Key||EditorJsonUtility.ToJson(kv.Key)!=kv.Value)throw new Exception("Gameplay changed: "+kv.Key);
 foreach(var kv in houseSnapshot)if(!kv.Key||EditorJsonUtility.ToJson(kv.Key)!=kv.Value)throw new Exception("House changed");
 foreach(var r in container.GetComponentsInChildren<Renderer>())foreach(var m in r.sharedMaterials)if(!m||!m.shader||m.shader.name.Contains("Error"))throw new Exception("Invalid material");
 EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
 Capture("After",new Vector3(-39,35,40),new Vector3(0,0,1));Capture("Street",new Vector3(-20,1.7f,4),new Vector3(4,3,9));Capture("Park",new Vector3(-18,1.7f,9),new Vector3(-18,1,20));
 report.Add("PASS: "+count+" buildings; original gameplay components and complete House unchanged; fence boundaries preserved.");File.WriteAllLines(Output+"/Validation.txt",report);Debug.Log(report.Last());
 }
 // Fence meshes can be rotated 90 degrees; scale in their own axes, not world axes.
 static void AlignFences(Transform[] all) {
 var report=new List<string>();
 foreach(var name in new[]{"Park_BackFence","Park_WestFence","Park_EastFence"}) {
 var root=all.Single(t=>t.name==name);bool side=name!="Park_BackFence";
 var panels=root.Cast<Transform>().Where(t=>t.name.StartsWith("Dressed_")).OrderBy(t=>t.name).ToArray();
 if(panels.Length==0)throw new Exception("No fence panels: "+name);
 float segment=(side?12f:13f)/panels.Length;
 for(int i=0;i<panels.Length;i++) {
 var t=panels[i];var before=BoundsOf(t.gameObject);
 var desired=side?new Vector3(.10f,1.6f,segment):new Vector3(segment,1.6f,.10f);
 var ratio=new Vector3(desired.x/before.size.x,desired.y/before.size.y,desired.z/before.size.z);
 var directions=new[]{t.right,t.up,t.forward};var scale=t.localScale;
 for(int axis=0;axis<3;axis++) {var d=directions[axis];int worldAxis=Mathf.Abs(d.x)>.99f?0:Mathf.Abs(d.y)>.99f?1:Mathf.Abs(d.z)>.99f?2:-1;
 if(worldAxis<0)throw new Exception("Non-orthogonal fence: "+t.name);
 scale[axis]*=ratio[worldAxis];}
 t.localScale=scale;var b=BoundsOf(t.gameObject);
 var center=side?new Vector3(root.position.x,.8f,8+(i+.5f)*segment):new Vector3(-24.5f+(i+.5f)*segment,.8f,20);
 t.position+=center-b.center;b=BoundsOf(t.gameObject);
 if((b.size-desired).magnitude>.005f||(b.center-center).magnitude>.005f)throw new Exception("Fence dimensions incorrect");
 report.Add(t.name+" BEFORE "+before+" AFTER "+b);
 }
 var sorted=panels.Select(t=>BoundsOf(t.gameObject)).OrderBy(b=>side?b.min.z:b.min.x).ToArray();
 for(int i=1;i<sorted.Length;i++){float gap=side?sorted[i].min.z-sorted[i-1].max.z:sorted[i].min.x-sorted[i-1].max.x;if(Mathf.Abs(gap)>.005f)throw new Exception("Fence gap: "+gap);}
 }
 File.WriteAllLines(Output+"/FenceRepair.txt",report);
 }
 public static void RepairFences() {
 var scene=EditorSceneManager.OpenScene(ScenePath);Directory.CreateDirectory(Output);
 var all=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Component>(true)).Where(c=>c).ToArray();
 var snapshots=all.Where(c=>!(c is Transform t && t.name.StartsWith("Dressed_Park_") && t.name.Contains("Fence"))).ToDictionary(c=>c,c=>EditorJsonUtility.ToJson(c));
 Capture("FenceBefore",new Vector3(-18,1.7f,12),new Vector3(-11.5f,1,15));
 AlignFences(all.OfType<Transform>().ToArray());
 foreach(var kv in snapshots)if(!kv.Key||EditorJsonUtility.ToJson(kv.Key)!=kv.Value)throw new Exception("Unrelated component modified: "+kv.Key);
 EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
 Capture("FenceAfter",new Vector3(-18,1.7f,12),new Vector3(-11.5f,1,15));
 File.AppendAllText(Output+"/FenceRepair.txt","\nPASS: all three fence runs continuous within 5mm; other components unchanged.");
 }
 static void Capture(string name,Vector3 position,Vector3 target){var g=new GameObject("AuditCamera");var c=g.AddComponent<Camera>();c.transform.position=position;c.transform.LookAt(target);c.fieldOfView=65;c.farClipPlane=350;c.clearFlags=CameraClearFlags.Skybox;var rt=new RenderTexture(1280,800,24);c.targetTexture=rt;c.Render();var old=RenderTexture.active;RenderTexture.active=rt;var t=new Texture2D(1280,800,TextureFormat.RGB24,false);t.ReadPixels(new Rect(0,0,1280,800),0,0);t.Apply();File.WriteAllBytes(Output+"/"+name+".png",t.EncodeToPNG());RenderTexture.active=old;c.targetTexture=null;UnityEngine.Object.DestroyImmediate(t);UnityEngine.Object.DestroyImmediate(rt);UnityEngine.Object.DestroyImmediate(g);}
}}
