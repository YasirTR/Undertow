using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Undertow.Interaction;

namespace Undertow.EditorTools
{
    [InitializeOnLoad]
    public static class InteractionChecks
    {
        private static int frames;
        static InteractionChecks() { EditorApplication.update += PlayTick; }
        private static InteractionTarget Find(string id) => UnityEngine.Object.FindObjectsByType<InteractionTarget>(FindObjectsSortMode.None).Single(t=>t.stableId==id);
        private static void Require(bool condition, string message) { if (!condition) throw new Exception(message); }
        public static void Run()
        {
            EditorSceneManager.OpenScene(BuildInteractionBlockout.ScenePath);
            RunChecks();
            EditorSceneManager.OpenScene(BuildInteractionBlockout.ScenePath);
            Require(!Find("home.jewelry").Collected && !Find("home.bedroom.door").locked, "Scene reset failed");
            Debug.Log("INTERACTION_EDIT_CHECKS_PASS: fresh scene reset plus interaction/occlusion checks.");
        }
        public static void StartPlay()
        {
            EditorSceneManager.OpenScene(BuildInteractionBlockout.ScenePath);
            SessionState.SetBool("UndertowInteractionPlay",true);
            EditorApplication.EnterPlaymode();
        }
        private static void PlayTick()
        {
            if (!SessionState.GetBool("UndertowInteractionPlay",false) || !EditorApplication.isPlaying || ++frames < 30) return;
            SessionState.SetBool("UndertowInteractionPlay",false);
            try { RunChecks(); Debug.Log("INTERACTION_PLAY_CHECKS_PASS"); EditorApplication.Exit(0); }
            catch (Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
        }
        private static void RunChecks()
        {
            BuildInteractionBlockout.Validate();
            var interactor = UnityEngine.Object.FindFirstObjectByType<PlayerInteractor>();
            var controller = interactor.GetComponent<CharacterController>();
            controller.enabled = false;
            interactor.transform.position = new Vector3(0,20,0);
            controller.enabled = true;
            var door = Find("home.bedroom.door");
            int lockEvents=0, openEvents=0;
            door.completed.AddListener((id,action)=> { if(action=="Locked") lockEvents++; if(action=="Opened") openEvents++; });
            Require(door.TryInteract(true,out _) && door.locked, "Lock failed");
            Require(!door.TryInteract(false,out _) && !door.IsMoving, "Locked door opened");
            Require(lockEvents==1, "Duplicate lock event");
            door.TryInteract(true,out _);
            Require(door.TryInteract(false,out _) && door.IsMoving, "Open failed");
            Require(!door.TryInteract(false,out _), "Animation spam accepted");
            door.Tick(1);
            Require(door.IsOpen && openEvents==1, "Open completion event failed");
            door.Tick(1);
            Require(openEvents==1, "Duplicate completion event");
            Require(!door.TryInteract(true,out _), "Open door locked");
            door.TryInteract(false,out _); door.Tick(1);
            Require(!door.IsOpen && !door.IsMoving, "Close failed");

            var drawer=Find("home.drawer.0");
            var photo=Find("home.search.0");
            Require(!photo.TryInteract(false,out _), "Read inside closed drawer");
            drawer.TryInteract(false,out _); drawer.Tick(1);
            Require(photo.TryInteract(false,out var text) && !string.IsNullOrWhiteSpace(text), "Photo unavailable after opening");
            drawer.TryInteract(false,out _); drawer.Tick(1);
            Require(!photo.TryInteract(false,out _), "Read inside reclosed drawer");
            var jewel=Find("home.jewelry");
            int collected=0;
            jewel.completed.AddListener((id, action)=> { if(action=="Collected") collected++; });
            jewel.SetAvailable(false);
            Require(!jewel.TryInteract(false,out _), "Story gate ignored");
            jewel.SetAvailable(true);

            for(int i=0;i<3;i++)
            {
                var container=Find("home.drawer."+i);
                var content=Find("home.search."+i);
                container.TryInteract(false,out _); container.Tick(1);
                interactor.view.transform.position=new Vector3(-19.5f,1.65f,-9.75f);
                interactor.view.transform.LookAt(content.GetComponent<Collider>().bounds.center);
                Physics.SyncTransforms();
                Require(interactor.FindTarget()==content,"Drawer content not reachable from standing eye height: "+i);
                container.TryInteract(false,out _); container.Tick(1);
            }
            for(int i=0;i<2;i++)
            {
                var container=Find("home.wardrobe."+i);
                var content=Find("home.wardrobe.search."+i);
                container.TryInteract(false,out _); container.Tick(1);
                interactor.view.transform.position=new Vector3(-20.35f,1.65f,-10.9f);
                interactor.view.transform.LookAt(content.GetComponent<Collider>().bounds.center);
                Physics.SyncTransforms();
                Require(interactor.FindTarget()==content,"Wardrobe content not reachable from standing eye height: "+i);
                container.TryInteract(false,out _); container.Tick(1);
            }

            // Real scene raycasts: first solid collider occludes, range is enforced, triggers do not steal focus.
            var camera=interactor.view;
            Vector3 center=jewel.GetComponent<Collider>().bounds.center;
            camera.transform.position=center+Vector3.up*1.2f;
            camera.transform.LookAt(center);
            Physics.SyncTransforms();
            Require(interactor.FindTarget()==jewel,"Jewelry raycast failed");
            camera.transform.position=center+Vector3.up*1.2f+Vector3.right*.23f;
            Physics.SyncTransforms();
            Require(interactor.FindTarget()==jewel,"Small item aim assistance failed");
            var wall=GameObject.CreatePrimitive(PrimitiveType.Cube);
            wall.transform.position=center+Vector3.up*.6f;
            wall.transform.localScale=new Vector3(.8f,.05f,.8f);
            Physics.SyncTransforms();
            Require(interactor.FindTarget()==null,"Interaction through wall");
            wall.GetComponent<Collider>().enabled=false;
            camera.transform.position=center+Vector3.up*3f;
            Physics.SyncTransforms();
            Require(interactor.FindTarget()==null,"Interaction out of reach");
            camera.transform.position=center+Vector3.up*1.2f;
            Require(jewel.TryInteract(false,out _),"Collect failed");
            Require(!jewel.TryInteract(false,out _) && collected==1,"Duplicate collection");
            Physics.SyncTransforms();
            Require(interactor.FindTarget()!=jewel && !jewel.visual.activeSelf,"Collected item still selectable/visible");
            jewel.RestoreCollected(false);
            Require(jewel.visual.activeSelf && !jewel.Collected,"Restore failed");
            Require(!Find("home.mirror").TryInteract(false,out _),"Mirror advances without story gate");

            // Closing/opening must not move through the player's capsule.
            controller.enabled=false;
            interactor.transform.position=new Vector3(-20.9f,0,-10.5f);
            controller.enabled=true;
            Physics.SyncTransforms();
            door.TryInteract(false,out _); door.Tick(.02f);
            Require(!door.IsMoving && !door.IsOpen,"Door did not stop on player");
            Debug.Log("INTERACTION_BEHAVIOR_PASS: lock/open/close, spam, one-shot events, container gate, story gate, ray occlusion/range, collect/restore, player obstruction.");
        }
    }
}
