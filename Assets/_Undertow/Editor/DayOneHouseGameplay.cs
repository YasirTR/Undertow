using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Undertow.Interaction;
using Undertow.Presentation;
using Undertow.Progression;
using Undertow.UI;
namespace Undertow.EditorTools
{
    [InitializeOnLoad] public static class DayOneHouseGameplay
    {
        const string Output="Artifacts/HouseInterior";
        static DayOneHouseGameplay()
        {
                        if(File.Exists("Temp/HouseGameplayAudit.request")) EditorApplication.delayCall+=Audit;
            if(File.Exists("Temp/HouseGameplayApply.request")) EditorApplication.delayCall+=Apply;
            if(File.Exists("Temp/HouseGameplayCheck.request")) EditorApplication.delayCall+=StartChecks;
            EditorApplication.playModeStateChanged+=state=>{
                if(state==PlayModeStateChange.EnteredPlayMode && SessionState.GetBool(Key,false)) {Application.runInBackground=true;start=EditorApplication.timeSinceStartup;step=0;frame=Time.frameCount;EditorApplication.update+=Tick;}
                if(state==PlayModeStateChange.ExitingPlayMode && SessionState.GetBool(Key,false)) {EditorApplication.update-=Tick;Application.runInBackground=SessionState.GetBool(Key+"Background",false);SessionState.SetBool(Key,false);}
            };
        }
        const string Key="Undertow.HouseGameplay";
        static Transform house, interior, gameplay;
        static double start;
        static int step,frame;
        static Transform[] all;
        static void Require(bool value,string message){if(!value)throw new InvalidOperationException(message);}
        static InteractionTarget Target(string id) => all.Select(t=>t.GetComponent<InteractionTarget>()).Single(t=>t!=null && t.stableId==id);
        static Bounds BoundsOf(Transform root)
        {
            var rs=root.GetComponentsInChildren<Renderer>(true).Where(r=>r.enabled && r.gameObject.activeInHierarchy).ToArray();Require(rs.Length>0,"No model: "+root.name);
            var b=rs[0].bounds;foreach(var r in rs.Skip(1))b.Encapsulate(r.bounds);return b;
        }
        static void MoveDoor(InteractionTarget target,Vector3 hinge,float yaw)
        {
            target.transform.SetParent(gameplay,true); target.transform.localScale=new Vector3(1.15f,.95f,1);
            target.transform.SetPositionAndRotation(house.TransformPoint(hinge),house.rotation*Quaternion.Euler(0,yaw,0));
            // The existing hinge/leaf/model/collider references and callbacks remain the same objects.
            Require(target.movingPart==target.transform,"Unexpected door hinge.");
            EditorUtility.SetDirty(target);
        }
        static void Apply()
        {
            if(EditorApplication.isCompiling || EditorApplication.isUpdating){EditorApplication.delayCall+=Apply;return;}
            if(EditorApplication.isPlayingOrWillChangePlaymode)return;
            File.Delete("Temp/HouseGameplayApply.request"); Directory.CreateDirectory(Output);
            try
            {
                var scene=SceneManager.GetActiveScene();Require(scene.path=="Assets/_Undertow/Scenes/Sandbox/Yasir/day 1.unity","Open Day1.");
                Require(!scene.GetRootGameObjects().Any(g=>g.name=="DayOne_EV_Gameplay"),"Gameplay already placed; preserve edits.");
                if(!File.Exists(Output+"/BeforeGameplay.unity")) EditorSceneManager.SaveScene(scene,Output+"/BeforeGameplay.unity",true);
                all=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Transform>(true)).ToArray();
                house=all.Single(t=>t.name=="DayOne_EV_HouseTrial");interior=house.Find("Interior");
                var entrance=Target("home.entrance");var room=Target("home.bedroom.door");var mirror=Target("home.mirror");var powder=Target("home.drug.use");
                var ids=all.Select(t=>t.GetComponent<InteractionTarget>()).Where(t=>t!=null).Select(t=>t.stableId).ToArray();Require(ids.Distinct().Count()==ids.Length,"Existing duplicate IDs.");
                float floor=interior.Find("Walk_02").localPosition.y,hall=interior.Find("Walk_02").localPosition.x;
                // Remove only the provisional furnishings from this task; architecture/collision stays.
                foreach(var child in interior.Cast<Transform>().Where(t=>t.name.StartsWith("Coffee_Table") || t.name=="Kitchen_Lower_Cabinets" || t.name=="Kitchen_Worktop" || t.name=="Kitchen_Upper_Cabinets" || t.name.EndsWith("_Fixture")).ToArray()) UnityEngine.Object.DestroyImmediate(child.gameObject);
                all=all.Where(t=>t!=null).ToArray();
                var lamp=all.Single(t=>t.name=="CeilingFixture_ExistingModel" && !t.IsChildOf(house));
                foreach(var light in interior.Cast<Transform>().Where(t=>t.name.EndsWith("_Light")).ToArray())
                {
                    var model=UnityEngine.Object.Instantiate(lamp.gameObject,interior);model.name=light.name.Replace("_Light","_LampModel");model.SetActive(true);
                    foreach(var c in model.GetComponentsInChildren<Component>(true).Where(c=>c is MonoBehaviour || c is Collider || c is Light || c is Camera || c is AudioSource || c is Rigidbody).Reverse().ToArray()) UnityEngine.Object.DestroyImmediate(c);
                    foreach(var r in model.GetComponentsInChildren<Renderer>(true))r.enabled=true;
                    var b=BoundsOf(model.transform);model.transform.position+=new Vector3(light.position.x-b.center.x,house.position.y+floor+2.05f-b.max.y,light.position.z-b.center.z);
                }
                PrefabUtility.ApplyPrefabInstance(house.gameObject,InteractionMode.AutomatedAction);AssetDatabase.SaveAssets();
                gameplay=new GameObject("DayOne_EV_Gameplay").transform;gameplay.SetPositionAndRotation(house.position,house.rotation);
                var living=UnityEngine.Object.Instantiate(entrance.gameObject).GetComponent<InteractionTarget>();living.name="LivingRoom_Door";living.stableId="home.living.door";living.displayName="Salon kapısı";living.canLock=false;
                MoveDoor(entrance,new Vector3(hall-.575f,floor,2.14f),0);
                MoveDoor(room,new Vector3(hall+.70f,floor,.275f),270); room.openEuler=new Vector3(0,180,0);
                MoveDoor(living,new Vector3(hall-.70f,floor,1.425f),90);
                // The original reflection plane and condition anchor move by exactly the same delta.
                var planar=all.Select(t=>t.GetComponent<PlanarMirror>()).Single(t=>t!=null);
                Vector3 mirrorPosition=house.TransformPoint(new Vector3(4.27f,floor+1.20f,-.28f));var delta=mirrorPosition-mirror.transform.position;
                mirror.transform.SetParent(gameplay,true);mirror.transform.position=mirrorPosition;
                planar.transform.SetParent(gameplay,true);planar.transform.position+=delta;
                var observe=all.Single(t=>t.name=="Mirror_ObservePoint");observe.SetParent(gameplay,true);observe.position=house.TransformPoint(new Vector3(3.10f,floor,-.28f));
                var cabinet=interior.Find("Bedroom_Drawers");var cb=BoundsOf(cabinet);var pb=BoundsOf(powder.transform);
                powder.transform.SetParent(gameplay,true);powder.transform.position+=new Vector3(cb.center.x-pb.center.x,cb.max.y+.018f-pb.min.y,cb.center.z-pb.center.z);
                // Retarget the existing return-home guide, preserving the dealer's enable/disable callbacks.
                var route=all.Where(t=>t.name=="Phase01_HouseLigth").Select(t=>t.GetComponent<VisibleLightRoute>()).SingleOrDefault();
                if(route!=null && route.waypoints.Length>1)
                {
                    var dealer=Target("street.dealer");var path=new[]{dealer.transform.position+Vector3.forward,new Vector3(8,.08f,-7),new Vector3(8,.08f,-10),house.TransformPoint(new Vector3(hall,.08f,5.0f)),house.TransformPoint(new Vector3(hall,floor+.08f,2.85f))};
                    for(int i=0;i<route.waypoints.Length;i++) {float t=(float)i/(route.waypoints.Length-1)*(path.Length-1);int a=Mathf.Min((int)t,path.Length-2);route.waypoints[i].position=Vector3.Lerp(path[a],path[a+1],t-a);}
                    route.Rebuild();EditorUtility.SetDirty(route);
                }
                Require(mirror.GetComponentInChildren<Renderer>(true)!=null && planar.viewer!=null && planar.surface!=null,"Mirror references lost.");
                Require(powder.GetComponent<DrugUseOnInteraction>()!=null,"Powder behavior lost.");
                Require(scene.GetRootGameObjects().Sum(g=>g.GetComponentsInChildren<Transform>(true).Sum(t=>GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject)))==0,"Missing script.");
                foreach(var t in new[]{entrance,room,living,mirror,powder})EditorUtility.SetDirty(t.transform);
                RetargetMirrorArea(); EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
                File.WriteAllText(Output+"/GameplayApply.txt","PASS: original entrance/bedroom door/mirror/reflection/observe/powder moved, IDs/callbacks kept; unique living door; provisional cabinets/coffee table/fixtures removed; existing lamp models reused; home route updated="+(route!=null));
                EditorApplication.delayCall+=StartChecks;
            }
            catch(Exception e){File.WriteAllText(Output+"/GameplayApply.txt","FAIL: "+e);Debug.LogException(e);}
        }
        static void RetargetMirrorArea()
        {
            var conditions=all.Select(t=>t.GetComponent<GddInteractionConditionsPrototype>()).Single(t=>t!=null);
            var so=new SerializedObject(conditions);var rules=so.FindProperty("rules");
            for(int i=0;i<rules.arraySize;i++)
            {
                var rule=rules.GetArrayElementAtIndex(i);var target=rule.FindPropertyRelative("target").objectReferenceValue as InteractionTarget;
                if(target!=null && target.stableId=="home.mirror" && rule.FindPropertyRelative("requiredDay").intValue==1)
                    rule.FindPropertyRelative("areaCenter").objectReferenceValue=all.Single(t=>t.name=="Mirror_ObservePoint");
            }
            so.ApplyModifiedPropertiesWithoutUndo();EditorUtility.SetDirty(conditions);
        }
        static void StartChecks()
        {
            if(EditorApplication.isCompiling || EditorApplication.isUpdating){EditorApplication.delayCall+=StartChecks;return;}
            if(EditorApplication.isPlayingOrWillChangePlaymode)return;
            File.Delete("Temp/HouseGameplayCheck.request");
            var scene=SceneManager.GetActiveScene();Require(scene.path.EndsWith("day 1.unity"),"Open Day1.");
            all=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Transform>(true)).ToArray();
            house=all.Single(t=>t.name=="DayOne_EV_HouseTrial");interior=house.Find("Interior");gameplay=all.Single(t=>t.name=="DayOne_EV_Gameplay");
            float floor=interior.Find("Walk_02").localPosition.y,hall=interior.Find("Walk_02").localPosition.x;
            var room=Target("home.bedroom.door");MoveDoor(room,new Vector3(hall+.70f,floor,.275f),270);room.openEuler=new Vector3(0,180,0);EditorUtility.SetDirty(room);
            RetargetMirrorArea(); EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
            File.WriteAllText(Output+"/GameplayPlay.txt","RUNNING: doors, powder, mirror, Day2.");
            SessionState.SetBool(Key+"Background",Application.runInBackground);SessionState.SetBool(Key,true);EditorApplication.EnterPlaymode();
        }
        static void Capture(Camera camera,string name)
        {
            var rt=new RenderTexture(960,720,24);var tex=new Texture2D(960,720,TextureFormat.RGB24,false);var previous=RenderTexture.active;var oldTarget=camera.targetTexture;float aspect=camera.aspect;
            try{camera.targetTexture=rt;camera.aspect=960f/720f;camera.Render();RenderTexture.active=rt;tex.ReadPixels(new Rect(0,0,960,720),0,0);tex.Apply();File.WriteAllBytes(Output+"/"+name+".png",tex.EncodeToPNG());}
            finally{camera.targetTexture=oldTarget;camera.aspect=aspect;RenderTexture.active=previous;rt.Release();UnityEngine.Object.DestroyImmediate(rt);UnityEngine.Object.DestroyImmediate(tex);}
        }
        static void Tick()
        {
            try
            {
                if(EditorApplication.timeSinceStartup-start>50)throw new TimeoutException("House gameplay test at step="+step);
                if(Time.frameCount-frame<12)return; frame=Time.frameCount;
                var scene=SceneManager.GetActiveScene();
                if(scene.path.EndsWith("day 2.unity"))
                {
                    Require(step==3,"Unexpected scene transition.");Require(UnityEngine.Object.FindFirstObjectByType<DayTwoFlow>()!=null,"Day2 flow missing.");
                    File.WriteAllText(Output+"/GameplayPlay.txt","PASS: three doors ray/open/close, bedroom F lock; unique IDs; model-only furnishing; powder ray + once-only consumption; mirror ray, consumption gate and fade -> Day2; frames="+Time.frameCount);
                    EditorApplication.ExitPlaymode();return;
                }
                all=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Transform>(true)).ToArray();
                house=all.Single(t=>t.name=="DayOne_EV_HouseTrial");interior=house.Find("Interior");
                var player=UnityEngine.Object.FindFirstObjectByType<PlayerInteractor>();var movement=player.GetComponent<Undertow.Player.BlockoutFirstPerson>();movement.enabled=false;MenuController.Instance?.Resume();
                var cc=player.GetComponent<CharacterController>();cc.enabled=false;
                var progression=UnityEngine.Object.FindFirstObjectByType<PrototypeDayProgression>();var mirror=Target("home.mirror");var powder=Target("home.drug.use");
                if(step==0)
                {
                    player.transform.position=house.position+new Vector3(0,0,7);
                    Require(!progression.DrugConsumed && !mirror.available && !mirror.TryInteract(false,out _),"Mirror consumed gate broken.");
                    foreach(string id in new[]{"home.entrance","home.bedroom.door","home.living.door"})
                    {
                        var door=Target(id);var collider=door.GetComponentsInChildren<BoxCollider>().First(c=>c.enabled);var point=collider.bounds.center;
                        var normal=door.transform.forward;player.view.transform.position=point+normal*1.2f;player.view.transform.LookAt(point);Physics.SyncTransforms();
                        Require(player.FindTarget()==door,"Door ray blocked: "+id);
                        Require(door.TryInteract(false,out _),"Cannot open: "+id);door.Tick(2);Require(door.IsOpen,"Door cannot finish opening: "+id);
                        Require(door.TryInteract(false,out _),"Cannot close: "+id);door.Tick(2);Require(!door.IsOpen && !door.IsMoving,"Door cannot close: "+id);
                        if(door.canLock){Require(door.TryInteract(true,out _) && door.locked,"F lock failed.");Require(!door.TryInteract(false,out _),"Locked door opened.");Require(door.TryInteract(true,out _) && !door.locked,"F unlock failed.");}
                        door.TryInteract(false,out _);door.Tick(2);
                    }
                    var targets=all.Select(t=>t.GetComponent<InteractionTarget>()).Where(t=>t!=null).ToArray();Require(targets.Select(t=>t.stableId).Distinct().Count()==targets.Length,"Duplicate IDs.");
                    Require(!interior.Cast<Transform>().Any(t=>t.name.StartsWith("Coffee_Table") || t.name.StartsWith("Kitchen_Lower") || t.name.StartsWith("Kitchen_Upper") || t.name.EndsWith("_Fixture")),"Provisional furnishings remain.");
                    step=1;return;
                }
                if(step==1)
                {
                    var b=powder.GetComponent<BoxCollider>().bounds;player.transform.position=new Vector3(b.center.x,house.position.y+.79f,b.center.z-1.0f);
                    player.view.transform.position=player.transform.position+Vector3.up*1.62f;player.view.transform.LookAt(b.center);Physics.SyncTransforms();
                    Require(player.FindTarget()==powder,"Powder on cabinet ray blocked.");
                    Capture(player.view,"PowderInNewHouse");
                    Require(powder.TryInteract(false,out _) && progression.DrugConsumed && !powder.gameObject.activeSelf,"Consumption failed.");
                    Require(player.FindTarget()!=powder && progression.DrugConsumed,"Consumed package still reachable.");step=2;return;
                }
                if(step==2)
                {
                    var planar=all.Select(t=>t.GetComponent<PlanarMirror>()).Single(t=>t!=null);var p=planar.surface.bounds.center;
                    player.transform.position=house.TransformPoint(new Vector3(3.05f,.79f,-.28f));player.view.transform.position=player.transform.position+Vector3.up*1.62f;player.view.transform.LookAt(p);Physics.SyncTransforms();
                    var hitTarget=player.FindTarget(); Physics.Raycast(player.view.transform.position,player.view.transform.forward,out var firstHit,player.reach,player.layers,QueryTriggerInteraction.Ignore);
                    Require(mirror.available && hitTarget==mirror,"Mirror ray/condition blocked: available="+mirror.available+"; first="+(firstHit.collider!=null?PathOf(firstHit.transform):"NONE"));
                    Require(planar.viewer==player.view && planar.ReflectionTexture!=null,"Reflection not ready.");
                    step=4;return;
                }
                if(step==4)
                {
                    Capture(player.view,"MirrorInNewHouse");
                    Require(mirror.TryInteract(false,out _),"Mirror use failed.");Require(!mirror.TryInteract(false,out _),"Mirror triggered twice.");step=3;return;
                }
            }
            catch(Exception e){File.WriteAllText(Output+"/GameplayPlay.txt","FAIL step="+step+": "+e);Debug.LogException(e);EditorApplication.ExitPlaymode();}
        }
        static string PathOf(Transform t) => t.parent==null ? t.name : PathOf(t.parent)+"/"+t.name;
        static void Audit()
        {
            if(EditorApplication.isCompiling || EditorApplication.isUpdating){EditorApplication.delayCall+=Audit;return;}
            if(EditorApplication.isPlayingOrWillChangePlaymode)return;
            File.Delete("Temp/HouseGameplayAudit.request");
            var all=SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Transform>(true)).ToArray();var b=new StringBuilder();
            foreach(var t in all.Where(t=>t.GetComponent<InteractionTarget>()!=null || t.GetComponent<PlanarMirror>()!=null || t.name.Contains("Dressed_Door") || t.name.Contains("Mirror") || t.name.Contains("Fixture") || t.name=="DoorLeaf" || t.name.Contains("Route") || t.name=="JewelryLocation"))
            {
                b.AppendLine(PathOf(t)+" pos="+t.position+" rot="+t.eulerAngles+" scale="+t.lossyScale);
                foreach(var c in t.GetComponents<Component>().Where(c=>c!=null && !(c is Transform))) b.AppendLine(c.GetType()+": "+EditorJsonUtility.ToJson(c));
                foreach(var r in t.GetComponentsInChildren<Renderer>(true)) b.AppendLine(" R "+PathOf(r.transform)+" active="+r.gameObject.activeInHierarchy+" enabled="+r.enabled+" bounds="+r.bounds);
            }
            File.WriteAllText(Output+"/GameplayAudit.txt",b.ToString());
        }
    }
}

