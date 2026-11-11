using System;
using System.IO;
using System.Linq;
using System.Text;
using Undertow.Interaction;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

[InitializeOnLoad]
public static class BedroomDoorPlacement
{
    const string Output="Artifacts/BedroomDoorPlacement";
    static BedroomDoorPlacement(){EditorApplication.update+=Poll;}
    static T[] All<T>() where T:Component => SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<T>(true)).ToArray();
    static void Poll()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||EditorApplication.isUpdating)return;
        bool apply=File.Exists("Temp/BedroomDoorPlacement.apply");
        string trigger="Temp/BedroomDoorPlacement."+(apply?"apply":"audit");
        if(!File.Exists(trigger))return;
        File.Delete(trigger);Directory.CreateDirectory(Output);
        try
        {
            if(Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))throw new Exception("Unsaved scene preserved");
            string initial=SceneManager.GetActiveScene().path;var report=new StringBuilder();
            try{for(int day=1;day<=4;day++)
            {
                EditorSceneManager.OpenScene("Assets/_Undertow/Scenes/Sandbox/Yasir/day "+day+".unity",OpenSceneMode.Single);
                report.AppendLine("DAY "+day);
                foreach(var t in All<Transform>().Where(t=>t.gameObject.activeInHierarchy&&(t.name.Contains("bedroom.door")||t.name.Contains("kapısı")||t.name.Contains("kapisi")||t.name.Contains("DoorLeaf")||t.name.Contains("DrawerCabinet")||t.name.Contains("Wall")||t.GetComponent<DecalProjector>()!=null)))
                    report.AppendLine(Hierarchy(t)+" world="+t.position.ToString("F3")+" local="+t.localPosition.ToString("F3")+" rotation="+t.eulerAngles.ToString("F1")+" scale="+t.lossyScale.ToString("F3"));
                var door=All<InteractionTarget>().Single(t=>t.gameObject.activeInHierarchy&&t.stableId=="home.bedroom.door");
                Vector3 original=door.transform.position;
                if(apply)
                {
                    var scene=SceneManager.GetActiveScene();
                    foreach(var legend in All<Transform>().Where(t=>t.gameObject.activeInHierarchy&&t.name=="DECAL_Room_Legend"&&Mathf.Abs(t.position.z+12.55f)<.05f))
                    {var at=legend.position;at.z=-12.70f;legend.position=at;}
                    if(Mathf.Abs(original.z+12.203f)<.02f)
                    {EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);report.AppendLine("PASS day "+day+" already moved; Legend decal clearance adjusted");Capture(day,original+Vector3.forward*.95f,true);continue;}
                    File.Copy(scene.path,Output+"/Before_day"+day+".unity",true);
                    var frame=All<Transform>().Single(t=>t.gameObject.activeInHierarchy&&t.name=="home.bedroom.door_FixedFrame");
                    var posters=All<Transform>().Where(t=>t.gameObject.activeInHierarchy&&t.name=="DECAL_Room_Besiktas"&&Mathf.Abs(t.position.z+11.65f)<.1f).ToArray();
                    if(posters.Length==0)throw new Exception("Room poster missing");
                    var parts=All<Transform>().Where(t=>t.gameObject.activeInHierarchy&&t.name.StartsWith("Bedroom_Partition_")).ToArray();
                    if(Mathf.Abs(original.z+11.253f)>.02f)throw new Exception("Door already moved or unexpected placement; preserve current edits");
                    float shift=-.95f;
                    door.transform.position+=Vector3.forward*shift;frame.position+=Vector3.forward*shift;
                    foreach(var poster in posters){var p=poster.position;p.z=-10.65f;poster.position=p;}
                    foreach(var part in parts)
                    {
                        if(part.name=="Bedroom_Partition_1_1")part.position+=Vector3.forward*shift;
                        else if(part.name=="Bedroom_Partition_0_0"||part.name=="Bedroom_Partition_0_1"||part.name=="Bedroom_Partition_2_0"||part.name=="Bedroom_Partition_2_1")
                        {
                            bool back=part.name.Contains("_0_");var scale=part.localScale;
                            float length=part.GetComponent<Renderer>().bounds.size.z;
                            scale.z*= (length+(back?shift:-shift))/length;
                            part.localScale=scale;part.position+=Vector3.forward*(shift*.5f);
                        }
                    }
                    Physics.SyncTransforms();
                    var leaf=door.GetComponentsInChildren<Renderer>().First(r=>r.name=="Visual");
                    var center=leaf.bounds.center;
                    var capsuleBottom=new Vector3(center.x,1.15f,center.z);var capsuleTop=new Vector3(center.x,2.25f,center.z);
                    var blockers=Physics.OverlapCapsule(capsuleBottom,capsuleTop,.24f,~0,QueryTriggerInteraction.Ignore)
                        .Where(c=>c.gameObject.scene==scene&&!c.transform.IsChildOf(door.transform)&&!c.transform.IsChildOf(frame)&&c.GetComponentInParent<CharacterController>()==null).ToArray();
                    if(blockers.Length>0)throw new Exception("New opening blocked: "+string.Join(",",blockers.Select(c=>Hierarchy(c.transform))));
                    if(All<Transform>().Sum(t=>GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject))!=0)throw new Exception("Missing script");
                    EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))throw new Exception("Save failed");
                    report.AppendLine("PASS moved door+frame+opening -0.95 world Z; Besiktas poster at old opening; capsule clearance .48m x1.58m; references preserved");
                }
                report.AppendLine("DOOR "+Hierarchy(door.transform)+" part="+Hierarchy(door.movingPart)+" open="+door.openEuler);
                if(day==1)foreach(var r in All<Renderer>().Where(r=>r.gameObject.activeInHierarchy&&(r.gameObject.hideFlags&HideFlags.DontSave)==0&&Vector3.Distance(r.bounds.center,door.transform.position)<4))report.AppendLine("NEAR "+Hierarchy(r.transform)+" center="+r.bounds.center.ToString("F3")+" size="+r.bounds.size.ToString("F3"));
                Capture(day,original,apply);
            }}finally{if(!string.IsNullOrEmpty(initial))EditorSceneManager.OpenScene(initial,OpenSceneMode.Single);}
            File.WriteAllText(Output+(apply?"/Apply.txt":"/Audit.txt"),report.ToString());
        }catch(Exception e){File.WriteAllText(Output+"/Error.txt",e.ToString());Debug.LogException(e);}
    }
    static string Hierarchy(Transform t)=>t==null?"NULL":t.parent==null?t.name:Hierarchy(t.parent)+"/"+t.name;
    static void Capture(int day,Vector3 at,bool after)
    {
        var go=new GameObject("PlacementPreview");var camera=go.AddComponent<Camera>();
        camera.transform.position=at+new Vector3(2.6f,1.3f,-.3f);camera.transform.LookAt(at+new Vector3(0,1,.3f));camera.fieldOfView=75;
        var rt=new RenderTexture(1200,850,24);var texture=new Texture2D(1200,850,TextureFormat.RGB24,false);var previous=RenderTexture.active;
        try{camera.targetTexture=rt;camera.Render();RenderTexture.active=rt;texture.ReadPixels(new Rect(0,0,1200,850),0,0);texture.Apply();File.WriteAllBytes(Output+(after?"/After_day":"/Before_day")+day+".png",texture.EncodeToPNG());}
        finally{camera.targetTexture=null;RenderTexture.active=previous;UnityEngine.Object.DestroyImmediate(texture);UnityEngine.Object.DestroyImmediate(rt);UnityEngine.Object.DestroyImmediate(go);}
    }
}
