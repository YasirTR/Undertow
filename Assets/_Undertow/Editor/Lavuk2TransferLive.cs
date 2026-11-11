using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

[InitializeOnLoad] public static class Lavuk2TransferLive
{
 const string Out="Artifacts/Lavuk2Transfer",OldGuid="4eafc489f31ddf64e82634f31ae40081",NewGuid="4a7d198857456734ba4e0ddca48c11ef",Day1="Assets/_Undertow/Scenes/Sandbox/Yasir/day 1.unity";
 static Lavuk2TransferLive(){EditorApplication.update+=Poll;}
 static T[] All<T>(Scene s)where T:Component=>s.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<T>(true)).ToArray();
 static string PathOf(Transform t){if(!t)return "NULL";return t.parent?PathOf(t.parent)+"/"+t.name:t.name;}
 static GameObject[] Models(Scene s,string guid)=>All<Transform>(s).Where(t=>PrefabUtility.IsAnyPrefabInstanceRoot(t.gameObject)&&AssetDatabase.AssetPathToGUID(PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(t.gameObject))==guid).Select(t=>t.gameObject).ToArray();
 static void Need(bool b,string message){if(!b)throw new Exception(message);}
 static string[] Paths()=>AssetDatabase.FindAssets("t:Scene",new[]{"Assets"}).Select(AssetDatabase.GUIDToAssetPath).Where(p=>File.ReadAllText(p).Contains(OldGuid)).OrderBy(p=>p).ToArray();
 static void Poll(){if(EditorApplication.isCompiling||EditorApplication.isUpdating||EditorApplication.isPlayingOrWillChangePlaymode)return;var p="Temp/Lavuk2Transfer.audit";if(!File.Exists(p))return;File.Delete(p);Directory.CreateDirectory(Out);try{Audit();}catch(Exception e){File.WriteAllText(Out+"/Error.txt",e.ToString());Debug.LogException(e);}}
 static void Audit(){for(int i=0;i<SceneManager.sceneCount;i++)Need(!SceneManager.GetSceneAt(i).isDirty,"Unsaved scene: "+SceneManager.GetSceneAt(i).path);var back=SceneManager.GetActiveScene();var report=new StringBuilder();foreach(var path in new[]{Day1}.Concat(Paths()).Distinct()){var s=SceneManager.GetSceneByPath(path);bool opened=!s.isLoaded;if(opened)s=EditorSceneManager.OpenScene(path,OpenSceneMode.Additive);report.AppendLine("SCENE "+path);foreach(var root in Models(s,path==Day1?NewGuid:OldGuid)){report.AppendLine("MODEL "+PathOf(root.transform)+" active="+root.activeSelf+" pos="+root.transform.localPosition+" scale="+root.transform.localScale+" components="+string.Join(",",root.GetComponents<Component>().Select(x=>x?x.GetType().Name:"MISSING")));foreach(var a in root.GetComponentsInChildren<Animator>(true))report.AppendLine("ANIM "+PathOf(a.transform)+" human="+a.isHuman+" controller="+(a.runtimeAnimatorController?AssetDatabase.GetAssetPath(a.runtimeAnimatorController):"NONE")+" enabled="+a.enabled);foreach(var r in root.GetComponentsInChildren<Renderer>(true))report.AppendLine("RENDER "+PathOf(r.transform)+" bounds="+r.bounds.size+" material="+string.Join(",",r.sharedMaterials.Select(m=>m?AssetDatabase.GetAssetPath(m):"NULL")));foreach(var component in All<Component>(s)){if(component==null||component.transform.IsChildOf(root.transform))continue;var so=new SerializedObject(component);var it=so.GetIterator();while(it.NextVisible(true)){if(it.propertyType!=SerializedPropertyType.ObjectReference)continue;var obj=it.objectReferenceValue;Transform t=obj is GameObject go?go.transform:obj is Component c?c.transform:null;if(t!=null&&t.IsChildOf(root.transform))report.AppendLine("REF "+PathOf(component.transform)+" "+component.GetType().Name+"."+it.propertyPath+" -> "+PathOf(t)+" "+obj.GetType().Name);}}}if(opened)EditorSceneManager.CloseScene(s,true);File.WriteAllText(Out+"/Audit.txt",report.ToString());}SceneManager.SetActiveScene(back);}
}
