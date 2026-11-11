using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Undertow.Interaction;
using Undertow.Player;
using Undertow.Progression;

namespace Undertow.EditorTools
{
    [InitializeOnLoad] public static class DoorPassageLive
    {
        const string Folder="Assets/_Undertow/Scenes/Sandbox/Yasir/";
        const string Output="Artifacts/DoorPassageLive";
        const string Key="Undertow.DoorPassageLive";
        static DoorPassageLive(){EditorApplication.update+=Poll;EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=PlayState;}
        static Transform[] All(Scene scene)=>scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Transform>(true)).ToArray();
        static void Require(bool value,string message){if(!value)throw new Exception(message);}
        static void Poll()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||EditorApplication.isUpdating)return;
            foreach(string action in new[]{"baseline","apply","test","recoverApply"})
            {
                string request="Temp/DoorPassageLive."+action;if(!File.Exists(request))continue;File.Delete(request);Directory.CreateDirectory(Output);
                try{if(action=="recoverApply"){CloseAuditScene();Apply();}else if(action=="apply")Apply();else Start(action=="baseline");}catch(Exception e){File.WriteAllText(Output+"/Error.txt",e.ToString());Debug.LogException(e);}break;
            }
        }
        static void CloseAuditScene()
        {
            // The first request was received before the runtime compilation and left our clean additive Day1 audit open.
            var scene=SceneManager.GetSceneByPath(Folder+"day 1.unity");
            if(SceneManager.sceneCount==2&&SceneManager.GetActiveScene().path==Folder+"day 2.unity"&&scene.isLoaded)
            {Require(!scene.isDirty,"Day1 has pending edits; preserve it");EditorSceneManager.CloseScene(scene,true);}
        }
        static void Apply()
        {
            var initial=SceneManager.GetActiveScene();var report=new StringBuilder();
            for(int day=1;day<=4;day++)
            {
                string path=Folder+"day "+day+".unity";var scene=SceneManager.GetSceneByPath(path);bool opened=!scene.isLoaded;
                if(opened)scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Additive);
                if(!File.Exists(Output+"/BeforeDay"+day+".unity"))EditorSceneManager.SaveScene(scene,Output+"/BeforeDay"+day+".unity",true);
                var house=All(scene).Single(t=>t.name=="DayOne_EV_HouseTrial"&&t.gameObject.activeInHierarchy);
                foreach(string id in new[]{"home.entrance","home.bedroom.door","home.living.door"})
                {
                    var target=All(scene).Select(t=>t.GetComponent<InteractionTarget>()).Where(t=>t!=null&&t.stableId==id).OrderByDescending(t=>t.gameObject.activeInHierarchy).First();
                    var so=new SerializedObject(target);var setting=so.FindProperty("smoothPlayerPassage");Require(setting!=null,"Compile the door fix first");setting.boolValue=true;so.ApplyModifiedPropertiesWithoutUndo();
                    EditorUtility.SetDirty(target);report.AppendLine("day="+day+" safeSwing="+id+" angle="+target.openEuler);
                }
                EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);if(opened)EditorSceneManager.CloseScene(scene,true);
            }
            SceneManager.SetActiveScene(initial);File.WriteAllText(Output+"/Apply.txt",report.ToString());
        }
        static void Start(bool baseline)
        {
            Require(SceneManager.sceneCount==1,"Other scenes preserved; one open scene required");var scene=SceneManager.GetActiveScene();
            if(scene.isDirty){EditorSceneManager.SaveScene(scene,Output+"/BeforeOpen.unity",true);EditorSceneManager.SaveScene(scene);}
            SessionState.SetString(Key+"Original",scene.path);SessionState.SetBool(Key+"Background",Application.runInBackground);
            SessionState.SetBool(Key+"Baseline",baseline);SessionState.SetBool(Key,true);
            EditorSceneManager.OpenScene(Folder+"day 2.unity");Application.runInBackground=true;
            EditorApplication.EnterPlaymode();
        }
        static int frame,day,index;static double deadline;static StringBuilder results;
        static void PlayState(PlayModeStateChange state)
        {
            if(state==PlayModeStateChange.EnteredPlayMode&&SessionState.GetBool(Key,false)){frame=Time.frameCount;day=2;index=0;deadline=EditorApplication.timeSinceStartup+90;results=new StringBuilder();}
            if(state==PlayModeStateChange.ExitingPlayMode&&SessionState.GetBool(Key,false)){SessionState.SetBool(Key,false);Application.runInBackground=SessionState.GetBool(Key+"Background",false);SessionState.SetBool(Key+"Restore",true);}
            if(state==PlayModeStateChange.EnteredEditMode&&SessionState.GetBool(Key+"Restore",false)){SessionState.SetBool(Key+"Restore",false);EditorApplication.delayCall+=()=>EditorSceneManager.OpenScene(SessionState.GetString(Key+"Original",Folder+"day 2.unity"));}
        }
        static void Tick()
        {
            if(!SessionState.GetBool(Key,false)||!EditorApplication.isPlaying||Time.frameCount-frame<20)return;
            try
            {
                Require(EditorApplication.timeSinceStartup<deadline,"Door test timed out");
                var all=All(SceneManager.GetActiveScene());var player=all.Select(t=>t.GetComponent<BlockoutFirstPerson>()).Single(t=>t!=null);
                player.enabled=false;player.GetComponent<CharacterController>().enabled=false;
                foreach(var flow in all.SelectMany(t=>t.GetComponents<MonoBehaviour>()).Where(c=>c is DayTwoFlow||c is DayThreeFlow||c is GddInteractionConditionsPrototype))flow.enabled=false;
                string[] ids={"home.entrance","home.bedroom.door","home.living.door"};
                var door=all.Select(t=>t.GetComponent<InteractionTarget>()).Single(t=>t!=null&&t.stableId==(SessionState.GetBool(Key+"Baseline",false)?ids[0]:ids[index])&&t.gameObject.activeInHierarchy);
                if(!SessionState.GetBool(Key+"Baseline",false))
                {
                    TestDoor(door,player.GetComponent<CharacterController>());
                    results.AppendLine("PASS day="+day+" door="+door.stableId+"; full opening with body in swing; cross opening/open door both ways; occupied closing waits/resumes; closed/locked blocks; collider ray remains valid; events once.");
                    index++;frame=Time.frameCount;
                    if(index==ids.Length)
                    {
                        if(day==1){TestDefaultProtection();File.WriteAllText(Output+"/Test.txt",results+"PASS opt-in disabled preserves original blocking behavior.\n");EditorApplication.ExitPlaymode();return;}
                        day=day==2?3:1;index=0;SceneManager.LoadScene(Folder+"day "+day+".unity");
                    }
                    return;
                }
                var leaf=door.movingPart.GetComponentsInChildren<BoxCollider>().First(c=>c.enabled&&!c.isTrigger);
                var originalRotation=door.movingPart.localRotation;
                door.movingPart.localRotation=originalRotation*Quaternion.Euler(door.openEuler*.5f);Physics.SyncTransforms();var sweep=leaf.bounds.center;
                door.movingPart.localRotation=originalRotation;Physics.SyncTransforms();
                var actor=new GameObject("Temporary_DoorActor");actor.transform.position=new Vector3(sweep.x,door.transform.position.y+.04f,sweep.z);
                var cc=actor.AddComponent<CharacterController>();cc.height=1.8f;cc.radius=.3f;cc.center=Vector3.up*.9f;cc.skinWidth=.08f;cc.stepOffset=.25f;
                door.available=true;door.locked=false;int opened=0;door.completed.AddListener((id,action)=>{if(action=="Opened")opened++;});
                Require(door.TryInteract(false,out _),"Door did not start opening");door.Tick(2);
                if(SessionState.GetBool(Key+"Baseline",false))
                {
                    Require(!door.IsOpen&&!door.IsMoving&&opened==0,"Expected opening-stall reproduction not found");
                    results.AppendLine("REPRODUCED: player in swept area cancels opening at "+Quaternion.Angle(originalRotation,door.movingPart.localRotation)+" degrees; IsOpen="+door.IsOpen+" IsMoving="+door.IsMoving+" Opened events="+opened);
                    File.WriteAllText(Output+"/Before.txt",results.ToString());UnityEngine.Object.Destroy(actor);EditorApplication.ExitPlaymode();return;
                }
                UnityEngine.Object.Destroy(actor);
            }
            catch(Exception e){File.WriteAllText(Output+"/Test.txt",results+"\nFAIL "+e);Debug.LogException(e);EditorApplication.ExitPlaymode();}
        }
        static void Place(CharacterController actor,Vector3 position){actor.enabled=false;actor.transform.position=position;actor.enabled=true;Physics.SyncTransforms();}
        static void Walk(CharacterController actor,Vector3 goal,InteractionTarget door,bool tick)
        {
            for(int i=0;i<180;i++)
            {
                if(tick)door.Tick(1f/60);
                var delta=goal-actor.transform.position;delta.y=0;
                actor.Move(Vector3.ClampMagnitude(delta,.05f)+Vector3.down*.04f);Physics.SyncTransforms();
            }
        }
        static CharacterController Actor(Vector3 at,CharacterController original)
        {
            var go=new GameObject("Temporary_DoorPassageActor");go.transform.position=at;
            var cc=go.AddComponent<CharacterController>();cc.height=original.height;cc.radius=original.radius;cc.center=original.center;
            cc.stepOffset=original.stepOffset;cc.skinWidth=original.skinWidth;cc.slopeLimit=original.slopeLimit;return cc;
        }
        static void TestDoor(InteractionTarget door,CharacterController original)
        {
            var flag=new SerializedObject(door).FindProperty("smoothPlayerPassage");Require(flag!=null&&flag.boolValue,"House passage flag missing");
            door.available=true;door.locked=false;
            var leaf=door.movingPart.GetComponentsInChildren<BoxCollider>().First(c=>c.enabled&&!c.isTrigger);
            var closed=door.movingPart.localRotation;var center=leaf.bounds.center;center.y=door.transform.position.y+.04f;
            var normal=leaf.transform.forward;normal.y=0;normal.Normalize();
            var actor=Actor(center+normal*.9f,original);int opens=0,closes=0;
            UnityEngine.Events.UnityAction<string,string> listener=(id,action)=>{if(action=="Opened")opens++;if(action=="Closed")closes++;};door.completed.AddListener(listener);
            try
            {
                Walk(actor,center-normal*.9f,door,false);
                Require(Vector3.Dot(actor.transform.position-center,normal)>.15f,"Closed leaf did not block before interaction");
                door.movingPart.localRotation=closed*Quaternion.Euler(door.openEuler*.5f);Physics.SyncTransforms();var swept=leaf.bounds.center;
                door.movingPart.localRotation=closed;Physics.SyncTransforms();Place(actor,new Vector3(swept.x,center.y,swept.z));
                Require(door.TryInteract(false,out _),"Opening rejected");door.Tick(2);
                Require(door.IsOpen&&!door.IsMoving&&opens==1,"Opening still cancels against player");
                Require(Physics.GetIgnoreCollision(leaf,actor),"Opening/open leaf still collides with player");
                var rayCenter=leaf.transform.TransformPoint(leaf.center);Require(leaf.Raycast(new Ray(rayCenter+leaf.transform.forward*.5f,-leaf.transform.forward),out _,1),"Interaction collider was disabled");
                Place(actor,center+normal*2);door.Tick(0);
                Require(door.TryInteract(false,out _),"Free closing rejected");door.Tick(2);Require(!door.IsOpen&&!door.IsMoving&&closes==1,"Free closing did not finish");
                Require(!Physics.GetIgnoreCollision(leaf,actor),"Closed leaf did not restore collision");
                Place(actor,center+normal*.9f);Require(door.TryInteract(false,out _),"Second opening rejected");
                Walk(actor,center-normal*.9f,door,true);
                float crossed=Vector3.Dot(actor.transform.position-center,normal);
                Require(crossed<-.4f,"Doorway remains obstructed while opening; signed="+crossed+" at="+actor.transform.position);
                Require(door.IsOpen&&opens==2,"Opening event not exactly once");
                Walk(actor,center+normal*.9f,door,true);Require(Vector3.Dot(actor.transform.position-center,normal)>.4f,"Reverse passage is obstructed");
                Place(actor,center);door.Tick(0);Require(door.TryInteract(false,out _),"Occupied closing rejected");door.Tick(2);
                Require(door.IsMoving&&closes==1,"Occupied closing cancelled or falsely completed");
                Require(Physics.GetIgnoreCollision(leaf,actor),"Waiting door traps the player");
                Walk(actor,center+normal*1.5f,door,true);door.Tick(2);
                Require(!door.IsMoving&&!door.IsOpen&&closes==2,"Door did not finish closing after player cleared");
                Require(!Physics.GetIgnoreCollision(leaf,actor),"Closing failed to restore collision");door.Tick(2);Require(closes==2,"Duplicate Closed event");
                door.canLock=true;Require(door.TryInteract(true,out _)&&door.locked,"Closed door lock failed");Require(!door.TryInteract(false,out _),"Locked door opened");
                Place(actor,center+normal*.9f);Walk(actor,center-normal*.9f,door,false);Require(Vector3.Dot(actor.transform.position-center,normal)>.15f,"Player crossed locked leaf");
                Require(door.TryInteract(true,out _)&&!door.locked,"Unlock failed");
            }
            finally{door.completed.RemoveListener(listener);UnityEngine.Object.Destroy(actor.gameObject);}
        }
        static void TestDefaultProtection()
        {
            var root=new GameObject("Temporary_DefaultDoor");root.transform.position=new Vector3(1000,0,1000);
            var child=new GameObject("Leaf");child.transform.SetParent(root.transform,false);child.transform.localPosition=new Vector3(.5f,1,0);var box=child.AddComponent<BoxCollider>();box.size=new Vector3(1,2,.06f);
            var target=root.AddComponent<InteractionTarget>();target.openEuler=Vector3.up*90;
            var actorRoot=new GameObject("Temporary_DefaultActor");actorRoot.transform.position=root.transform.position+new Vector3(.35f,0,-.35f);var actor=actorRoot.AddComponent<CharacterController>();actor.height=1.8f;actor.center=Vector3.up*.9f;actor.radius=.3f;
            try{Require(target.TryInteract(false,out _),"Default door did not start");target.Tick(2);Require(!target.IsOpen&&!target.IsMoving,"Default old collision protection changed");}
            finally{UnityEngine.Object.Destroy(root);UnityEngine.Object.Destroy(actorRoot);}
        }
    }
}
