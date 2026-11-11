using UnityEngine;
using UnityEngine.UI;
using Undertow.UI;
using Undertow.Player;
namespace Undertow.Presentation {
[RequireComponent(typeof(Camera))]
public sealed class RetroCameraLook : MonoBehaviour {
 public Shader shader;
 [Range(240,1080)] public int pixelHeight=480;
 [Range(0,1)] public float pixelStrength=.65f;
 public Vector2 burstInterval=new Vector2(18,35);
 [Range(.05f,.5f)] public float burstDuration=.22f;
 [SerializeField, Range(0f,.35f)] private float walkingInterference;
 [SerializeField, Range(0f,.12f)] private float shadowLift;
 private BlockoutFirstPerson movement;
 private CharacterController controller;
 [SerializeField, Range(0f,.035f)] private float screenGrain;
 private float walkingTime, walkingBlend;
 private float eyeContactTime, forcedInterferenceStrength;
 private const float EyeContactDuration = .24f;

 public void TriggerEyeContactInterference() => TriggerInterference(.43f);

 public void TriggerInterference(float strength)
 {
     if (!isActiveAndEnabled || !view || !view.enabled) return;
     eyeContactTime = EyeContactDuration;
     forcedInterferenceStrength = Mathf.Clamp01(strength);
 }
 Camera view;RenderTexture frame,previous;Material material;GameObject output;float clock,nextBurst,remaining;
 public bool BurstActive=>remaining>0;
 void OnEnable(){view=GetComponent<Camera>();if(!shader||!shader.isSupported){enabled=false;return;}
 if (walkingInterference > 0)
 {
     movement = GetComponentInParent<BlockoutFirstPerson>();
     if (movement) controller = movement.GetComponent<CharacterController>();
 }
 previous=view.targetTexture;material=new Material(shader);output=new GameObject("Retro world image",typeof(Canvas));var canvas=output.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.sortingOrder=-32000;
 var imageObject=new GameObject("World only",typeof(RectTransform),typeof(RawImage));imageObject.transform.SetParent(output.transform,false);var image=imageObject.GetComponent<RawImage>();image.raycastTarget=false;image.material=material;var rect=image.rectTransform;rect.anchorMin=Vector2.zero;rect.anchorMax=Vector2.one;rect.offsetMin=rect.offsetMax=Vector2.zero;
 // Keep a real display camera while the world camera renders to the effect texture.
 var displayObject=new GameObject("Retro display camera",typeof(Camera));displayObject.transform.SetParent(output.transform,false);var display=displayObject.GetComponent<Camera>();display.cullingMask=0;display.clearFlags=CameraClearFlags.SolidColor;display.backgroundColor=Color.black;display.depth=view.depth-1;display.targetDisplay=view.targetDisplay;display.allowHDR=false;display.allowMSAA=false;
 Resize();output.SetActive(view.enabled);nextBurst=Random.Range(burstInterval.x,burstInterval.y);
 }
 void Resize(){if(frame&&frame.width==Screen.width&&frame.height==Screen.height)return;if(frame){view.targetTexture=previous;frame.Release();Destroy(frame);}frame=new RenderTexture(Mathf.Max(1,Screen.width),Mathf.Max(1,Screen.height),24){name="Day1 retro camera",filterMode=FilterMode.Point};frame.Create();view.targetTexture=frame;output.GetComponentInChildren<RawImage>().texture=frame;}
 void LateUpdate()
 {
     if (!material) return;
     if (output.activeSelf != view.enabled) output.SetActive(view.enabled);
     if (!view.enabled) return;
     Resize();

     bool paused = MenuController.BlocksGameplay || Time.timeScale == 0;
     float comfort = MenuSettings.VisualEffects;
     float interference = 0;
     if (!paused)
     {
         clock += Time.deltaTime;
         remaining = Mathf.Max(0, remaining - Time.deltaTime);
         nextBurst -= Time.deltaTime;
         if (nextBurst <= 0)
         {
             remaining = burstDuration;
             nextBurst = Random.Range(Mathf.Max(1, burstInterval.x), Mathf.Max(2, burstInterval.y));
         }

         float burst = Mathf.Sin(Mathf.Clamp01(remaining / burstDuration) * Mathf.PI);
         float eyeContact = forcedInterferenceStrength * Mathf.Sin(Mathf.Clamp01(eyeContactTime / EyeContactDuration) * Mathf.PI);
         interference = Mathf.Max(Mathf.Max(burst, eyeContact), TickWalkingInterference()) * comfort;
         eyeContactTime = Mathf.Max(0, eyeContactTime - Time.deltaTime);
     }
     else
     {
         walkingBlend = 0;
     }

     material.SetVector("_Retro", new Vector4(pixelHeight, pixelStrength * comfort, interference, clock));
     material.SetFloat("_ShadowLift", shadowLift);
     material.SetFloat("_ScreenGrain", screenGrain * comfort);
 }

 private float TickWalkingInterference()
 {
     if (!controller || !movement) return 0;

     Vector3 velocity = controller.velocity;
     bool walking = movement.enabled && controller.isGrounded &&
         velocity.x * velocity.x + velocity.z * velocity.z > .16f;
     walkingBlend = Mathf.MoveTowards(walkingBlend, walking ? 1 : 0, Time.deltaTime * 8);
     if (walkingBlend <= 0)
     {
         walkingTime = 0;
         return 0;
     }

     walkingTime += Time.deltaTime;
     float pulse = Mathf.Pow(.5f + .5f * Mathf.Sin(walkingTime * 13f), 5);
     return pulse * walkingBlend * walkingInterference;
 }
 void OnDisable(){if(view&&view.targetTexture==frame)view.targetTexture=previous;if(frame){frame.Release();Destroy(frame);}if(material)Destroy(material);if(output)Destroy(output);frame=null;material=null;output=null;remaining=0;walkingBlend=0;walkingTime=0;eyeContactTime=0;}
}
}
