using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using Undertow.Presentation;
using Undertow.Interaction;
namespace Undertow.EditorTools {
public static class BuildMapFix {
 public const string ScenePath="Assets/_Undertow/Scenes/Sandbox/Ege/Fix.unity";
 const string Art="Assets/_Undertow/Art/MapFix";
 static Transform[] original; static Transform group; static Material asphalt,paving,earth,metal,brick,paper;
 static Transform Find(string n)=>original.First(t=>t.name==n);
 static Bounds BoundsOf(GameObject g){var rs=g.GetComponentsInChildren<Renderer>().Where(r=>r.enabled).ToArray();var b=rs[0].bounds;foreach(var r in rs)b.Encapsulate(r.bounds);return b;}
 static Transform Group(string n,Transform parent=null){var g=new GameObject(n).transform;g.SetParent(parent,false);return g;}
 [MenuItem("Undertow/Map/Create Fix scene (once)")]
 public static void Build(){
  if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Edit Mode required");
  if(File.Exists(ScenePath))throw new InvalidOperationException("Fix already exists; edit the scene directly.");
  if(!Application.isBatchMode&&!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
  var scene=EditorSceneManager.OpenScene(BuildWeek4Effects.ScenePath);
  original=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Transform>(true)).ToArray();
  var anchors=original.ToDictionary(t=>t,t=>t.localToWorldMatrix);
  var ids=UnityEngine.Object.FindObjectsByType<InteractionTarget>(FindObjectsInactive.Include,FindObjectsSortMode.None).Select(t=>t.stableId).OrderBy(x=>x).ToArray();
  // Keep the test scene intact. Disable only its debug driver in this review scene.
  var sandbox=UnityEngine.Object.FindFirstObjectByType<Week4Sandbox>();sandbox.showHelp=false;sandbox.enabled=false;
  foreach(var t in original.Where(t=>t.name.StartsWith("Label_")))foreach(var r in t.GetComponentsInChildren<Renderer>(true))r.enabled=false;
  Directory.CreateDirectory(Art);AssetDatabase.Refresh();
  asphalt=SurfaceMaterial("Asphalt",new Color(.19f,.20f,.21f),false);
  paving=SurfaceMaterial("Paving",new Color(.36f,.35f,.32f),true);
  earth=SurfaceMaterial("Yard",new Color(.23f,.23f,.20f),false);
  metal=Material("OxidizedMetal",new Color(.18f,.19f,.18f));brick=Material("RetainingMasonry",new Color(.30f,.26f,.22f));paper=Material("OldPaper",new Color(.48f,.44f,.33f));
  var root=Group("FIX_Environment_Ege");group=Group("01_Roads_Aligned",root);
  foreach(var t in original.Where(t=>t.name=="Road"||t.name=="Yasir_RoadAlignment_VisualOnly"))foreach(var r in t.GetComponentsInChildren<Renderer>(true))r.enabled=false;
  foreach(var t in original.Where(t=>new[]{"Street_EastWest","Distant_Road","Distant_Road_2","Street_DealerAlley","Distant_Alley","Street_WestConnection","Street_HomeApproach"}.Contains(t.name)))foreach(var r in t.GetComponentsInChildren<Renderer>(true))r.enabled=false;
  Surface("MainStreet",-98,98,0,6,.004f,asphalt);
  Surface("DealerAlley",6,10,-70,0,.004f,asphalt);
  Surface("HomeApproach",-23.9f,-22.1f,-8,0,.006f,paving);
  Surface("NorthSidewalk",-98,98,6,6.86f,.006f,paving);
  Surface("SouthSidewalkWest",-98,6,-2.88f,0,.006f,paving);
  Surface("SouthSidewalkEast",10,98,-2.88f,0,.006f,paving);
  Surface("ParkConnection",-24,-4.6f,6.86f,8,.006f,paving);
  Surface("HospitalConnection",4.3f,26.9f,6.86f,8,.006f,paving);
  // Curbs end before the alley and use the same zero-height walk surface as the original collision.
  foreach(var span in new[]{new Vector2(-98,6),new Vector2(10,98)})Box("FlushCurb",new Vector3((span.x+span.y)/2,-.025f,-.1f),new Vector3(span.y-span.x,.06f,.2f),paving);
  Box("NorthFlushCurb",new Vector3(0,-.025f,6.1f),new Vector3(196,.06f,.2f),paving);
  for(int i=-24;i<=24;i+=8){
   Surface("RepairPatch",i,i+1.8f,1.2f,2.1f,.008f,earth);
   var grate=Box("DrainFrame",new Vector3(i,.012f,5.8f),new Vector3(.6f,.015f,.26f),metal);
   for(int j=0;j<6;j++)Box("DrainSlat",new Vector3(i-.25f+j*.1f,.022f,5.8f),new Vector3(.025f,.012f,.25f),paving);
  }
  group=Group("02_Closures_VisualMatched",root);
  foreach(var n in new[]{"Street_Closure","Street_Closure_2","Alley_Closure"}){
   var t=Find(n);foreach(var r in t.GetComponentsInChildren<Renderer>(true))r.enabled=false;
   var c=t.GetComponent<BoxCollider>();var b=c.bounds;
   Box("BarrierBase_"+n,b.center,b.size,brick);
   int count=n=="Alley_Closure"?5:7;
   for(int i=0;i<count;i++)Box("BarrierReflector",new Vector3(b.center.x+(n=="Alley_Closure"?(i-(count-1)/2f)*.7f:0),b.center.y+.25f,b.center.z+(n=="Alley_Closure"?-.17f:(i-3)*.8f)),n=="Alley_Closure"?new Vector3(.3f,.16f,.02f):new Vector3(.52f,.16f,.3f),paper);
  }
  group=Group("03_ServiceYards",root);
  Surface("WestServiceYard",-16,-9,-22,-4,-.185f,earth);
  Surface("EastServiceYard",11,27,-22,-7,-.185f,earth);
  // Preserve existing objects; fill peripheral empty space instead of the player corridor.
  foreach(var p in new[]{new Vector3(-12,-.18f,-15),new Vector3(15,-.18f,-17),new Vector3(24,-.18f,-11)}){
   Clone("Dressed_AlleyTire","DiscardedTire",p,Vector3.one,35);
   Clone("Dressed_ParkLitter","LitterCluster",p+new Vector3(1,0,.4f),Vector3.one*1.2f,15);
   for(int i=0;i<3;i++)Box("StackedCrate",p+new Vector3(-.7f+i*.32f,.22f,.8f),new Vector3(.3f,.4f,.45f),brick,true);
  }
  foreach(var p in new[]{new Vector3(-25.7f,0,-4.4f),new Vector3(12,0,-3.4f),new Vector3(24,0,-4.6f)})Clone("Dressed_ParkLitter","CurbLitter",p,Vector3.one,25);
  group=Group("04_BackdropBlocks_VisualOnly",root);
  // Behind the retained boundaries: no new entrances or playable routes.
  for(int i=0;i<13;i++){
   float x=-78+i*13;
   Clone("bina 1","RearNorth_"+i,new Vector3(x,-.2f,33+(i%2)*3),new Vector3(2.3f,1.1f+(i%3)*.18f,2.2f),i%2==0?0:180);
   Clone("bina 1","RearSouth_"+i,new Vector3(x,-.2f,-34-(i%2)*3),new Vector3(2.2f,1+(i%4)*.16f,2.4f),i%2==0?180:0);
  }
  for(int i=0;i<5;i++)foreach(float side in new[]{-1f,1f}){
   float x=side*(36+i*13);
   Clone("bina 1","SideCourtyardBlock",new Vector3(x,-.2f,20),new Vector3(1.6f,1.05f+(i%2)*.2f,1.8f),90);
   Clone("bina 1","SideCourtyardBlock",new Vector3(x,-.2f,-18),new Vector3(1.5f,.9f+(i%3)*.13f,1.8f),-90);
  }
  Surface("BackdropGround",-110,110,-48,48,-.23f,earth);
  group=Group("05_FacadeLife",root);
  foreach(float x in new[]{-6f,3f}){
   Clone("Dressed_ACSouth","FacadeAC",new Vector3(x,3.5f,-3.1f),Vector3.one,0);
   Box("DrainPipe",new Vector3(x+1.4f,2.5f,-3.08f),new Vector3(.07f,5,.09f),metal);
  }
  foreach(float x in new[]{-52f,-32f,0f,32f,52f}){
   Box("UtilityPole",new Vector3(x,3.25f,-.8f),new Vector3(.13f,6.5f,.13f),metal);
   Box("UtilityCrossbar",new Vector3(x,6.3f,-.8f),new Vector3(.12f,.12f,1.1f),metal);
   for(int i=0;i<20;i++){
    float a=i/20f,b=(i+1)/20f;
    Line("SaggingCable",new Vector3(x+20*a,6.5f-.75f*Mathf.Sin(a*Mathf.PI),-.8f),new Vector3(x+20*b,6.5f-.75f*Mathf.Sin(b*Mathf.PI),-.8f),.025f,metal);
   }
  }
  group=Group("06_ParkBoundaryPlanting",root);
  for(int i=0;i<8;i++)Clone("Dressed_ShrubWest","BoundaryShrub",new Vector3(-24+i*1.65f,0,19.2f),Vector3.one*(.8f+(i%3)*.1f),i*39);
  foreach(var trial in UnityEngine.Object.FindObjectsByType<Undertow.Player.BlockoutAtmosphereTrial>(FindObjectsInactive.Include,FindObjectsSortMode.None)){trial.fogColor=new Color(.14f,.17f,.19f);trial.fogStart=22;trial.fogEnd=90;trial.intensity=.9f;}
  RenderSettings.skybox=null;RenderSettings.fog=true;RenderSettings.fogMode=FogMode.Linear;RenderSettings.fogColor=new Color(.14f,.17f,.19f);RenderSettings.fogStartDistance=22;RenderSettings.fogEndDistance=100;
  foreach(var cam in UnityEngine.Object.FindObjectsByType<Camera>(FindObjectsSortMode.None)){cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=RenderSettings.fogColor;}
  if(anchors.Any(k=>k.Key.localToWorldMatrix!=k.Value))throw new Exception("Existing layout transform changed");
  var after=UnityEngine.Object.FindObjectsByType<InteractionTarget>(FindObjectsInactive.Include,FindObjectsSortMode.None).Select(t=>t.stableId).OrderBy(x=>x).ToArray();
  if(!ids.SequenceEqual(after))throw new Exception("Interaction IDs changed");
  AddStreetLife(root);ValidateRoutes();AssetDatabase.SaveAssets();if(!EditorSceneManager.SaveScene(scene,ScenePath))throw new IOException("Save failed");
  Capture();Debug.Log("MAP_FIX_BUILD_PASS: original transforms and interaction IDs preserved; road supports verified.");
 }
 static void AddStreetLife(Transform root){
  group=Group("07_StreetLife_Replaceable",root);
  CableEnds();
  foreach(var p in new[]{new Vector3(-11,-.18f,-18),new Vector3(18,-.18f,-19)}){
   Clone("Dealer_Dumpster","ServiceDumpster",p,Vector3.one,90);
   Clone("Dealer_PalletStack","ServicePallet",p+Vector3.right*2,Vector3.one,15);
  }
  foreach(var p in new[]{new Vector3(-10,0,-2.45f),new Vector3(22,0,-2.45f),new Vector3(-21,0,7.3f)})Clone("Park_Bin","StreetBin",p,Vector3.one,0);
  for(int i=0;i<14;i++){
   float x=-25+i*3.8f;float z=i%2==0?-2.65f:6.65f;
   Clone("Dressed_ParkLitter","GutterLitter",new Vector3(x,.012f,z),Vector3.one*(.35f+(i%3)*.15f),i*47);
  }
  foreach(float x in new[]{-14f,-11f,15f,18f,21f}){
   Clone("Dressed_ShrubWest","YardWeeds",new Vector3(x,-.18f,-21.5f),Vector3.one*.7f,x*17);
  }
 }
 static void CableEnds(){foreach(float x in new[]{-12f,20f,72f}){
   Box("CableEndPole",new Vector3(x,3.25f,-.8f),new Vector3(.13f,6.5f,.13f),metal);
   Box("CableEndCrossbar",new Vector3(x,6.3f,-.8f),new Vector3(.12f,.12f,1.1f),metal);
  }}
 public static void FinishReview(){
  var scene=EditorSceneManager.OpenScene(ScenePath);
  group=GameObject.Find("07_StreetLife_Replaceable").transform;
  if(!group.Find("CableEndPole")){metal=AssetDatabase.LoadAssetAtPath<Material>(Art+"/OxidizedMetal.mat");CableEnds();}
  EditorSceneManager.SaveScene(scene);
 }
 // One-time follow-up for the first review copy; no source scene or shared material edits.
 public static void Refine(){
  var scene=EditorSceneManager.OpenScene(ScenePath);
  original=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Transform>(true)).ToArray();
  var root=Find("FIX_Environment_Ege");if(root.Find("07_StreetLife_Replaceable"))throw new Exception("Already refined");
  metal=AssetDatabase.LoadAssetAtPath<Material>(Art+"/OxidizedMetal.mat");
  group=Find("05_FacadeLife");
  foreach(var t in group.Cast<Transform>().Where(t=>t.name=="FacadeAC"||t.name=="DrainPipe"||t.name=="RoofSatellite").ToArray())UnityEngine.Object.DestroyImmediate(t.gameObject);
  foreach(float x in new[]{-6f,3f}){
   Clone("Dressed_ACSouth","FacadeAC",new Vector3(x,3.5f,-3.1f),Vector3.one,0);
   Box("DrainPipe",new Vector3(x+1.4f,2.5f,-3.08f),new Vector3(.07f,5,.09f),metal);
  }
  foreach(float x in new[]{-52f,-32f,0f,32f,52f}){
   Box("UtilityPole",new Vector3(x,3.25f,-.8f),new Vector3(.13f,6.5f,.13f),metal);
   Box("UtilityCrossbar",new Vector3(x,6.3f,-.8f),new Vector3(.12f,.12f,1.1f),metal);
  }
  AddStreetLife(root);EditorSceneManager.SaveScene(scene);Capture();
 }
 static Material Material(string name,Color color){var m=new Material(Shader.Find("Universal Render Pipeline/Lit"));m.color=color;m.SetFloat("_Smoothness",.12f);AssetDatabase.CreateAsset(m,Art+"/"+name+".mat");return m;}
 static Material SurfaceMaterial(string name,Color color,bool tiled){
  var tex=new Texture2D(128,128);var rng=new System.Random(74);for(int y=0;y<128;y++)for(int x=0;x<128;x++){float n=(float)rng.NextDouble()*.22f+.89f;if(tiled&&(x<2||y<2))n*=.52f;tex.SetPixel(x,y,new Color(n,n,n));}tex.Apply();File.WriteAllBytes(Art+"/"+name+".png",tex.EncodeToPNG());UnityEngine.Object.DestroyImmediate(tex);AssetDatabase.ImportAsset(Art+"/"+name+".png");var m=Material(name,color);m.mainTexture=AssetDatabase.LoadAssetAtPath<Texture2D>(Art+"/"+name+".png");return m;
 }
 static GameObject Box(string name,Vector3 p,Vector3 size,Material mat,bool solid=false){var go=GameObject.CreatePrimitive(PrimitiveType.Cube);go.name=name;go.transform.SetParent(group,false);go.transform.position=p;go.transform.localScale=size;go.GetComponent<Renderer>().sharedMaterial=mat;if(!solid)UnityEngine.Object.DestroyImmediate(go.GetComponent<Collider>());return go;}
 static void Surface(string name,float x0,float x1,float z0,float z1,float y,Material mat){var g=new GameObject(name);g.transform.SetParent(group,false);var m=new Mesh();m.vertices=new[]{new Vector3(x0,y,z0),new Vector3(x0,y,z1),new Vector3(x1,y,z1),new Vector3(x1,y,z0)};m.triangles=new[]{0,1,2,0,2,3};m.uv=new[]{new Vector2(x0,z0),new Vector2(x0,z1),new Vector2(x1,z1),new Vector2(x1,z0)};m.RecalculateNormals();m.RecalculateBounds();AssetDatabase.CreateAsset(m,AssetDatabase.GenerateUniqueAssetPath(Art+"/"+name+".asset"));g.AddComponent<MeshFilter>().sharedMesh=m;g.AddComponent<MeshRenderer>().sharedMaterial=mat;}
 static void Clone(string source,string name,Vector3 bottom,Vector3 scale,float yaw){var src=Find(source);var go=UnityEngine.Object.Instantiate(src.gameObject,group);go.name=name;foreach(var c in go.GetComponentsInChildren<Collider>(true))UnityEngine.Object.DestroyImmediate(c);foreach(var c in go.GetComponentsInChildren<MonoBehaviour>(true))UnityEngine.Object.DestroyImmediate(c);go.transform.localScale=Vector3.Scale(src.lossyScale,scale);go.transform.rotation=Quaternion.Euler(0,yaw,0)*src.rotation;var b=BoundsOf(go);go.transform.position+=bottom-new Vector3(b.center.x,b.min.y,b.center.z);}
 static void Line(string name,Vector3 a,Vector3 b,float width,Material mat){var go=Box(name,(a+b)/2,new Vector3(width,width,(b-a).magnitude),mat);go.transform.rotation=Quaternion.LookRotation(b-a);}
 public static void ValidateRoutes(){Physics.SyncTransforms();int n=0;foreach(float z in new[]{.4f,1.8f,5.5f})for(float x=-26;x<27;x+=.5f){if(!Physics.Raycast(new Vector3(x,.5f,z),Vector3.down,out var hit,1,~0,QueryTriggerInteraction.Ignore)||Mathf.Abs(hit.point.y)>.06f)throw new Exception("Road floor gap: "+x+","+z);n++;}foreach(var p in new[]{new Vector3(-23,.5f,-5),new Vector3(8,.5f,-5),new Vector3(8,.5f,-16),new Vector3(-18,.5f,7),new Vector3(18,.5f,7)})if(!Physics.Raycast(p,Vector3.down,1,~0,QueryTriggerInteraction.Ignore))throw new Exception("Connection floor missing "+p);Debug.Log("MAP_FIX_FLOOR_PASS "+n);}
 public static void Capture(){Directory.CreateDirectory("Artifacts/MapFix");Shot("Overview",new Vector3(-48,48,-48),new Vector3(0,0,2));Shot("Street",new Vector3(-24,1.7f,1),new Vector3(14,2,3));Shot("Junction",new Vector3(3,1.7f,4),new Vector3(8,1,-12));Shot("Hospital",new Vector3(11,1.7f,3),new Vector3(19,1.5f,9));}
 static void Shot(string name,Vector3 p,Vector3 target){var g=new GameObject("ReviewCamera");var c=g.AddComponent<Camera>();c.enabled=false;c.transform.position=p;c.transform.LookAt(target);c.fieldOfView=65;c.farClipPlane=220;c.clearFlags=CameraClearFlags.SolidColor;c.backgroundColor=RenderSettings.fogColor;var rt=new RenderTexture(1280,720,24);var prev=RenderTexture.active;try{c.targetTexture=rt;c.Render();RenderTexture.active=rt;var t=new Texture2D(1280,720,TextureFormat.RGB24,false);t.ReadPixels(new Rect(0,0,1280,720),0,0);t.Apply();File.WriteAllBytes("Artifacts/MapFix/"+name+".png",t.EncodeToPNG());UnityEngine.Object.DestroyImmediate(t);}finally{RenderTexture.active=prev;c.targetTexture=null;rt.Release();UnityEngine.Object.DestroyImmediate(rt);UnityEngine.Object.DestroyImmediate(g);}}
}
}
