using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Undertow.Progression;
using Undertow.Player;

namespace Undertow.EditorTools
{
    [InitializeOnLoad] public static class SeatBedLive
    {
        const string Out = "Artifacts/SeatBedLive";
        const string Scenes = "Assets/_Undertow/Scenes/Sandbox/Yasir/";
        static SeatBedLive() { EditorApplication.update += Poll; EditorApplication.update += PreviewTick; }
        static void Poll()
        {
            if (EditorApplication.isCompiling || EditorApplication.isUpdating || EditorApplication.isPlayingOrWillChangePlaymode) return;
            string[] actions = { "audit", "apply", "preview", "clearance" };
            foreach (string action in actions)
            {
                if (!File.Exists("Temp/SeatBedLive." + action)) continue;
                File.Delete("Temp/SeatBedLive." + action);
                try { if (action == "audit") Audit(); else if (action == "apply") Apply(); else if(action=="clearance") AddClearance(); else Preview(); }
                catch (Exception e) { Directory.CreateDirectory(Out); File.WriteAllText(Out + "/Error.txt", e.ToString()); Debug.LogException(e); }
                break;
            }
        }
        static Transform[] All(Scene s) => s.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<Transform>(true)).ToArray();
        static string PathOf(Transform t) => t.parent == null ? t.name : PathOf(t.parent) + "/" + t.name;
        static Transform Mother(Transform[] all) => all.Where(t => t.name == "Mother_Seated_Blockout").OrderByDescending(t => t.gameObject.activeInHierarchy).First();
        static Bounds BoundsOf(Transform t)
        {
            var rs = t.GetComponentsInChildren<Renderer>(true).Where(r => r.enabled).ToArray();
            var b = rs[0].bounds; foreach (var r in rs.Skip(1)) b.Encapsulate(r.bounds); return b;
        }
        class Pose { public Vector3 p, s; public Quaternion r; public Pose(Transform t) {p=t.localPosition;s=t.localScale;r=t.localRotation;} public void Set(Transform t) {t.localPosition=p;t.localRotation=r;t.localScale=s;} }
        static void AddClearance()
        {
            var initial=SceneManager.GetActiveScene();
            for(int day=2;day<=3;day++)
            {
                string path=Scenes+"day "+day+".unity";var scene=SceneManager.GetSceneByPath(path);bool opened=!scene.isLoaded;
                if(opened)scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Additive);
                var all=All(scene);var player=all.Select(t=>t.GetComponent<BlockoutFirstPerson>()).Single(t=>t!=null);
                var clearance=player.GetComponent<BedStartClearance>();if(clearance==null)clearance=Undo.AddComponent<BedStartClearance>(player.gameObject);
                clearance.controller=player.GetComponent<CharacterController>();
                clearance.bedColliders=LiveHouse(all).Find("Interior/Bedroom_Bed").GetComponentsInChildren<Collider>(true).Where(c=>c.enabled).ToArray();
                EditorUtility.SetDirty(clearance);EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
                if(opened)EditorSceneManager.CloseScene(scene,true);
            }
            SceneManager.SetActiveScene(initial);File.WriteAllText(Out+"/Clearance.txt","PASS: scene-local player/bed pairs only; no project physics/layer changes.");
        }
        static Transform LiveHouse(Transform[] all) => all.Single(t => t.name == "DayOne_EV_HouseTrial" && t.gameObject.activeInHierarchy);
        static void Apply()
        {
            Directory.CreateDirectory(Out); var initial = SceneManager.GetActiveScene(); var report = new StringBuilder();
            var templateScene = SceneManager.GetSceneByPath(Scenes + "day 4.unity"); bool openedTemplate = !templateScene.isLoaded;
            if (openedTemplate) templateScene = EditorSceneManager.OpenScene(Scenes + "day 4.unity", OpenSceneMode.Additive);
            var templateAll = All(templateScene); var templateMother = Mother(templateAll);
            var templateModel = templateMother.GetComponentsInChildren<Transform>(true).Single(t => t.name == "anne");
            var poses = templateModel.GetComponentsInChildren<Transform>(true).ToDictionary(t => AnimationUtility.CalculateTransformPath(t, templateModel), t => new Pose(t));
            var templateHip = templateModel.GetComponentsInChildren<Transform>(true).Single(t => t.name == "mixamorig:Hips");
            Vector3 hipLocal = templateMother.InverseTransformPoint(templateHip.position);
            var sofaBounds = BoundsOf(LiveHouse(templateAll).Find("Interior/Living_Sofa"));
            float hipSeatOffset = templateHip.position.y - sofaBounds.min.y;
            if (openedTemplate) EditorSceneManager.CloseScene(templateScene, true);
            for (int day=1; day<=4; day++)
            {
                string path = Scenes + "day " + day + ".unity";
                var scene = SceneManager.GetSceneByPath(path); bool opened = !scene.isLoaded;
                if (opened) scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Additive);
                SceneManager.SetActiveScene(scene);
                if (!EditorSceneManager.SaveScene(scene, Out + "/BeforeDay" + day + ".unity", true)) throw new Exception("Backup failed");
                var all = All(scene); var mother = Mother(all); var house = LiveHouse(all);
                var model = mother.GetComponentsInChildren<Transform>(true).Single(t => t.name == "anne");
                var player = all.Select(t => t.GetComponent<BlockoutFirstPerson>()).Single(t => t != null);
                var oldSpawn = player.transform.position;
                Undo.RegisterFullObjectHierarchyUndo(mother.gameObject, "Seat mother on sofa");
                mother.SetParent(house, true); mother.gameObject.SetActive(true); mother.localScale=Vector3.one;
                foreach (var t in model.GetComponentsInChildren<Transform>(true)) if (poses.TryGetValue(AnimationUtility.CalculateTransformPath(t,model), out var pose)) pose.Set(t);
                var sofa = house.Find("Interior/Living_Sofa"); var b = BoundsOf(sofa);
                mother.rotation = Quaternion.LookRotation(sofa.right, Vector3.up);
                Vector3 hipGoal = new Vector3(b.center.x-.12f,b.min.y+hipSeatOffset,b.center.z);
                mother.position = hipGoal - mother.rotation * hipLocal;
                foreach (var r in mother.GetComponentsInChildren<Renderer>(true)) if (!r.transform.IsChildOf(model)) r.enabled=false;
                foreach (var skin in model.GetComponentsInChildren<SkinnedMeshRenderer>(true)) skin.updateWhenOffscreen=true;
                if (day!=1)
                {
                    Undo.RecordObject(player.transform,"Start in bed centre");
                    var bed = BoundsOf(house.Find("Interior/Bedroom_Bed"));
                    player.transform.position = new Vector3(bed.center.x,oldSpawn.y,bed.center.z);
                    player.transform.rotation = Quaternion.identity;
                    var four = all.Select(t=>t.GetComponent<DayFourCrawlQte>()).FirstOrDefault(t=>t!=null);
                    if (four!=null)
                    {
                        var blanket = house.Find("Interior/Bedroom_Bed/Decor_Bed_Blanket"); float top = BoundsOf(blanket).max.y;
                        Undo.RecordObjects(new UnityEngine.Object[]{four.startPoint,four.view.transform},"Start day four in bed centre");
                        four.startPoint.position = new Vector3(bed.center.x,top+.35f,bed.center.z);
                        four.view.transform.position = four.startPoint.position; four.view.transform.LookAt(four.doorPoint.position+Vector3.up*.22f);
                    }
                }
                if (day==1 && player.transform.position!=oldSpawn) throw new Exception("Day one spawn changed");
                if (all.Sum(t=>GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject))!=0) throw new Exception("Missing script");
                EditorSceneManager.MarkSceneDirty(scene); if(!EditorSceneManager.SaveScene(scene)) throw new Exception("Save failed");
                report.AppendLine("PASS day="+day+" hip="+hipGoal+" spawn="+player.transform.position+" preservedDayOne="+(day!=1 || player.transform.position==oldSpawn));
                if(opened) EditorSceneManager.CloseScene(scene,true);
            }
            SceneManager.SetActiveScene(initial); File.WriteAllText(Out+"/Apply.txt",report.ToString());
            Selection.activeGameObject=Mother(All(initial)).gameObject;
            if(SceneView.lastActiveSceneView!=null) SceneView.lastActiveSceneView.FrameSelected();
        }
        static int previewFrame; static double previewTime;
        static void Preview()
        {
            SessionState.SetBool("SeatBed.Preview.Background",Application.runInBackground);
            SessionState.SetBool("SeatBed.Preview",true); SessionState.SetBool("SeatBed.Preview.Started",false);
            Application.runInBackground=true; EditorApplication.EnterPlaymode();
        }
        static void PreviewTick()
        {
            if(!SessionState.GetBool("SeatBed.Preview",false)) return;
            if(!EditorApplication.isPlaying) return;
            if(!SessionState.GetBool("SeatBed.Preview.Started",false)) {previewFrame=Time.frameCount;previewTime=EditorApplication.timeSinceStartup;SessionState.SetBool("SeatBed.Preview.Started",true);return;}
            if(Time.frameCount-previewFrame<100 || EditorApplication.timeSinceStartup-previewTime<3) return;
            var player=UnityEngine.Object.FindFirstObjectByType<BlockoutFirstPerson>();
            var camera=player.GetComponent<Undertow.Interaction.PlayerInteractor>().view;
            var text=new StringBuilder();text.AppendLine("frames="+Time.frameCount+" player="+player.transform.position+" camera="+camera.transform.position+" layer="+player.gameObject.layer);
            var bed=LiveHouse(All(SceneManager.GetActiveScene())) .Find("Interior/Bedroom_Bed");
            foreach(var c in bed.GetComponentsInChildren<Collider>(true))text.AppendLine("BED COLLIDER "+c.name+" "+c.bounds+" enabled="+c.enabled);
            player.GetComponent<CharacterController>().Move(Vector3.down*.02f);text.AppendLine("afterMove="+player.transform.position);
            Render(camera,Out+"/SpawnPreview.png");
            player.enabled=false; var goal=new Vector3(-19.75f,.83f,-11.85f); var controller=player.GetComponent<CharacterController>();
            for(int i=0;i<350;i++){var delta=goal-player.transform.position;delta.y=0;if(delta.magnitude<.13f)break;controller.Move(Vector3.ClampMagnitude(delta,.05f)+Vector3.down*.05f);Physics.SyncTransforms();}
            var remaining=goal-player.transform.position;remaining.y=0;text.AppendLine("bedExit="+player.transform.position+" remaining="+remaining.magnitude+" reached="+(remaining.magnitude<.15f));
            File.WriteAllText(Out+"/Preview.txt",text.ToString());
            SessionState.SetBool("SeatBed.Preview",false); Application.runInBackground=SessionState.GetBool("SeatBed.Preview.Background",false);EditorApplication.ExitPlaymode();
        }
        static void Render(Camera camera,string path)
        {
            var rt=new RenderTexture(960,720,24);var texture=new Texture2D(960,720,TextureFormat.RGB24,false);var old=RenderTexture.active;var target=camera.targetTexture;
            try {camera.targetTexture=rt;camera.Render();RenderTexture.active=rt;texture.ReadPixels(new Rect(0,0,960,720),0,0);texture.Apply();File.WriteAllBytes(path,texture.EncodeToPNG());}
            finally{camera.targetTexture=target;RenderTexture.active=old;rt.Release();UnityEngine.Object.DestroyImmediate(rt);UnityEngine.Object.DestroyImmediate(texture);}
        }
        static void Audit()
        {
            Directory.CreateDirectory(Out); var report = new StringBuilder();
            var initial = SceneManager.GetActiveScene(); report.AppendLine("INITIAL scene=" + initial.path + " dirty=" + initial.isDirty);
            for (int day = 1; day <= 4; day++)
            {
                string path = Scenes + "day " + day + ".unity";
                var scene = SceneManager.GetSceneByPath(path); bool opened = !scene.isLoaded;
                if (opened) scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Additive);
                var all = All(scene); var mother = Mother(all);
                var model = mother.GetComponentsInChildren<Transform>(true).Single(t => t.name == "anne");
                report.AppendLine("DAY " + day + " dirty=" + scene.isDirty + " mother=" + PathOf(mother) + " active=" + mother.gameObject.activeInHierarchy + " pos=" + mother.position + " rot=" + mother.eulerAngles + " model=" + EditorJsonUtility.ToJson(model));
                foreach (var t in model.GetComponentsInChildren<Transform>(true).Where(t => t.name.StartsWith("mixamorig:"))) report.AppendLine(t.name + " pos=" + t.position.ToString("F3") + " localRot=" + t.localEulerAngles.ToString("F3"));
                foreach (var name in new[] { "Living_Sofa", "Bedroom_Bed" })
                {
                    var t = all.Where(t => t.name == name).OrderByDescending(t => t.gameObject.activeInHierarchy).First();
                    report.AppendLine(name + " " + PathOf(t) + " pos=" + t.position + " rot=" + t.eulerAngles + " bounds=" + BoundsOf(t));
                    foreach (var r in t.GetComponentsInChildren<Renderer>(true)) report.AppendLine("RENDER " + PathOf(r.transform) + " " + r.bounds);
                }
                var player = all.Select(t => t.GetComponent<BlockoutFirstPerson>()).Single(t => t != null);
                report.AppendLine("PLAYER " + player.transform.position + " cc=" + EditorJsonUtility.ToJson(player.GetComponent<CharacterController>()));
                foreach (var a in model.GetComponentsInChildren<Animator>(true)) report.AppendLine("ANIMATOR " + EditorJsonUtility.ToJson(a));
                if (opened) EditorSceneManager.CloseScene(scene, true);
            }
            SceneManager.SetActiveScene(initial); File.WriteAllText(Out + "/Audit.txt", report.ToString());
        }
    }
}
