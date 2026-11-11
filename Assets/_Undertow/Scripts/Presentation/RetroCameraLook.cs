using UnityEngine;
using UnityEngine.UI;
using Undertow.UI;
namespace Undertow.Presentation {
[RequireComponent(typeof(Camera))]
public sealed class RetroCameraLook : MonoBehaviour {
 public Shader shader;
 [Range(240,1080)] public int pixelHeight=480;
 [Range(0,1)] public float pixelStrength=.65f;
 public Vector2 burstInterval=new Vector2(18,35);
 [Range(.05f,.5f)] public float burstDuration=.22f;
 Camera view;RenderTexture frame,previous;Material material;GameObject output;float clock,nextBurst,remaining;
 public bool BurstActive=>remaining>0;
 void OnEnable(){view=GetComponent<Camera>();if(!shader||!shader.isSupported){enabled=false;return;}
 previous=view.targetTexture;material=new Material(shader);output=new GameObject("Retro world image",typeof(Canvas));var canvas=output.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.sortingOrder=-32000;
 var imageObject=new GameObject("World only",typeof(RectTransform),typeof(RawImage));imageObject.transform.SetParent(output.transform,false);var image=imageObject.GetComponent<RawImage>();image.raycastTarget=false;image.material=material;var rect=image.rectTransform;rect.anchorMin=Vector2.zero;rect.anchorMax=Vector2.one;rect.offsetMin=rect.offsetMax=Vector2.zero;
 // Keep a real display camera while the world camera renders to the effect texture.
 var displayObject=new GameObject("Retro display camera",typeof(Camera));displayObject.transform.SetParent(output.transform,false);var display=displayObject.GetComponent<Camera>();display.cullingMask=0;display.clearFlags=CameraClearFlags.SolidColor;display.backgroundColor=Color.black;display.depth=view.depth-1;display.targetDisplay=view.targetDisplay;display.allowHDR=false;display.allowMSAA=false;
 Resize();output.SetActive(view.enabled);nextBurst=Random.Range(burstInterval.x,burstInterval.y);
 }
 void Resize(){if(frame&&frame.width==Screen.width&&frame.height==Screen.height)return;if(frame){view.targetTexture=previous;frame.Release();Destroy(frame);}frame=new RenderTexture(Mathf.Max(1,Screen.width),Mathf.Max(1,Screen.height),24){name="Day1 retro camera",filterMode=FilterMode.Point};frame.Create();view.targetTexture=frame;output.GetComponentInChildren<RawImage>().texture=frame;}
 void Update(){if(!material)return;if(output.activeSelf!=view.enabled)output.SetActive(view.enabled);if(!view.enabled)return;Resize();bool paused=MenuController.BlocksGameplay||Time.timeScale==0;float comfort=MenuSettings.VisualEffects;
 if(!paused){clock+=Time.deltaTime;remaining=Mathf.Max(0,remaining-Time.deltaTime);nextBurst-=Time.deltaTime;if(nextBurst<=0){remaining=burstDuration;nextBurst=Random.Range(Mathf.Max(1,burstInterval.x),Mathf.Max(2,burstInterval.y));}}
 material.SetVector("_Retro",new Vector4(pixelHeight,pixelStrength*comfort,paused?0:Mathf.Sin(Mathf.Clamp01(remaining/burstDuration)*Mathf.PI)*comfort,clock));
 }
 void OnDisable(){if(view&&view.targetTexture==frame)view.targetTexture=previous;if(frame){frame.Release();Destroy(frame);}if(material)Destroy(material);if(output)Destroy(output);frame=null;material=null;output=null;remaining=0;}
}
}
