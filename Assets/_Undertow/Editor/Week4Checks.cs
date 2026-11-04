using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using Undertow.Interaction;
using Undertow.Presentation;
using Undertow.UI;
namespace Undertow.EditorTools
{
    [InitializeOnLoad]
    public static class Week4Checks
    {
        static int step,frames;static double deadline;static float frozenTime,baseFov;static Vector3 frozenPosition;
        static Week4Checks(){EditorApplication.update+=Tick;}
        public static void Start()
        {
            EditorSceneManager.OpenScene(BuildWeek4Effects.ScenePath);
            SessionState.SetBool("Week4SavedPrefExists",PlayerPrefs.HasKey(MenuSettings.Prefix+"VisualEffects"));
            SessionState.SetFloat("Week4SavedPref",MenuSettings.VisualEffects);
            SessionState.SetBool("Week4Checks",true);EditorApplication.EnterPlaymode();
        }
        static void Check(bool value,string message){if(!value)throw new Exception(message);}
        static void Tick()
        {
            if(!SessionState.GetBool("Week4Checks",false))return;
            Application.runInBackground=true;if(EditorApplication.isPaused)EditorApplication.isPaused=false;EditorApplication.QueuePlayerLoopUpdate();
            if(deadline==0)deadline=EditorApplication.timeSinceStartup+180;
            if(EditorApplication.timeSinceStartup>deadline){Finish(new Exception("Week4 timeout step "+step));return;}
            if(!EditorApplication.isPlaying || ++frames<25)return;
            try
            {
                var p=UnityEngine.Object.FindFirstObjectByType<PhasePresentation>();
                var menu=MenuController.Instance;var sandbox=UnityEngine.Object.FindFirstObjectByType<Week4Sandbox>();
                var mirror=UnityEngine.Object.FindFirstObjectByType<PlanarMirror>();
                var spills=UnityEngine.Object.FindObjectsByType<SearchPhysicsSpill>(UnityEngine.FindObjectsInactive.Include,UnityEngine.FindObjectsSortMode.None);
                if(p==null || menu==null)return;
                if(step==0)
                {
                    menu.Resume();MenuSettings.Set("VisualEffects",1);
                    baseFov=Camera.main.fieldOfView;
                    Check(p.profiles.Length==6 && spills.Length==3,"Missing profiles or drawers");
                    Check(mirror.ReflectionTexture!=null && mirror.ReflectionTexture.IsCreated(),"Reflection render texture missing");
                    Check(!ShaderUtil.ShaderHasError(mirror.surface.sharedMaterial.shader),"Mirror shader failed");
                    Check(!ShaderUtil.ShaderHasError(Shader.Find("Undertow/Week4/DustFootprint")),"Dust shader failed");
                    p.SetStage(VisualStage.Normal);Next();return;
                }
                if(step>=1 && step<=6)
                {
                    p.Evaluate(100);Capture(p.Stage.ToString());
                    if(p.Stage==VisualStage.Search){p.RuntimeProfile.TryGet<ChromaticAberration>(out var intensified);Check(intensified.intensity.value>.14f,"Enhanced glitch did not apply");}
                    Check(p.RuntimeProfile!=p.profiles[(int)p.Stage],"Shared profile was reused");
                    if(step<6)p.SetStage((VisualStage)step);Next();return;
                }
                if(step==7)
                {
                    p.SetStage(VisualStage.Search);p.Evaluate(100);
                    var dust=UnityEngine.Object.FindFirstObjectByType<PickupDustTrace>();
                    dust.item.RestoreCollected(false);dust.Refresh();Check(!dust.trace.activeSelf,"Dust visible before pickup");
                    Check(dust.item.TryInteract(false,out _),"Pickup failed");dust.Refresh();Check(dust.trace.activeSelf,"Pickup did not reveal dust");
                    CaptureAt("DustTrace",dust.trace.transform.position+new Vector3(0,.65f,-.75f),dust.trace.transform.position);
                    dust.item.RestoreCollected(false);dust.Refresh();Check(!dust.trace.activeSelf,"Dust reset failed");
                    var player=UnityEngine.Object.FindFirstObjectByType<Undertow.Player.BlockoutFirstPerson>();
                    var cc=player.GetComponent<CharacterController>();cc.enabled=false;player.transform.position+=Vector3.left*3;cc.enabled=true;
                    foreach(var spill in spills)
                    {
                        spill.drawer.available=true;Check(spill.drawer.TryInteract(false,out _),"Drawer rejected open");spill.drawer.Tick(2);
                        Check(spill.HasSpilled,"Drawer did not spill during Search");
                        int count=spill.props.Length;spill.Spill();Check(spill.props.Length==count && count==3,"Spill duplicated props");
                        Check(spill.props.All(b=>b.gameObject.activeSelf && !b.isKinematic),"Spill not physical");
                    }
                    Next();return;
                }
                if(step==8)
                {
                    var body=spills[0].props[0];Check(body.position.y<spills[0].drawer.transform.position.y+.1f,"Gravity not applied");
                    Check(body.GetComponent<InteractionTarget>().TryInteract(false,out _),"Physics prop cannot be pushed");
                    Check(!body.isKinematic,"Pushed prop is still kinematic");
                    CaptureAt("SearchProps",spills[0].drawer.transform.position+new Vector3(0,.8f,-1.6f),spills[0].drawer.transform.position+Vector3.down*.3f);
                    menu.Pause();frozenTime=Time.time;frozenPosition=body.position;Next();return;
                }
                if(step==9)
                {
                    Check(Mathf.Approximately(Time.time,frozenTime),"Time advanced during pause");
                    Check(Vector3.Distance(spills[0].props[0].position,frozenPosition)<.001f,"Physics moved during pause");
                    menu.Resume();foreach(var spill in spills){spill.ResetSpill();Check(!spill.HasSpilled && spill.props.All(b=>!b.gameObject.activeSelf && b.isKinematic),"Reset failed");}
                    MenuSettings.Set("VisualEffects",0);p.Evaluate(100);Next();return;
                }
                if(step==10)
                {
                    p.RuntimeProfile.TryGet<FilmGrain>(out var grain);p.RuntimeProfile.TryGet<ChromaticAberration>(out var ca);
                    Check(grain.intensity.value==0 && ca.intensity.value==0 && mirror.AppliedDistortion==0,"Zero comfort did not remove effects");
                    var noise=UnityEngine.Object.FindFirstObjectByType<CameraNoiseLayer>();Check(Quaternion.Angle(noise.transform.localRotation,Quaternion.identity)<.001f,"Shake still active at zero");
                    Check(Mathf.Abs(Camera.main.fieldOfView-baseFov)<.001f,"FOV breathing did not reset at zero");
                    Check(noise.transform.localPosition.sqrMagnitude<.000001f,"Glitch position did not reset at zero");
                    p.profiles[(int)VisualStage.Search].TryGet<FilmGrain>(out var authored);Check(Mathf.Abs(authored.intensity.value-.24f)<.001f,"Authored profile mutated");
                    Capture("ComfortZero");sandbox.PreviewBlackout();Next();return;
                }
                if(step==11)
                {
                    if(sandbox.BlackoutRunning)return;
                    Check(sandbox.fade.alpha==0,"Blackout did not finish");
                    Check(UnityEngine.Object.FindFirstObjectByType<Undertow.Player.BlockoutFirstPerson>().enabled,"Player did not resume after blackout");
                    Debug.Log("WEEK4_PLAY_PASS: six profiles, mirror shader/RT, comfort zero, dust pickup/reset, drawer physics/reset/pause, blackout recovery.");Finish(null);
                }
            }
            catch(Exception e){Finish(e);}
        }
        static void Next(){step++;frames=0;Debug.Log("WEEK4_STEP "+step);}
        static void Capture(string name)
        {
            if(SystemInfo.graphicsDeviceType==UnityEngine.Rendering.GraphicsDeviceType.Null)return;
            var camera=Camera.main;var rt=new RenderTexture(1280,720,24);var previous=camera.targetTexture;
            camera.targetTexture=rt;camera.Render();RenderTexture.active=rt;
            var image=new Texture2D(1280,720,TextureFormat.RGB24,false);image.ReadPixels(new Rect(0,0,1280,720),0,0);image.Apply();
            Directory.CreateDirectory("Artifacts/Week4Preview");File.WriteAllBytes("Artifacts/Week4Preview/"+name+".png",image.EncodeToPNG());
            RenderTexture.active=null;camera.targetTexture=previous;UnityEngine.Object.Destroy(image);UnityEngine.Object.Destroy(rt);
        }
        static void CaptureAt(string name,Vector3 position,Vector3 lookAt)
        {
            var camera=Camera.main;var oldPosition=camera.transform.position;var oldRotation=camera.transform.rotation;
            camera.transform.position=position;camera.transform.LookAt(lookAt);Capture(name);camera.transform.SetPositionAndRotation(oldPosition,oldRotation);
        }
        static void Finish(Exception e)
        {
            SessionState.SetBool("Week4Checks",false);
            if(SessionState.GetBool("Week4SavedPrefExists",false))PlayerPrefs.SetFloat(MenuSettings.Prefix+"VisualEffects",SessionState.GetFloat("Week4SavedPref",1));else PlayerPrefs.DeleteKey(MenuSettings.Prefix+"VisualEffects");
            PlayerPrefs.Save();if(e!=null)Debug.LogException(e);EditorApplication.Exit(e==null?0:1);
        }
    }
}
