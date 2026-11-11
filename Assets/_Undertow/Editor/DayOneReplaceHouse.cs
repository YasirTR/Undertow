using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using Undertow.Interaction;
using Undertow.Presentation;
using Undertow.Progression;
namespace Undertow.EditorTools
{
 [InitializeOnLoad] public static class DayOneReplaceHouse
 {
  const string Output="Artifacts/HouseReplacement";
  static DayOneReplaceHouse(){if(File.Exists("Temp/HouseReplaceAudit.request"))EditorApplication.delayCall+=Audit; if(File.Exists("Temp/HouseReplaceApply.request"))EditorApplication.delayCall+=Apply; if(File.Exists("Temp/HouseClearance.request"))EditorApplication.delayCall+=Clearance;
   if(File.Exists("Temp/HouseJewelry.request"))EditorApplication.delayCall+=PlaceJewelry;
   EditorApplication.playModeStateChanged+=state=>{if(state==PlayModeStateChange.EnteredPlayMode && SessionState.GetBool(JewelryKey,false)){Application.runInBackground=true;jewelryStart=EditorApplication.timeSinceStartup;jewelryFrame=Time.frameCount;jewelryStep=0;EditorApplication.update+=CheckJewelry;} if(state==PlayModeStateChange.ExitingPlayMode && SessionState.GetBool(JewelryKey,false)){EditorApplication.update-=CheckJewelry;Application.runInBackground=SessionState.GetBool(JewelryKey+"Background",false);SessionState.SetBool(JewelryKey,false);}};
  }
  const string JewelryKey="Undertow.HouseJewelry";
  static int jewelryFrame,jewelryStep,jewelryDay;
  static double jewelryStart;
  static void PlaceJewelry()
  {
   if(EditorApplication.isCompiling||EditorApplication.isUpdating){EditorApplication.delayCall+=PlaceJewelry;return;}
   if(EditorApplication.isPlayingOrWillChangePlaymode)return;
   File.Delete("Temp/HouseJewelry.request");Directory.CreateDirectory(Output);
   try{
    var scene=SceneManager.GetActiveScene();Require(scene.path.EndsWith("day 1.unity"),"Open Day1.");
    all=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Transform>(true)).ToArray();house=all.Single(t=>t.name=="DayOne_EV_HouseTrial");interior=house.Find("Interior");var gameplay=all.Single(t=>t.name=="DayOne_EV_Gameplay");
    Require(interior.Find("Living_JewelryCabinet")==null,"Jewelry cabinet already placed; preserve edits.");
    EditorSceneManager.SaveScene(scene,Output+"/BeforeJewelry.unity",true);
    var item=all.Select(t=>t.GetComponent<InteractionTarget>()).Single(t=>t!=null && t.stableId=="home.jewelry");
    var conditions=all.Select(t=>t.GetComponent<GddInteractionConditionsPrototype>()).Single(t=>t!=null);var conditionsBefore=EditorJsonUtility.ToJson(conditions);
    var source=interior.Find("Added_Bedside");Require(source!=null,"Small bedroom bedside missing.");
    var cabinet=UnityEngine.Object.Instantiate(source.gameObject,interior).transform;cabinet.name="Living_JewelryCabinet";cabinet.localPosition=new Vector3(-1.70f,source.localPosition.y,1.76f);
    Require(cabinet.GetComponentsInChildren<MonoBehaviour>(true).Length==0,"Cabinet copied gameplay scripts.");
    PrefabUtility.ApplyPrefabInstance(house.gameObject,InteractionMode.AutomatedAction);AssetDatabase.SaveAssets();
    item.transform.SetParent(gameplay,true);item.gameObject.SetActive(true);if(item.visual!=null)item.visual.SetActive(true);
    var tabletop=BoundsOf(cabinet);var b=BoundsOf(item.transform);item.transform.position+=new Vector3(tabletop.center.x-b.center.x,tabletop.max.y+.012f-b.min.y,tabletop.center.z-b.center.z);
    var anchor=item.dustAnchor;Require(anchor!=null,"Original dust anchor missing.");anchor.SetParent(gameplay,true);anchor.position=new Vector3(tabletop.center.x,tabletop.max.y+.003f,tabletop.center.z);
    var dust=all.SelectMany(t=>t.GetComponents<PickupDustTrace>()).Single(t=>t.item==item);Require(dust.trace!=null,"Dust trace reference missing.");dust.trace.transform.SetParent(gameplay,true);dust.trace.transform.position=anchor.position;dust.trace.transform.rotation=Quaternion.Euler(90,0,0);dust.trace.transform.localScale=new Vector3(Mathf.Min(.38f,tabletop.size.x*.8f),Mathf.Min(.25f,tabletop.size.z*.8f),1);dust.forceMissing=false;dust.Refresh();
    Require(EditorJsonUtility.ToJson(conditions)==conditionsBefore,"Story rules changed.");
    b=BoundsOf(item.transform);Require(b.min.y>tabletop.max.y && b.min.x>tabletop.min.x && b.max.x<tabletop.max.x && b.min.z>tabletop.min.z && b.max.z<tabletop.max.z,"Jewelry does not fit cabinet top.");
    var so=new SerializedObject(conditions);var rules=so.FindProperty("rules");jewelryDay=0;
    for(int i=0;i<rules.arraySize;i++){var rule=rules.GetArrayElementAtIndex(i);if(rule.FindPropertyRelative("target").objectReferenceValue==item)jewelryDay=rule.FindPropertyRelative("requiredDay").intValue;}
    Require(jewelryDay>0,"Jewelry story rule missing.");SessionState.SetInt(JewelryKey+"Day",jewelryDay);
    EditorUtility.SetDirty(item);EditorUtility.SetDirty(dust);EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
    File.WriteAllText(Output+"/JewelryApply.txt","PASS: small Added_Bedside cloned into living room; same home.jewelry target moved above top; same dust anchor/trace; unchanged story rules, requiredDay="+jewelryDay+"; cabinet="+tabletop+"; jewelry="+b);
    Selection.activeGameObject=cabinet.gameObject;if(SceneView.lastActiveSceneView!=null)SceneView.lastActiveSceneView.FrameSelected();
    SessionState.SetBool(JewelryKey+"Background",Application.runInBackground);SessionState.SetBool(JewelryKey,true);EditorApplication.delayCall+=()=>EditorApplication.EnterPlaymode();
   }catch(Exception e){File.WriteAllText(Output+"/JewelryApply.txt","FAIL: "+e);Debug.LogException(e);}
  }
  static void JewelryCapture(Camera camera,string name)
  {
   var rt=new RenderTexture(960,720,24);var tex=new Texture2D(960,720,TextureFormat.RGB24,false);var old=RenderTexture.active;var target=camera.targetTexture;float aspect=camera.aspect;
   try{camera.targetTexture=rt;camera.aspect=960f/720;camera.Render();RenderTexture.active=rt;tex.ReadPixels(new Rect(0,0,960,720),0,0);tex.Apply();File.WriteAllBytes(Output+"/"+name+".png",tex.EncodeToPNG());}
   finally{camera.targetTexture=target;camera.aspect=aspect;RenderTexture.active=old;rt.Release();UnityEngine.Object.DestroyImmediate(rt);UnityEngine.Object.DestroyImmediate(tex);}
  }
  static void CheckJewelry()
  {
   try{
    if(EditorApplication.timeSinceStartup-jewelryStart>35)throw new TimeoutException("Jewelry test step="+jewelryStep);
    if(Time.frameCount-jewelryFrame<12)return;jewelryFrame=Time.frameCount;
    var roots=SceneManager.GetActiveScene().GetRootGameObjects();all=roots.SelectMany(g=>g.GetComponentsInChildren<Transform>(true)).ToArray();house=all.Single(t=>t.name=="DayOne_EV_HouseTrial");
    var item=all.Select(t=>t.GetComponent<InteractionTarget>()).Single(t=>t!=null && t.stableId=="home.jewelry");
    var dust=all.SelectMany(t=>t.GetComponents<PickupDustTrace>()).Single(t=>t.item==item);
    var player=UnityEngine.Object.FindFirstObjectByType<PlayerInteractor>();player.GetComponent<Undertow.Player.BlockoutFirstPerson>().enabled=false;player.GetComponent<CharacterController>().enabled=false;Undertow.UI.MenuController.Instance?.Resume();
    if(jewelryStep==0){
     Require(item.gameObject.activeInHierarchy && !item.Collected,"Jewelry not visible.");
     Require(item.available==false && !item.TryInteract(false,out _),"Existing Day1 story gate changed.");
     player.transform.position=house.TransformPoint(new Vector3(-1.7f,.79f,.65f));player.view.transform.position=player.transform.position+Vector3.up*1.62f;player.view.transform.LookAt(item.GetComponent<Collider>().bounds.center);Physics.SyncTransforms();
     Require(player.FindTarget()==item,"Jewelry ray blocked.");
     var progression=UnityEngine.Object.FindFirstObjectByType<PrototypeDayProgression>();var so=new SerializedObject(progression);so.FindProperty("currentDay").intValue=SessionState.GetInt(JewelryKey+"Day",2);so.ApplyModifiedPropertiesWithoutUndo();
     jewelryStep=1;return;
    }
    Require(item.available,"Jewelry did not unlock on original required day.");
    JewelryCapture(player.view,"JewelryBefore");Require(!dust.trace.activeSelf,"Dust visible before pickup.");
    Require(item.TryInteract(false,out _) && item.Collected,"Pickup failed.");dust.Refresh();Require(dust.trace.activeInHierarchy,"Dust did not appear.");
    Require(!item.TryInteract(false,out _),"Duplicate collection.");Require(player.FindTarget()!=item,"Collected jewelry still targetable.");JewelryCapture(player.view,"JewelryAfter");
    item.RestoreCollected(false);dust.Refresh();Require(!dust.trace.activeSelf,"Dust reset failed.");
    File.WriteAllText(Output+"/JewelryPlay.txt","PASS: unique original target, Day1 gate preserved; runtime-only required-day simulation unlocks; real player ray reaches top; pickup once, collider hidden and dust appears/reset. Actual Day2 scene flow not run. frames="+Time.frameCount);
    EditorApplication.ExitPlaymode();
   }catch(Exception e){File.WriteAllText(Output+"/JewelryPlay.txt","FAIL: "+e);Debug.LogException(e);EditorApplication.ExitPlaymode();}
  }
  static void Clearance()
  {
   if(EditorApplication.isCompiling||EditorApplication.isUpdating){EditorApplication.delayCall+=Clearance;return;}
   if(EditorApplication.isPlayingOrWillChangePlaymode)return;
   File.Delete("Temp/HouseClearance.request");var scene=SceneManager.GetActiveScene();
   Require(scene.path.EndsWith("day 1.unity"),"Open Day1.");house=scene.GetRootGameObjects().Single(g=>g.name=="DayOne_EV_HouseTrial").transform;interior=house.Find("Interior");
   var tv=interior.Find("Living_TVStand");var p=tv.localPosition;p.z=-.65f;tv.localPosition=p;
   PrefabUtility.ApplyPrefabInstance(house.gameObject,InteractionMode.AutomatedAction);AssetDatabase.SaveAssets();EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
   File.WriteAllText(Output+"/Clearance.txt","TV moved .6m from living doorway, z=-.65; source model/behavior unchanged.");
   EditorApplication.delayCall+=()=>EditorApplication.ExecuteMenuItem("Undertow/Houses/Check furnished Day1 interior in Play Mode");
  }
  static Transform house,interior;
  static Transform[] all;
  static void Require(bool value,string message){if(!value)throw new InvalidOperationException(message);}
  static Bounds BoundsOf(Transform t)
  {
   var rs=t.GetComponentsInChildren<Renderer>(true).Where(r=>r.enabled && r.gameObject.activeInHierarchy).ToArray();Require(rs.Length>0,"No visible model: "+t.name);
   var b=rs[0].bounds;foreach(var r in rs.Skip(1))b.Encapsulate(r.bounds);return b;
  }
  static Transform Decor(string sourceName,string name,Vector3 bottom,Vector3 maxSize,bool solid=false)
  {
   var source=all.Single(t=>t.name==sourceName && !t.IsChildOf(house));
   var wrapper=new GameObject(name).transform;wrapper.SetParent(interior,false);
   var copy=UnityEngine.Object.Instantiate(source.gameObject,wrapper);copy.name="Model";copy.SetActive(true);copy.transform.localPosition=Vector3.zero;copy.transform.localRotation=source.rotation;copy.transform.localScale=source.lossyScale;
   foreach(var c in copy.GetComponentsInChildren<MonoBehaviour>(true).Reverse())UnityEngine.Object.DestroyImmediate(c);
   foreach(var c in copy.GetComponentsInChildren<Component>(true).Where(c=>c is Collider || c is Rigidbody || c is Animator || c is Camera || c is Light || c is AudioSource).Reverse().ToArray())UnityEngine.Object.DestroyImmediate(c);
   var b=BoundsOf(wrapper);float scale=Mathf.Min(maxSize.x/Mathf.Max(.001f,b.size.x),maxSize.y/Mathf.Max(.001f,b.size.y),maxSize.z/Mathf.Max(.001f,b.size.z));wrapper.localScale=Vector3.one*scale;
   b=BoundsOf(wrapper);var target=house.TransformPoint(bottom);wrapper.position+=new Vector3(target.x-b.center.x,target.y-b.min.y,target.z-b.center.z);
   if(solid){b=BoundsOf(wrapper);var collider=wrapper.gameObject.AddComponent<BoxCollider>();collider.center=wrapper.InverseTransformPoint(b.center);collider.size=b.size/scale;}
   Require(wrapper.GetComponentsInChildren<InteractionTarget>(true).Length==0,"Decor duplicate interaction.");return wrapper;
  }
  static bool OldPlot(Vector3 p)=>p.x>-29 && p.x<-15 && p.z>-17 && p.z<-6;
  static void Apply()
  {
   if(EditorApplication.isCompiling||EditorApplication.isUpdating){EditorApplication.delayCall+=Apply;return;}
   if(EditorApplication.isPlayingOrWillChangePlaymode)return;
   File.Delete("Temp/HouseReplaceApply.request");Directory.CreateDirectory(Output);
   try
   {
    var scene=SceneManager.GetActiveScene();Require(scene.path=="Assets/_Undertow/Scenes/Sandbox/Yasir/day 1.unity","Open Day1.");
    all=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Transform>(true)).ToArray();
    house=all.Single(t=>t.name=="DayOne_EV_HouseTrial");interior=house.Find("Interior");var gameplay=all.Single(t=>t.name=="DayOne_EV_Gameplay");
    Require(house.Find("ReplacedOriginalHome")==null,"Already replaced; preserve edits.");Require(Vector3.Distance(house.lossyScale,Vector3.one)<.001f && Quaternion.Angle(house.rotation,Quaternion.identity)<.1f,"House orientation changed; inspect first.");
    EditorSceneManager.SaveScene(scene,Output+"/Before.unity",true);
    var targets=all.Select(t=>t.GetComponent<InteractionTarget>()).Where(t=>t!=null).ToArray();var originalIds=targets.ToDictionary(t=>t,t=>t.stableId);
    var manifest=new StringBuilder();manifest.AppendLine("OLD house="+house.position+" gameplay="+gameplay.position);
    float f=interior.Find("Walk_02").localPosition.y;
    Decor("Dressed_Bookshelf","Added_Bookshelf",new Vector3(-.04f,f+.012f,-2.35f),new Vector3(.45f,1.7f,1.0f),true);
    var bedside=Decor("Dressed_Bedside","Added_Bedside",new Vector3(2.43f,f+.012f,-1.65f),new Vector3(.45f,.5f,.38f),true);
    float bedsideTop=house.InverseTransformPoint(BoundsOf(bedside).max).y;
    Decor("Dressed_Medicine","Added_Medicine",new Vector3(2.43f,bedsideTop+.01f,-1.65f),new Vector3(.15f,.07f,.1f));
    Decor("Dressed_Bag","Added_Bag",new Vector3(2.18f,f+.012f,-1.05f),new Vector3(.24f,.38f,.28f));
    Decor("Dressed_Laundry","Added_Laundry",new Vector3(3.88f,f+.012f,-.58f),new Vector3(.43f,.5f,.55f));
    Decor("Dressed_FloorLamp","Added_FloorLamp",new Vector3(-3.1f,f+.012f,1.78f),new Vector3(.38f,1.55f,.38f));
    float deskTop=house.InverseTransformPoint(BoundsOf(interior.Find("Bedroom_Desk")).max).y;
    Decor("Dressed_Books","Added_DeskBooks",new Vector3(3.20f,deskTop+.012f,1.70f),new Vector3(.22f,.13f,.16f));
    Decor("NewModel_Industrial_Glow","Added_DeskLamp",new Vector3(3.99f,deskTop+.012f,1.70f),new Vector3(.22f,.3f,.25f));
    var dining=BoundsOf(interior.Find("Kitchen_Table"));var diningLocal=house.InverseTransformPoint(dining.center);
    Decor("NewModel_Turkish_Breakfast","Added_Breakfast",new Vector3(diningLocal.x,house.InverseTransformPoint(dining.max).y+.01f,diningLocal.z),new Vector3(.8f,.22f,.5f));
    house.position=new Vector3(-22,0,-11.5f);gameplay.SetPositionAndRotation(house.position,house.rotation);
    var oldHome=all.Single(t=>t.name=="03_Home");oldHome.gameObject.SetActive(false);manifest.AppendLine("DISABLED "+PathOf(oldHome));
    foreach(var groupName in new[]{"06_GameplayLayout_v4","Yasir_Dressing_Decor"})
     foreach(var child in all.Single(t=>t.name==groupName).Cast<Transform>().Where(t=>OldPlot(t.position)).ToArray()){child.gameObject.SetActive(false);manifest.AppendLine("DISABLED "+PathOf(child));}
    // These roots contain only the old storage/information targets after the real doors were moved.
    foreach(var child in all.Single(t=>t.name=="09_Interactions_Week3_Ege").Cast<Transform>()){Require(child.GetComponentInChildren<InteractionTarget>(true)?.stableId!="home.entrance","Active entrance still in old group.");child.gameObject.SetActive(false);manifest.AppendLine("DISABLED "+PathOf(child));}
    foreach(var t in all.Where(t=>t.name.StartsWith("Düşük_Poli_İç_Mekân") || t.name=="NewModel_Industrial_Glow" || t.name=="NewModel_Turkish_Breakfast" || t.name.StartsWith("Spill_home.drawer.") || t.name=="DustTrace_home.jewelry"))t.gameObject.SetActive(false);
    foreach(var item in new[]{("Bedroom_SoftFill",new Vector3(3.1f,f+1.6f,-1)),("LivingRoom_SoftFill",new Vector3(-2.1f,f+1.6f,.1f)),("StudyDesk_Lamp",new Vector3(3.99f,f+.95f,1.7f))})all.Single(t=>t.name==item.Item1).position=house.TransformPoint(item.Item2);
    var routeRoot=all.Single(t=>t.name=="Phase01_HouseLigth");var route=routeRoot.GetComponent<VisibleLightRoute>();Require(route!=null,"Home route missing.");
    var dealer=targets.Single(t=>t.stableId=="street.dealer");float hall=interior.Find("Walk_02").localPosition.x;
    var path=new[]{dealer.transform.position+Vector3.forward,new Vector3(8,.08f,-7),new Vector3(8,.08f,-5),house.TransformPoint(new Vector3(hall,.08f,6.5f)),house.TransformPoint(new Vector3(hall,.08f,5.0f)),house.TransformPoint(new Vector3(hall,f+.08f,2.85f))};
    var points=route.waypoints.ToList();while(points.Count<path.Length){var point=new GameObject("HomeApproach_"+points.Count).transform;point.SetParent(routeRoot.Find("RoutePoints"),false);points.Add(point);}
    route.waypoints=points.Take(path.Length).ToArray();for(int i=0;i<path.Length;i++)route.waypoints[i].position=path[i];route.Rebuild();EditorUtility.SetDirty(route);
    var bounce=routeRoot.Cast<Transform>().Where(t=>t.GetComponent<Light>()!=null).ToArray();for(int i=0;i<bounce.Length;i++)bounce[i].position=path[Mathf.Min(i,path.Length-1)]+Vector3.up*.8f;
    foreach(var pair in originalIds)Require(pair.Key!=null && pair.Key.stableId==pair.Value,"Original interaction identity changed.");
    foreach(string id in new[]{"home.entrance","home.bedroom.door","home.living.door","home.mirror","home.drug.use"}){var t=targets.Single(t=>t.stableId==id);Require(t.gameObject.activeInHierarchy && t.transform.IsChildOf(gameplay),"Task not moved: "+id);manifest.AppendLine("ACTIVE TASK "+id+" at="+t.transform.position);}
    Require(all.Single(t=>t.name=="Mirror_ObservePoint").IsChildOf(gameplay),"Mirror gate left behind.");
    new GameObject("ReplacedOriginalHome").transform.SetParent(house,false);
    PrefabUtility.ApplyPrefabInstance(house.gameObject,InteractionMode.AutomatedAction);AssetDatabase.SaveAssets();EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
    manifest.AppendLine("PASS: original plot replaced at "+house.position+"; nine existing-model decorations; original IDs kept; Day1 tasks active in new home.");File.WriteAllText(Output+"/Apply.txt",manifest.ToString());
    Selection.activeGameObject=house.gameObject;if(SceneView.lastActiveSceneView!=null)SceneView.lastActiveSceneView.FrameSelected();
   }
   catch(Exception e){File.WriteAllText(Output+"/Apply.txt","FAIL: "+e);Debug.LogException(e);}
  }
  static string PathOf(Transform t)=>t.parent==null?t.name:PathOf(t.parent)+"/"+t.name;
  static void Audit(){
   if(EditorApplication.isCompiling||EditorApplication.isUpdating){EditorApplication.delayCall+=Audit;return;}
   if(EditorApplication.isPlayingOrWillChangePlaymode)return;
   File.Delete("Temp/HouseReplaceAudit.request"); Directory.CreateDirectory(Output);var b=new StringBuilder();
   var all=SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Transform>(true)).ToArray();
   foreach(var root in SceneManager.GetActiveScene().GetRootGameObjects()) b.AppendLine("ROOT "+root.name+" children="+string.Join(",",root.transform.Cast<Transform>().Select(t=>t.name)));
   foreach(var t in all.Where(t=>t.parent!=null && (t.parent.name=="03_Home" || t.parent.name=="06_GameplayLayout_v4" || t.parent.name=="Yasir_Dressing_Decor" || t.parent.name=="New_Day_Models" || t.parent.name.StartsWith("Düşük_Poli"))))
   {b.AppendLine("NODE "+PathOf(t)+" pos="+t.position+" active="+t.gameObject.activeInHierarchy+" R="+t.GetComponentsInChildren<Renderer>(true).Length+" C="+t.GetComponentsInChildren<Collider>(true).Length+" scripts="+string.Join(",",t.GetComponentsInChildren<MonoBehaviour>(true).Where(c=>c!=null).Select(c=>c.GetType().Name).Distinct()));}
   foreach(var t in all.Where(t=>t.name.StartsWith("Dressed_") || t.name.StartsWith("NewModel_") || t.name.Contains("Mother") || t.name.Contains("HomeLayout")))
   {var rs=t.GetComponentsInChildren<Renderer>(true).Where(r=>r.enabled && r.gameObject.activeInHierarchy).ToArray();if(rs.Length>0){var bb=rs[0].bounds;foreach(var r in rs.Skip(1))bb.Encapsulate(r.bounds);b.AppendLine("MODEL "+PathOf(t)+" bounds="+bb);}}
      foreach(var c in all.SelectMany(t=>t.GetComponents<Collider>()).Where(c=>c.enabled && c.gameObject.activeInHierarchy && c.bounds.center.x>-29 && c.bounds.center.x<-15 && c.bounds.center.z>-17 && c.bounds.center.z<-6))b.AppendLine("NEAR_COLLIDER "+PathOf(c.transform)+" bounds="+c.bounds);
   foreach(var r in all.SelectMany(t=>t.GetComponents<Renderer>()).Where(r=>r.enabled && r.gameObject.activeInHierarchy && r.bounds.center.x>-29 && r.bounds.center.x<-15 && r.bounds.center.z>-17 && r.bounds.center.z<-6))b.AppendLine("NEAR_RENDER "+PathOf(r.transform)+" bounds="+r.bounds);
   File.WriteAllText(Output+"/Audit.txt",b.ToString());
  }
 }
}
