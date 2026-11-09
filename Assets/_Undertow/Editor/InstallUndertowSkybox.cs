using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
namespace Undertow.EditorTools {
public static class InstallUndertowSkybox {
 public const string MaterialPath="Assets/_Undertow/Art/Skybox/UndertowOvercast.mat";
 [MenuItem("Undertow/Map/Apply approved skybox to Fix")]
 public static void Apply(){
  if(EditorApplication.isPlayingOrWillChangePlaymode)throw new Exception("Edit Mode required");
  if(!Application.isBatchMode&&!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
  if(File.Exists(MaterialPath))throw new Exception("Skybox already installed; edit material directly");
  var scene=EditorSceneManager.OpenScene(BuildMapFix.ScenePath);
  const string path="Assets/_Undertow/Art/Skybox/UndertowOvercast.png";
  var importer=(TextureImporter)AssetImporter.GetAtPath(path);importer.textureType=TextureImporterType.Default;importer.mipmapEnabled=true;importer.wrapMode=TextureWrapMode.Clamp;importer.filterMode=FilterMode.Trilinear;importer.maxTextureSize=2048;importer.textureCompression=TextureImporterCompression.Uncompressed;importer.SaveAndReimport();
  var shader=Shader.Find("Undertow/Skybox/OvercastPanorama");if(!shader||ShaderUtil.ShaderHasError(shader))throw new Exception("Sky shader failed");
  var material=new Material(shader);material.SetTexture("_MainTex",AssetDatabase.LoadAssetAtPath<Texture2D>(path));material.SetFloat("_Exposure",1.15f);material.SetFloat("_Rotation",35);AssetDatabase.CreateAsset(material,MaterialPath);
  RenderSettings.skybox=material;
  // Keep the established gameplay lighting; the new sky must not rebake or brighten interiors.
  foreach(var camera in UnityEngine.Object.FindObjectsByType<Camera>(FindObjectsSortMode.None))if(camera.CompareTag("MainCamera"))camera.clearFlags=CameraClearFlags.Skybox;
  AssetDatabase.SaveAssets();EditorSceneManager.SaveScene(scene);Capture();Debug.Log("SKYBOX_INSTALL_PASS");
 }
 public static void Capture(){
  Directory.CreateDirectory("Artifacts/Skybox");
  Shot("Street",new Vector3(-23,1.7f,1),new Vector3(8,8,3));
  Shot("Sky",new Vector3(0,16,3),new Vector3(0,32,30));
  Shot("Seam",new Vector3(0,18,3),new Vector3(-25,30,-34));
 }
 static void Shot(string name,Vector3 position,Vector3 target){var go=new GameObject("SkyReviewCamera");var c=go.AddComponent<Camera>();c.enabled=false;c.clearFlags=CameraClearFlags.Skybox;c.transform.position=position;c.transform.LookAt(target);c.fieldOfView=75;c.farClipPlane=220;
  var rt=new RenderTexture(1280,720,24);var old=RenderTexture.active;try{c.targetTexture=rt;c.Render();RenderTexture.active=rt;var t=new Texture2D(1280,720,TextureFormat.RGB24,false);t.ReadPixels(new Rect(0,0,1280,720),0,0);t.Apply();File.WriteAllBytes("Artifacts/Skybox/"+name+".png",t.EncodeToPNG());UnityEngine.Object.DestroyImmediate(t);}finally{RenderTexture.active=old;c.targetTexture=null;rt.Release();UnityEngine.Object.DestroyImmediate(rt);UnityEngine.Object.DestroyImmediate(go);}
 }
}
}
