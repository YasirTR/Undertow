using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
namespace Undertow.EditorTools {
public static partial class FinishYasirDressing {
 [MenuItem("Undertow/Models/Finalize Yasir visual alignment", true)]
 [MenuItem("Undertow/Models/Polish Yasir dressing", true)]
 [MenuItem("Undertow/Models/Complete Yasir dressing", true)]
 [MenuItem("Undertow/Models/Verify and preview Yasir", true)]
 public static bool CanEditActiveScene() => !EditorApplication.isPlayingOrWillChangePlaymode
  && UnityEngine.SceneManagement.SceneManager.GetActiveScene().path==ScenePath;
 [MenuItem("Undertow/Models/Finalize Yasir visual alignment")]
 public static void FinalAlign(){
  if(!CanEditActiveScene())return;
  all=Objects();paths=Directory.GetFiles("Assets/_Undertow/Models","*.fbx",SearchOption.AllDirectories).Select(p=>p.Replace('\\','/')).ToArray();
  var root=Find("Mother_Seated_Blockout");var model=root.transform.Find("anne");model.localPosition=Vector3.zero;var hip=model.GetComponentsInChildren<Transform>(true).First(t=>t.name.EndsWith(":Hips"));model.position+=root.transform.position+Vector3.up*.52f-hip.position;
  var foot=model.GetComponentsInChildren<Transform>(true).First(t=>t.name.EndsWith(":LeftFoot"));model.position+=Vector3.up*(.06f-foot.position.y);
  File.WriteAllText("Artifacts/YasirFinal/Mother.txt","model="+model.position+" scale="+model.lossyScale+" hip="+hip.position+" foot="+foot.position);
    Hide(Find("Friends_Zone_Placeholder"));
  for(int i=0;i<2;i++){var point=Find("Wardrobe_SearchPoint_"+i);Hide(point);MeshPart(i==0?"oda/ayakkabı kutusu/":"oda/kitaplar/",null,point.transform,"Dressed_WardrobeContents_"+i,point.GetComponent<Collider>().bounds);}
  string src=Directory.GetFiles(Path.GetDirectoryName(PathFor("Chain_link_fence")),"*_texture.png").First();var tex=new Texture2D(2,2,TextureFormat.RGBA32,false);tex.LoadImage(File.ReadAllBytes(src));var px=tex.GetPixels32();for(int i=0;i<px.Length;i++)px[i].a=(byte)(Mathf.Min(px[i].r,Mathf.Min(px[i].g,px[i].b))>150?0:255);tex.SetPixels32(px);tex.Apply();string dest=Folder+"/TEX_Fence_Cutout.png";File.WriteAllBytes(dest,tex.EncodeToPNG());UnityEngine.Object.DestroyImmediate(tex);AssetDatabase.ImportAsset(dest);
  EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene());ReportAndRender();Debug.Log("YASIR_ALIGNMENT_PASS");
 } static Material Surface(string name,string texture,Color color,Vector2 tiling){string p=Folder+"/MAT_Surface_"+name+".mat";var m=AssetDatabase.LoadAssetAtPath<Material>(p);if(!m){m=new Material(Shader.Find("Universal Render Pipeline/Lit"));AssetDatabase.CreateAsset(m,p);}m.SetColor("_BaseColor",color);m.SetFloat("_Smoothness",.15f);if(texture!=null)m.SetTexture("_BaseMap",AssetDatabase.LoadAssetAtPath<Texture2D>(texture));m.SetTextureScale("_BaseMap",tiling);EditorUtility.SetDirty(m);return m;}
 static void Paint(GameObject o,Material mat){var v=o.transform.Find("Visual");if(v){var r=v.GetComponent<Renderer>();if(r)r.sharedMaterial=mat;}}
 [MenuItem("Undertow/Models/Polish Yasir dressing")]
 public static void Polish(){
  if(!CanEditActiveScene())return;
  var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
  all=Objects();paths=Directory.GetFiles("Assets/_Undertow/Models","*.fbx",SearchOption.AllDirectories).Select(p=>p.Replace('\\','/')).ToArray();Decor=Find("Yasir_Dressing_Decor").transform;
  var desk=Find("Dressed_StudyDesk");var b=BoundsOf(desk);desk.transform.localScale=Vector3.Scale(desk.transform.localScale,new Vector3(1,1,.75f/b.size.y)); // imported model local Z is world height
  b=BoundsOf(desk);desk.transform.position+=Vector3.up*(-b.min.y);
  foreach(string n in new[]{"Dressed_Laptop","Dressed_DeskLight","Dressed_Books"}){var prop=Find(n);var pb=BoundsOf(prop);prop.transform.position+=Vector3.up*(BoundsOf(desk).max.y-pb.min.y);}
  Find("Dressed_StudyChair").transform.position+=new Vector3(0,0,.25f);
  // Seat the existing rig using its bones; keep its root and model identity intact.
  var mother=Find("Mother_Seated_Blockout");var model=mother.transform.Find("anne");var bones=model.GetComponentsInChildren<Transform>(true);Func<string,Transform> bone=n=>bones.First(t=>t.name.EndsWith(":"+n));
  float shin=Vector3.Distance(bone("LeftLeg").position,bone("LeftFoot").position);if(shin>.0001f)model.localScale*=.46f/shin;
  var f=mother.transform.forward;
  foreach(string side in new[]{"Left","Right"}) {Aim(bone(side+"ForeArm"),bone(side+"Hand"),(f-Vector3.up*.8f).normalized);Aim(bone(side+"Hand"),bone(side+"HandMiddle1"),f);}
  model.position+=mother.transform.position+Vector3.up*.58f-bone("Hips").position;
  float bottom=float.PositiveInfinity;foreach(var r in model.GetComponentsInChildren<SkinnedMeshRenderer>()){var mesh=new Mesh();r.BakeMesh(mesh);foreach(var p in mesh.vertices)bottom=Mathf.Min(bottom,r.transform.TransformPoint(p).y);UnityEngine.Object.DestroyImmediate(mesh);}model.position-=Vector3.up*bottom;
  // The source chain-link texture has an RGB white backdrop. Create a derived cutout map.
  string fence=PathFor("Chain_link_fence"),folder=Path.GetDirectoryName(fence);string color=Directory.GetFiles(folder,"*_texture.png").First();string cutout=Folder+"/TEX_Fence_Cutout.png";
  if(!File.Exists(cutout)){var tex=new Texture2D(2,2,TextureFormat.RGBA32,false);tex.LoadImage(File.ReadAllBytes(color));var px=tex.GetPixels32();for(int i=0;i<px.Length;i++)px[i].a=(byte)(Mathf.Min(px[i].r,Mathf.Min(px[i].g,px[i].b))>215?0:255);tex.SetPixels32(px);tex.Apply();File.WriteAllBytes(cutout,tex.EncodeToPNG());UnityEngine.Object.DestroyImmediate(tex);AssetDatabase.ImportAsset(cutout);}
  var fm=MaterialFor(fence);fm.SetTexture("_BaseMap",AssetDatabase.LoadAssetAtPath<Texture2D>(cutout));fm.SetFloat("_AlphaClip",1);fm.SetFloat("_Cutoff",.5f);fm.SetFloat("_Cull",0);fm.EnableKeyword("_ALPHATEST_ON");fm.renderQueue=2450;EditorUtility.SetDirty(fm);
  string tiles="Assets/_Undertow/Models/Hastane/Texturelar/Yıpranmış Zeytin Gri Karo Dokusu.png";
  var floor=Surface("HospitalFloor",tiles,Color.white,new Vector2(5,5));Paint(Find("Floor"),floor);
  var walls=Surface("HospitalWalls","Assets/_Undertow/Models/Hastane/Texturelar/Yıpranmış İki Tonlu Duvar Dokusu.png",Color.white,Vector2.one);
  var shell=Find("04_Hospital_ExteriorAndFinalPlaceholder");foreach(Transform t in shell.transform)if(t.name.Contains("Wall")||t.name.StartsWith("HospitalEntrance"))Paint(t.gameObject,walls);
  var soft=Surface("HospitalFabric",null,new Color(.42f,.55f,.55f),Vector2.one);Paint(Find("Hospital_PrivacyScreen"),soft);
  Paint(Find("Hospital_MonitorStand"),Surface("HospitalMetal",null,new Color(.65f,.69f,.67f),Vector2.one));
  var grass=Surface("Grass","Assets/_Undertow/Models/park/yer texture/Pikseli Çim Zemin Dokusu.png",Color.white,new Vector2(5,5));Paint(Find("ParkFloor"),grass);
  var paving=Surface("Paving",tiles,new Color(.65f,.66f,.65f),new Vector2(3,3));var asphalt=Surface("Asphalt",tiles,new Color(.19f,.2f,.21f),new Vector2(8,2));
  foreach(var o in all){if(o.name.StartsWith("Sidewalk_")||o.name=="Park_EntryPath"||o.name=="Park_CrossPath"||o.name.StartsWith("Park_Planter"))Paint(o,paving);if(o.name=="Street_EastWest"||o.name=="Street_WestConnection"||o.name=="Street_DealerAlley"||o.name=="Street_HomeApproach")Paint(o,asphalt);}
  // Extract a clean wall area from the supplied building atlas, without its labels/windows.
  string wallTile=Folder+"/TEX_ExteriorWall.png";if(!File.Exists(wallTile)){var src=new Texture2D(2,2);src.LoadImage(File.ReadAllBytes("Assets/_Undertow/Models/sokak/TEXTURE/Apartman Doku Atlası.png"));int x=(int)(src.width*.785f),y=(int)(src.height*.48f),w=(int)(src.width*.09f),h=(int)(src.height*.32f);var crop=new Texture2D(w,h);crop.SetPixels(src.GetPixels(x,y,w,h));crop.Apply();File.WriteAllBytes(wallTile,crop.EncodeToPNG());UnityEngine.Object.DestroyImmediate(src);UnityEngine.Object.DestroyImmediate(crop);AssetDatabase.ImportAsset(wallTile);}
  var exterior=Surface("ExteriorWall",wallTile,new Color(.8f,.8f,.76f),new Vector2(5,2));
  foreach(var o in all)if(o.name.StartsWith("Building_")||o.name.StartsWith("Distant_Building_")||o.name.Contains("BackdropWall"))Paint(o,exterior);
  // Add simple collision only for newly added furniture that occupies floor space.
  foreach(string n in new[]{"Dressed_StudyDesk","Dressed_StudyChair","Dressed_Bookshelf","Dressed_Bedside","Dressed_Laundry"}){var o=Find(n);var bounds=BoundsOf(o);var col=Decor.Find("Collision_"+n);if(!col){var g=new GameObject("Collision_"+n);g.transform.SetParent(Decor);col=g.transform;g.AddComponent<BoxCollider>();}col.position=bounds.center;col.rotation=Quaternion.identity;col.GetComponent<BoxCollider>().size=bounds.size;}
  AssetDatabase.SaveAssets();EditorSceneManager.SaveScene(scene);ReportAndRender();Debug.Log("YASIR_POLISH_PASS");
 }
}
}
