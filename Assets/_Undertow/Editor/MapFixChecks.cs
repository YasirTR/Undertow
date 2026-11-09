using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Undertow.Presentation;
using Undertow.Player;
using Undertow.UI;
namespace Undertow.EditorTools {
[InitializeOnLoad] public static class MapFixChecks {
 static int frames;static double deadline;
 static MapFixChecks(){EditorApplication.update+=Tick;}
 public static void Start(){EditorSceneManager.OpenScene(BuildMapFix.ScenePath);SessionState.SetBool("MapFixChecks",true);EditorApplication.EnterPlaymode();}
 static void Tick(){if(!SessionState.GetBool("MapFixChecks",false))return;Application.runInBackground=true;EditorApplication.isPaused=false;EditorApplication.QueuePlayerLoopUpdate();if(deadline==0)deadline=EditorApplication.timeSinceStartup+180;if(EditorApplication.timeSinceStartup>deadline){Finish(new Exception("Play timeout"));return;}if(!EditorApplication.isPlaying||++frames<70)return;
 try{
 var sandbox=UnityEngine.Object.FindFirstObjectByType<Week4Sandbox>();if(sandbox.enabled||sandbox.showHelp)throw new Exception("Test HUD enabled in Fix");
 var menu=MenuController.Instance;menu.Resume();BuildMapFix.ValidateRoutes();
 var player=UnityEngine.Object.FindFirstObjectByType<BlockoutFirstPerson>();var cc=player.GetComponent<CharacterController>();
 // Exercise actual controller support and clearance on the central street and both side connections.
 var origin=player.transform.position;player.enabled=false;
 foreach(var segment in new[]{new[]{new Vector3(-25,.15f,1.2f),new Vector3(25,.15f,1.2f)},new[]{new Vector3(8,.15f,2),new Vector3(8,.15f,-18)},new[]{new Vector3(-23,.15f,1),new Vector3(-23,.15f,-7)}}){
 cc.enabled=false;player.transform.position=segment[0];cc.enabled=true;var delta=segment[1]-segment[0];int steps=Mathf.CeilToInt(delta.magnitude/.1f);for(int i=0;i<steps;i++)cc.Move(delta/steps+Vector3.down*.02f);if(Vector2.Distance(new Vector2(player.transform.position.x,player.transform.position.z),new Vector2(segment[1].x,segment[1].z))>.4f)throw new Exception("Route obstructed at "+player.transform.position+" target="+segment[1]);if(player.transform.position.y<-.3f)throw new Exception("Fell through road");}
 cc.enabled=false;player.transform.position=origin;cc.enabled=true;player.enabled=true;
 var presentation=UnityEngine.Object.FindFirstObjectByType<PhasePresentation>();presentation.SetStage(VisualStage.Withdrawal);presentation.Evaluate(100);if(presentation.RuntimeProfile==null)throw new Exception("Presentation missing");presentation.SetStage(VisualStage.Normal);presentation.Evaluate(100);
 menu.OpenDisplay();if(!MenuController.BlocksGameplay)throw new Exception("Settings did not pause");menu.Resume();BuildMapFix.Capture();Debug.Log("MAP_FIX_PLAY_PASS: HUD disabled, controller routes, floor, effects and settings");Finish(null);
 }catch(Exception e){Finish(e);}}
 static void Finish(Exception e){SessionState.SetBool("MapFixChecks",false);if(e!=null)Debug.LogException(e);EditorApplication.Exit(e==null?0:1);}
}}
