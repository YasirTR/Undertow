using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
namespace Undertow.EditorTools {
[InitializeOnLoad] public static class InstallYasirRoadModel {
 const string Dir="Artifacts/RoadModel";
 static InstallYasirRoadModel(){EditorApplication.delayCall+=Requested;}
 static void Requested(){if(!File.Exists(Dir+"/inspect.request"))return;File.Delete(Dir+"/inspect.request");try{Inspect();}catch(Exception e){File.WriteAllText(Dir+"/Failure.txt",e.ToString());Debug.LogException(e);}}
 static string Source=>Directory.GetFiles("Assets/_Undertow/Models/sokak/yol","*.fbx").Single().Replace('\\','/');
 static Bounds BoundsOf(GameObject go){var rs=go.GetComponentsInChildren<Renderer>();var b=rs[0].bounds;foreach(var r in rs.Skip(1))b.Encapsulate(r.bounds);return b;}
 static void Inspect(){
 var go=UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(Source));go.transform.position=Vector3.zero;
 try{
 var shader=Shader.Find("Universal Render Pipeline/Lit");var mat=new Material(shader);mat.mainTexture=AssetDatabase.LoadAssetAtPath<Texture2D>(Source.Replace(".fbx",".png"));foreach(var r in go.GetComponentsInChildren<Renderer>())r.sharedMaterial=mat;
 var b=BoundsOf(go);var lines=new System.Collections.Generic.List<string>{"Source="+Source,"Bounds="+b.ToString("F6"),"Root rotation="+go.transform.eulerAngles,"Root scale="+go.transform.localScale};
 foreach(var t in go.GetComponentsInChildren<Transform>())lines.Add(t.name+" p="+t.localPosition+" r="+t.localEulerAngles+" scale="+t.localScale);
 var vertices=go.GetComponentsInChildren<MeshFilter>().SelectMany(m=>m.sharedMesh.vertices.Select(v=>m.transform.TransformPoint(v))).ToArray();
 lines.Add("Vertices="+vertices.Length+" triangles="+go.GetComponentsInChildren<MeshFilter>().Sum(m=>m.sharedMesh.triangles.Length/3));
 File.WriteAllLines(Dir+"/Inspection.txt",lines);File.WriteAllText(Dir+"/Vertices.json","["+string.Join(",",vertices.Select(v=>"["+v.x.ToString("R",System.Globalization.CultureInfo.InvariantCulture)+","+v.y.ToString("R",System.Globalization.CultureInfo.InvariantCulture)+","+v.z.ToString("R",System.Globalization.CultureInfo.InvariantCulture)+"]"))+"]");
 Preview(go,b,new Vector3(.7f,1,-.9f),"Source-Perspective");Preview(go,b,Vector3.up,"Source-Top");UnityEngine.Object.DestroyImmediate(mat);Debug.Log("ROAD_SOURCE_INSPECT_PASS");
 }finally{UnityEngine.Object.DestroyImmediate(go);}
 }
 static void Preview(GameObject go,Bounds b,Vector3 direction,string name){var p=new PreviewRenderUtility();p.AddSingleGO(UnityEngine.Object.Instantiate(go));p.camera.transform.position=b.center+direction.normalized*b.size.magnitude*1.3f;p.camera.transform.LookAt(b.center,direction==Vector3.up?Vector3.forward:Vector3.up);p.camera.nearClipPlane=.00001f;p.camera.farClipPlane=1000;p.camera.fieldOfView=40;p.lights[0].intensity=1.5f;p.lights[0].transform.rotation=Quaternion.Euler(40,210,0);p.lights[1].intensity=.8f;p.BeginStaticPreview(new Rect(0,0,1000,700));p.Render(true);var tex=p.EndStaticPreview();File.WriteAllBytes(Dir+"/"+name+".png",tex.EncodeToPNG());UnityEngine.Object.DestroyImmediate(tex);p.Cleanup();}
}}

