using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
namespace Undertow.EditorTools {
public static class FixInfill {
 [MenuItem("Undertow/Map/Fill Fix courtyards (once)")]
 public static void Apply(){
 if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Edit Mode required");
 if(!Application.isBatchMode&&!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
 var scene=EditorSceneManager.OpenScene(BuildMapFix.ScenePath);
 if(GameObject.Find("FIX_08_InfillBuildings"))throw new InvalidOperationException("Already applied");
 var before=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Transform>(true)).ToDictionary(t=>t,t=>t.localToWorldMatrix);
 var source=before.Keys.First(t=>t.name=="bina 1");var root=new GameObject("FIX_08_InfillBuildings");
 var lots=new[]{new Vector3(-12,-.18f,-22),new Vector3(-5,-.18f,-22),new Vector3(1,-.18f,-22),new Vector3(16,-.18f,-22),new Vector3(23,-.18f,-22),new Vector3(-7,-.18f,16),new Vector3(0,-.18f,17),new Vector3(7,-.18f,17)};
 int i=0;foreach(var p in lots){
 var go=UnityEngine.Object.Instantiate(source.gameObject,root.transform);go.name="CourtyardBuilding_"+(++i).ToString("00");
 foreach(var c in go.GetComponentsInChildren<Collider>(true))UnityEngine.Object.DestroyImmediate(c);
 foreach(var c in go.GetComponentsInChildren<MonoBehaviour>(true))UnityEngine.Object.DestroyImmediate(c);
 go.transform.rotation=Quaternion.Euler(0,i%2==0?180:0,0)*source.rotation;
 var b=Bounds(go);var scale=new Vector3(4.3f/b.size.x,(8+(i%3)*1.4f)/b.size.y,3.8f/b.size.z);go.transform.localScale=Vector3.Scale(go.transform.localScale,scale);b=Bounds(go);go.transform.position+=p-new Vector3(b.center.x,b.min.y,b.center.z);
 b=Bounds(go);var collision=new GameObject("BuildingCollision");collision.transform.SetParent(root.transform,false);collision.transform.position=b.center;collision.AddComponent<BoxCollider>().size=b.size;
 }
 if(before.Any(pair=>pair.Key.localToWorldMatrix!=pair.Value))throw new Exception("Existing layout moved");
 CheckMaterials();BuildMapFix.ValidateRoutes();EditorSceneManager.SaveScene(scene);BuildMapFix.Capture();Debug.Log("FIX_INFILL_PASS: 8 buildings; original transforms preserved; materials and meshes checked");
 }
 public static void CheckMaterials(){
 int n=0;foreach(var r in UnityEngine.Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Include,FindObjectsSortMode.None)){
 if(!r.enabled||!r.gameObject.activeInHierarchy)continue;var filter=r.GetComponent<MeshFilter>();if(filter!=null&&filter.sharedMesh==null)throw new Exception("Missing mesh: "+r.name);
 foreach(var m in r.sharedMaterials){if(!m||!m.shader||m.shader.name=="Hidden/InternalErrorShader"||!m.shader.isSupported||ShaderUtil.ShaderHasError(m.shader))throw new Exception("Invalid material: "+r.name+" / "+(m?m.name:"null"));n++;}}
 Debug.Log("FIX_MATERIAL_PASS slots="+n);
 }
 static Bounds Bounds(GameObject go){var rs=go.GetComponentsInChildren<Renderer>().Where(r=>r.enabled).ToArray();var b=rs[0].bounds;foreach(var r in rs)b.Encapsulate(r.bounds);return b;}
}
}
