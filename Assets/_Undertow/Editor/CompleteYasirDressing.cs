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
 static GameObject[] all;
 static string[] paths;
 static Dictionary<string,Material> materials=new Dictionary<string,Material>();
 static GameObject Find(string name)=>all.First(x=>x.name==name);
 static string PathFor(string key)=>paths.First(p=>p.Contains(key));
 static Transform Decor;
 static void Hide(GameObject root) { foreach(var r in root.GetComponentsInChildren<Renderer>(true)) if(!r.transform.name.StartsWith("Dressed") && !r.transform.GetComponentsInParent<Transform>(true).Any(t=>t.name.StartsWith("Dressed")))r.enabled=false; }
 static void HideNamed(params string[] names) { foreach(var o in all.Where(o=>names.Contains(o.name)))Hide(o); }
 static Bounds VisualBounds(GameObject o) {var c=o.GetComponent<Collider>(); if(c)return c.bounds;var v=o.transform.Find("Visual"); return BoundsOf(v?v.gameObject:o);}
 static GameObject MeshPart(string key,string child,Transform parent,string name,Bounds target,float yaw=0,bool close=false) {
  var old=parent.Find(name); if(old)return old.gameObject;
  string path=PathFor(key);var asset=AssetDatabase.LoadAssetAtPath<GameObject>(path);if(!asset)throw new Exception(path);
  var temp=UnityEngine.Object.Instantiate(asset);temp.transform.position=Vector3.zero;
  var mf=temp.GetComponentsInChildren<MeshFilter>(true).FirstOrDefault(m=>child==null || m.name==child);if(!mf)throw new Exception("Missing mesh "+key+" "+child);
  if(close)mf.transform.localRotation=Quaternion.Euler(270,0,0);
  var source=mf.sharedMesh;var vertices=source.vertices;var matrix=Matrix4x4.Rotate(Quaternion.Euler(0,yaw,0))*mf.transform.localToWorldMatrix;
  var b=new Bounds(matrix.MultiplyPoint3x4(vertices[0]),Vector3.zero);for(int i=0;i<vertices.Length;i++){vertices[i]=matrix.MultiplyPoint3x4(vertices[i]);b.Encapsulate(vertices[i]);}
  Vector3 scale=new Vector3(target.size.x/Mathf.Max(.00001f,b.size.x),target.size.y/Mathf.Max(.00001f,b.size.y),target.size.z/Mathf.Max(.00001f,b.size.z));
  var go=new GameObject(name);go.transform.SetParent(parent,false);go.transform.position=target.center;go.transform.rotation=Quaternion.identity;go.transform.localScale=Vector3.one;
  for(int i=0;i<vertices.Length;i++)vertices[i]=go.transform.InverseTransformPoint(target.center+Vector3.Scale(vertices[i]-b.center,scale));
  var mesh=UnityEngine.Object.Instantiate(source);mesh.name=name;mesh.vertices=vertices;mesh.RecalculateNormals();mesh.RecalculateBounds();
  string meshPath=Folder+"/Meshes/"+name+".asset";Directory.CreateDirectory(Folder+"/Meshes");var existing=AssetDatabase.LoadAssetAtPath<Mesh>(meshPath);if(existing){EditorUtility.CopySerialized(mesh,existing);UnityEngine.Object.DestroyImmediate(mesh);mesh=existing;}else AssetDatabase.CreateAsset(mesh,meshPath);
  go.AddComponent<MeshFilter>().sharedMesh=mesh;go.AddComponent<MeshRenderer>().sharedMaterials=Enumerable.Repeat(MaterialFor(path),mesh.subMeshCount).ToArray();
  UnityEngine.Object.DestroyImmediate(temp);return go;
 }
 static GameObject Model(string key,Transform parent,string name,Vector3 bottom,Vector3 size,float yaw=0,bool exact=false) {
  var old=parent.Find(name);if(old)return old.gameObject;
  string path=PathFor(key);var go=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(path),parent);go.name=name;go.transform.rotation=Quaternion.Euler(0,yaw,0)*go.transform.rotation;
  foreach(var r in go.GetComponentsInChildren<Renderer>(true))r.sharedMaterials=Enumerable.Repeat(MaterialFor(path),r.sharedMaterials.Length).ToArray();
  foreach(var c in go.GetComponentsInChildren<Collider>(true))c.enabled=false;
  var b=BoundsOf(go);Vector3 ratios=new Vector3(size.x/b.size.x,size.y/b.size.y,size.z/b.size.z);
  go.transform.localScale=Vector3.Scale(go.transform.localScale,exact?ratios:Vector3.one*Mathf.Min(ratios.x,ratios.y,ratios.z));b=BoundsOf(go);
  go.transform.position+=new Vector3(bottom.x-b.center.x,bottom.y-b.min.y,bottom.z-b.center.z);return go;
 }
 static GameObject Replace(string target,string key,Vector3 size,float yaw=0) {var o=Find(target);var b=VisualBounds(o);Hide(o);return Model(key,o.transform,"Dressed_"+target,new Vector3(b.center.x,b.min.y,b.center.z),size,yaw);}
 static void Add(string name,string key,Vector3 pos,Vector3 size,float yaw=0) {Model(key,Decor,"Dressed_"+name,pos,size,yaw);}
 [MenuItem("Undertow/Models/Complete Yasir dressing _F8")]
 public static void Complete() {
  var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();if(scene.path!=ScenePath || EditorApplication.isPlaying)throw new Exception("Open Yasir Giydiirme in Edit Mode.");
  Directory.CreateDirectory("Artifacts/YasirDressingBackup");EditorSceneManager.SaveScene(scene,"Artifacts/YasirDressingBackup/BeforeComplete-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+".unity",true);
  all=Objects();paths=Directory.GetFiles("Assets/_Undertow/Models","*.fbx",SearchOption.AllDirectories).Select(p=>p.Replace('\\','/')).ToArray();
  Decor=all.FirstOrDefault(o=>o.name=="Yasir_Dressing_Decor")?.transform;if(!Decor)Decor=new GameObject("Yasir_Dressing_Decor").transform;
  materials.Clear();
  // Preserve all movement roots, collider shapes, persistent IDs and story callbacks.
  foreach(var door in all.Where(o=>o.name=="DoorLeaf")) {
   var b=door.GetComponent<Collider>().bounds;Hide(door);
   MeshPart("oda/kapı/kapı.fbx","Mesh_0.002",door.transform,"Dressed_Door_"+door.transform.parent.name,b,door.transform.eulerAngles.y,true);
  }
  var wardrobe=Find("Search_Wardrobe");Hide(wardrobe);
  MeshPart("oda/gardrop/gardrop.fbx","Mesh_0",wardrobe.transform,"Dressed_WardrobeBody",new Bounds(wardrobe.transform.position,new Vector3(.9f,2f,.7f)));
  for(int i=0;i<2;i++){var o=Find("Wardrobe_Door_"+i);Hide(o);MeshPart("oda/gardrop/gardrop.fbx","Mesh_0.00"+(i+1),o.transform,"Dressed_WardrobeDoor_"+i,o.GetComponent<Collider>().bounds,0,true);}
  var drawers=Find("Search_Drawers");Hide(drawers);
  MeshPart("çekmecelidolap.fbx","Mesh_0",drawers.transform,"Dressed_DrawerCabinet",new Bounds(drawers.transform.position,new Vector3(1.2f,.9f,.65f)),180);
  for(int i=0;i<3;i++) {
   var o=Find("Drawer_Front_"+i);HideNamed("Drawer_Handle_"+i);var v=o.transform.Find("Visual");if(v)Hide(v.gameObject);
   foreach(Transform c in o.transform)if(c.name=="Tray")Hide(c.gameObject);
   MeshPart("çekmecelidolap.fbx","Mesh_0.001",o.transform,"Dressed_Drawer_"+i,new Bounds(o.transform.position+new Vector3(0,0,.23f),new Vector3(1.12f,.24f,.5f)),180,true);
  }
  // Dining furniture and the second tree complete existing placeholder groups.
  var table=Find("BreakfastTable");Hide(table);HideNamed("Table_Leg","Table_Leg_2","Table_Leg_3","Table_Leg_4");
  MeshPart("oda/masa/masa.fbx",null,table.transform,"Dressed_DiningTable",new Bounds(new Vector3(-23.85f,.375f,-13.3f),new Vector3(1.4f,.75f,.85f)));
  Replace("Breakfast_MotherChair","oda/sandalye/masa.fbx",new Vector3(.46f,1,.46f),90);Replace("Breakfast_PlayerEmptyChair","oda/sandalye/masa.fbx",new Vector3(.46f,1,.46f),270);HideNamed("MotherChair_Backrest","PlayerChair_Backrest");
  Replace("Park_TreeTrunk_2","park/lowpoly ağaç/",new Vector3(2,3.7f,2));HideNamed("Park_TreeCanopy_2");
  Replace("LivingRoom_Rug","oda/halı/",new Vector3(2,.08f,2.5f));
  Replace("StreetSign_Pole","sokak/tabela/tabela.fbx",new Vector3(.8f,2.4f,.15f));HideNamed("StreetSign_Plate");Find("StreetSign_Plate").transform.Find("Visual_Model")?.gameObject.SetActive(false);
  Replace("Hospital_ReceptionCounter","Clipboard_Desk",new Vector3(2,1,.9f));
  Replace("Hospital_Bin","park/çöplük/",new Vector3(.45f,.7f,.45f));
  // Window frames use the existing wall openings; colliders remain on the original walls.
  Add("BedroomWindow","oda/pencere/",new Vector3(-17.02f,1.1f,-11.35f),new Vector3(.2f,1,1.5f),90);HideNamed("Window_Mullion");
  Replace("Hospital_Window_Placeholder","oda/pencere/",new Vector3(2,1.5f,.18f));
  foreach(var o in all.Where(o=>o.name.StartsWith("Facade_Window"))) {var b=VisualBounds(o);Hide(o);Model("oda/pencere/",o.transform,"Dressed_"+o.name,new Vector3(b.center.x,b.min.y,b.center.z),new Vector3(b.size.x,b.size.y,.18f),b.center.z>0?180:0,true);}
  foreach(var o in all.Where(o=>o.name.StartsWith("Facade_Door"))) {var b=VisualBounds(o);Hide(o);Model("Rusty_Bunker_Door",o.transform,"Dressed_"+o.name,new Vector3(b.center.x,b.min.y,b.center.z),new Vector3(b.size.x,b.size.y,.16f),b.center.z>0?180:0,true);}
  foreach(string n in new[]{"Park_BackFence","Park_WestFence","Park_EastFence"}) {
   var o=Find(n);var b=VisualBounds(o);Hide(o);bool wide=b.size.x>b.size.z;int count=wide?5:5;float length=(wide?b.size.x:b.size.z)/count;
   for(int i=0;i<count;i++){var pos=b.center+(wide?Vector3.right:Vector3.forward)*((i+.5f)*length-(wide?b.size.x:b.size.z)/2);pos.y=b.min.y;Model("Chain_link_fence",o.transform,"Dressed_"+n+"_"+i,pos,wide?new Vector3(length,b.size.y,.12f):new Vector3(.12f,b.size.y,length),wide?0:90,true);}
  }
  foreach(var o in all.Where(o=>o.name=="Street_Closure" || o.name=="Street_Closure_2" || o.name=="Alley_Closure")) {var b=VisualBounds(o);Hide(o);Model("tasbariyer.fbx",o.transform,"Dressed_"+o.name,new Vector3(b.center.x,b.min.y,b.center.z),b.size,0,true);}
  // Small props stay off the existing interaction approaches and walking routes.
  Add("StudyDesk","oda/masa/masa.fbx",new Vector3(-17.8f,0,-8.5f),new Vector3(1,.75f,.55f));
  Add("StudyChair","oda/sandalye/masa.fbx",new Vector3(-17.8f,0,-9.15f),new Vector3(.42f,.95f,.42f));
  Add("Laptop","oda/laptop/",new Vector3(-17.8f,.75f,-8.45f),new Vector3(.4f,.3f,.3f));
  Add("DeskLight","oda/lamba/",new Vector3(-18.18f,.75f,-8.35f),new Vector3(.2f,.35f,.2f));
  Add("Books","oda/kitaplar/",new Vector3(-17.45f,.75f,-8.45f),new Vector3(.2f,.18f,.3f));
  Add("Bedside","oda/komodin/",new Vector3(-19.05f,0,-12.55f),new Vector3(.5f,.55f,.45f));
  Add("Medicine","oda/ilaç kutusu/",new Vector3(-19.05f,.55f,-12.55f),new Vector3(.15f,.12f,.12f));
  Add("Laundry","oda/çamaşır sepeti/",new Vector3(-17.4f,0,-12.55f),new Vector3(.38f,.55f,.38f));
  Add("Shoebox","oda/ayakkabı kutusu/",new Vector3(-19.6f,0,-12.75f),new Vector3(.35f,.2f,.25f));
  Add("Bag","oda/çanta/",new Vector3(-17.4f,0,-9.15f),new Vector3(.3f,.45f,.25f));
  Add("Radiator","oda/kalorifer/",new Vector3(-17.15f,.1f,-11.35f),new Vector3(.18f,.6f,1),90);
  Add("Bookshelf","Rustic_Wooden_Bookshe",new Vector3(-26.65f,0,-14.1f),new Vector3(.45f,1.9f,1.3f),90);
  Add("FloorLamp","Vintage_Floor_Lamp",new Vector3(-26.45f,0,-9.3f),new Vector3(.45f,1.65f,.45f));
  Add("Vase","Blue_Granite_Vase",new Vector3(-23.85f,.76f,-13.55f),new Vector3(.18f,.3f,.18f));
  Add("CigarettePack","oda/sigara falan/",new Vector3(-24.6f,.76f,-13.55f),new Vector3(.12f,.08f,.12f));
  Add("ShrubWest","park/çalılık/",new Vector3(-23.2f,0,18.6f),new Vector3(1.2f,1,1.2f));
  Add("ShrubEast","park/çalılık/",new Vector3(-12.6f,0,18.6f),new Vector3(1.2f,.8f,1.2f));
  Add("ParkBall","park/top/",new Vector3(-13.3f,.05f,12),new Vector3(.22f,.22f,.22f));
  Add("ParkLitter","park/yerdeki çöp/",new Vector3(-12.6f,.02f,9.7f),new Vector3(.6f,.08f,.6f));
  Add("AlleyTire","Worn_Tire",new Vector3(10.8f,0,-15.8f),new Vector3(.65f,.65f,.3f));
  Add("ACNorth","klima dış ünitesi/",new Vector3(4.6f,3,7.75f),new Vector3(1,.65f,.35f),180);
  Add("ACSouth","klima dış ünitesi/",new Vector3(14,3,-3.7f),new Vector3(1,.65f,.35f));
  Add("Satellite","tv uydusu/",new Vector3(4.4f,5.7f,9),new Vector3(1.1f,1.2f,.8f));
  PoseMother(); UpgradeExistingMaterials();
  AssetDatabase.SaveAssets();EditorSceneManager.SaveScene(scene);Debug.Log("YASIR_COMPLETE_GEOMETRY_PASS");
  ReportAndRender();
 }
 static Material MaterialFor(string path) {
  if(materials.TryGetValue(path,out var cached))return cached;
  string id=AssetDatabase.AssetPathToGUID(path).Substring(0,12);string mp=Folder+"/MAT_Full_"+id+".mat";
  var mat=AssetDatabase.LoadAssetAtPath<Material>(mp);if(!mat){mat=new Material(Shader.Find("Universal Render Pipeline/Lit"));AssetDatabase.CreateAsset(mat,mp);}
  string dir=Path.GetDirectoryName(path);var png=Directory.GetFiles(dir,"*.png").Select(p=>p.Replace('\\','/')).ToArray();
  string color=png.FirstOrDefault(p=>p.EndsWith("_texture.png"))??png.FirstOrDefault(p=>!p.Contains("normal")&&!p.Contains("roughness")&&!p.Contains("metallic"));
  if(color!=null)mat.SetTexture("_BaseMap",AssetDatabase.LoadAssetAtPath<Texture2D>(color));
  string normal=png.FirstOrDefault(p=>p.EndsWith("_normal.png"));
  if(normal!=null){string dest=Folder+"/TEX_"+id+"_Normal.png";if(!File.Exists(dest)){File.Copy(normal,dest);AssetDatabase.ImportAsset(dest);var imp=(TextureImporter)AssetImporter.GetAtPath(dest);imp.textureType=TextureImporterType.NormalMap;imp.maxTextureSize=1024;imp.SaveAndReimport();}mat.SetTexture("_BumpMap",AssetDatabase.LoadAssetAtPath<Texture2D>(dest));mat.EnableKeyword("_NORMALMAP");}
  string metal=png.FirstOrDefault(p=>p.EndsWith("_metallic.png")),rough=png.FirstOrDefault(p=>p.EndsWith("_roughness.png"));
  if(rough!=null){string dest=Folder+"/TEX_"+id+"_MetalSmooth.png";if(!File.Exists(dest)){var rt=new Texture2D(2,2,TextureFormat.RGBA32,false,true);rt.LoadImage(File.ReadAllBytes(rough));var mt=new Texture2D(2,2,TextureFormat.RGBA32,false,true);if(metal!=null)mt.LoadImage(File.ReadAllBytes(metal));int n=512;var px=new Color32[n*n];var rp=rt.GetPixels32();var mm=metal!=null?mt.GetPixels32():null;for(int y=0;y<n;y++)for(int x=0;x<n;x++){byte r=rp[(y*rt.height/n)*rt.width+x*rt.width/n].r;byte m=mm!=null?mm[(y*mt.height/n)*mt.width+x*mt.width/n].r:(byte)0;px[y*n+x]=new Color32(m,0,0,(byte)(255-r));}var packed=new Texture2D(n,n,TextureFormat.RGBA32,false,true);packed.SetPixels32(px);packed.Apply();File.WriteAllBytes(dest,packed.EncodeToPNG());UnityEngine.Object.DestroyImmediate(rt);UnityEngine.Object.DestroyImmediate(mt);UnityEngine.Object.DestroyImmediate(packed);AssetDatabase.ImportAsset(dest);var imp=(TextureImporter)AssetImporter.GetAtPath(dest);imp.sRGBTexture=false;imp.SaveAndReimport();}mat.SetTexture("_MetallicGlossMap",AssetDatabase.LoadAssetAtPath<Texture2D>(dest));mat.SetFloat("_Metallic",1);mat.SetFloat("_Smoothness",1);mat.EnableKeyword("_METALLICSPECGLOSSMAP");}
  else mat.SetFloat("_Smoothness",.25f);
  mat.SetColor("_BaseColor",Color.white);EditorUtility.SetDirty(mat);materials[path]=mat;return mat;
 }
 static void UpgradeExistingMaterials(){foreach(var o in Objects().Where(o=>o.name=="Visual_Model")){string p=PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(o);if(string.IsNullOrEmpty(p)||!p.EndsWith(".fbx"))continue;foreach(var r in o.GetComponentsInChildren<Renderer>(true))r.sharedMaterials=Enumerable.Repeat(MaterialFor(p),r.sharedMaterials.Length).ToArray();}}
 static void Aim(Transform bone,Transform next,Vector3 direction){bone.rotation=Quaternion.FromToRotation(next.position-bone.position,direction)*bone.rotation;}
 static void PoseMother(){
  var root=Find("Mother_Seated_Blockout");var model=root.transform.Find("anne");if(!model)throw new Exception("Existing mother model missing");
  var bones=model.GetComponentsInChildren<Transform>(true);Func<string,Transform> bone=n=>bones.First(b=>b.name.EndsWith(":"+n));
  var hip=bone("Hips");Vector3 up=Vector3.up,forward=root.transform.forward;
  Aim(bone("Spine"),bone("Spine1"),up);Aim(bone("Spine1"),bone("Spine2"),up);Aim(bone("Neck"),bone("Head"),up);
  foreach(var side in new[]{"Left","Right"}){Aim(bone(side+"UpLeg"),bone(side+"Leg"),forward);Aim(bone(side+"Leg"),bone(side+"Foot"),-up);Aim(bone(side+"Foot"),bone(side+"ToeBase"),forward);Aim(bone(side+"Arm"),bone(side+"ForeArm"),(-up+forward*.2f).normalized);Aim(bone(side+"ForeArm"),bone(side+"Hand"),forward);}
  model.position+=root.transform.position+up*.58f-hip.position;
  foreach(var t in root.GetComponentsInChildren<Transform>(true))if(t.name=="Visual" && !t.IsChildOf(model))t.gameObject.SetActive(false);
  foreach(var r in model.GetComponentsInChildren<SkinnedMeshRenderer>()){r.updateWhenOffscreen=true;r.sharedMaterials=Enumerable.Repeat(MaterialFor(PathFor("Anne Model/anne.fbx")),r.sharedMaterials.Length).ToArray();}
 }
 [MenuItem("Undertow/Models/Verify and preview Yasir _F6")]
 public static void ReportAndRender(){
  all=Objects();var lines=new List<string>();var targets=all.Select(o=>o.GetComponent<InteractionTarget>()).Where(x=>x).ToArray();
  if(targets.Select(t=>t.stableId).Distinct().Count()!=targets.Length)throw new Exception("Duplicate interaction ID");
  foreach(var t in targets)lines.Add(t.stableId+" moving="+(t.movingPart?t.movingPart.name:"none"));
  foreach(var r in all.SelectMany(o=>o.GetComponents<Renderer>()))if(r.enabled && r.gameObject.activeInHierarchy)foreach(var m in r.sharedMaterials)if(!m || !m.shader)throw new Exception("Missing material "+r.name);
  Directory.CreateDirectory("Artifacts/YasirFinal");File.WriteAllLines("Artifacts/YasirFinal/Validation.txt",lines);
  var views=new[]{("Living",new Vector3(-22.5f,1.65f,-9.1f),new Vector3(-25.5f,1,-11.8f)),("Bedroom",new Vector3(-20.4f,1.65f,-9.5f),new Vector3(-18.4f,.8f,-11.2f)),("Wardrobe",new Vector3(-19.5f,1.5f,-10.1f),new Vector3(-20.35f,1,-12.5f)),("Drawers",new Vector3(-19.2f,1.5f,-10.6f),new Vector3(-19.25f,.45f,-8.45f)),("Park",new Vector3(-18,2,7),new Vector3(-18,1,15)),("Hospital",new Vector3(18,2,12),new Vector3(21,1,17))};
  foreach(var view in views)RenderView(view.Item1,view.Item2,view.Item3);
  Debug.Log("YASIR_FINAL_VALIDATE_PASS targets="+targets.Length);
 }
 public static void CaptureOpenViews(){RenderView("OpenWardrobe",new Vector3(-19.5f,1.5f,-10.1f),new Vector3(-20.35f,1,-12.5f));RenderView("OpenDrawers",new Vector3(-19.2f,1.5f,-10.6f),new Vector3(-19.25f,.45f,-8.45f));RenderView("OpenDoor",new Vector3(-23,1.65f,-9.5f),new Vector3(-23,1,-8));} static void RenderView(string name,Vector3 position,Vector3 target){var go=new GameObject("TemporaryPreviewCamera");var cam=go.AddComponent<Camera>();cam.transform.position=position;cam.transform.LookAt(target);cam.fieldOfView=65;var light=go.AddComponent<Light>();light.type=LightType.Point;light.range=20;light.intensity=3;var rt=new RenderTexture(1000,700,24);cam.targetTexture=rt;cam.Render();var previous=RenderTexture.active;RenderTexture.active=rt;var tex=new Texture2D(1000,700,TextureFormat.RGB24,false);tex.ReadPixels(new Rect(0,0,1000,700),0,0);tex.Apply();File.WriteAllBytes("Artifacts/YasirFinal/"+name+".png",tex.EncodeToPNG());RenderTexture.active=previous;cam.targetTexture=null;UnityEngine.Object.DestroyImmediate(tex);UnityEngine.Object.DestroyImmediate(rt);UnityEngine.Object.DestroyImmediate(go);}
}
}
