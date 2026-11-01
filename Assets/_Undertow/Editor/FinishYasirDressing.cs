using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using Undertow.Interaction;

namespace Undertow.EditorTools {
public static partial class FinishYasirDressing {
 const string ScenePath="Assets/_Undertow/Scenes/Sandbox/Yasir/Yasir Giydiirme.unity";
 const string Folder="Assets/_Undertow/Art/Incoming/YasirGiydirme";
 static GameObject[] Objects()=>UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<Transform>(true)).Select(x=>x.gameObject).ToArray();
 static Bounds BoundsOf(GameObject o) {var rs=o.GetComponentsInChildren<Renderer>(true); var b=rs[0].bounds; foreach(var r in rs.Skip(1))b.Encapsulate(r.bounds); return b;}
 [MenuItem("Undertow/Models/Inspect remaining models")]
 public static void Inspect() {
  Directory.CreateDirectory("Artifacts/YasirInspection"); var lines=new List<string>();
  foreach(var o in Objects()) {
   if(o.name=="Visual" || o.transform.GetComponent<Renderer>()!=null)continue;
   var c=o.GetComponent<Collider>(); var it=o.GetComponent<InteractionTarget>();
   lines.Add(o.name+" pos="+o.transform.position+" rot="+o.transform.eulerAngles+" collider="+(c?c.bounds.ToString():"none")+" children="+string.Join(",",o.transform.Cast<Transform>().Select(t=>t.name))+(it?" ID="+it.stableId+" moving="+(it.movingPart?it.movingPart.name:"none"):""));
  }
  File.WriteAllLines("Artifacts/YasirInspection/Scene.txt",lines); lines.Clear();
  string[] keys={"gardrop.fbx","çekmecelidolap.fbx","kapı.fbx","anne.fbx","Clipboard_Desk","tabela.fbx","sandalye/masa.fbx","oda/masa/masa.fbx"};
  var paths=Directory.GetFiles("Assets/_Undertow/Models","*.fbx",SearchOption.AllDirectories).Select(p=>p.Replace('\\','/')).Where(p=>keys.Any(k=>p.Contains(k)));
  foreach(var path in paths) {
   var asset=AssetDatabase.LoadAssetAtPath<GameObject>(path); if(!asset)continue;
   var go=UnityEngine.Object.Instantiate(asset); go.transform.position=Vector3.zero;
   lines.Add("MODEL "+path+" bounds="+BoundsOf(go));
   foreach(var t in go.GetComponentsInChildren<Transform>(true)) lines.Add("  "+t.name+" pos="+t.localPosition+" rot="+t.localEulerAngles);
   foreach(var r in go.GetComponentsInChildren<Renderer>())lines.Add(" RENDER "+r.name+" type="+r.GetType().Name+" bounds="+r.bounds);
   var anim=go.GetComponent<Animator>();lines.Add("Animator="+(anim?"human="+anim.isHuman:"none"));
   Preview(go,Path.GetFileName(Path.GetDirectoryName(path))+"-"+Path.GetFileNameWithoutExtension(path));
   UnityEngine.Object.DestroyImmediate(go);
  }
  File.WriteAllLines("Artifacts/YasirInspection/Models.txt",lines); Debug.Log("YASIR_INSPECT_PASS");
 }
 static void Preview(GameObject go,string name) {
  var preview=new PreviewRenderUtility(); preview.AddSingleGO(go);var b=BoundsOf(go);float size=b.size.magnitude;
  preview.camera.transform.position=b.center+new Vector3(.6f,.25f,1f).normalized*size*1.25f; preview.camera.transform.LookAt(b.center);preview.camera.nearClipPlane=.0001f;preview.camera.farClipPlane=10000;preview.camera.fieldOfView=40;
  preview.lights[0].intensity=1.3f;preview.lights[0].transform.rotation=Quaternion.Euler(40,210,0);preview.lights[1].intensity=.7f;
  preview.BeginStaticPreview(new Rect(0,0,512,512));preview.Render(true);var tex=preview.EndStaticPreview();File.WriteAllBytes("Artifacts/YasirInspection/"+name+".png",tex.EncodeToPNG());UnityEngine.Object.DestroyImmediate(tex);preview.Cleanup();
 }
}
}
