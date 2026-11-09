using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Undertow.Presentation;
namespace Undertow.EditorTools {
[InitializeOnLoad] public static class UndertowSkyboxChecks {
 static int frames;static double deadline;
 static UndertowSkyboxChecks(){EditorApplication.update+=Tick;}
 public static void Start(){EditorSceneManager.OpenScene(BuildMapFix.ScenePath);SessionState.SetBool("SkyboxChecks",true);EditorApplication.EnterPlaymode();}
 static void Tick(){
  if(!SessionState.GetBool("SkyboxChecks",false))return;
  Application.runInBackground=true;EditorApplication.isPaused=false;EditorApplication.QueuePlayerLoopUpdate();
  if(deadline==0)deadline=EditorApplication.timeSinceStartup+120;
  if(EditorApplication.timeSinceStartup>deadline){Finish(new Exception("Skybox check timeout"));return;}
  if(!EditorApplication.isPlaying||++frames<80)return;
  try{
   var material=AssetDatabase.LoadAssetAtPath<Material>(InstallUndertowSkybox.MaterialPath);
   if(!material||RenderSettings.skybox!=material||!material.mainTexture)throw new Exception("Skybox reference missing");
   if(ShaderUtil.ShaderHasError(material.shader)||!material.shader.isSupported)throw new Exception("Skybox shader invalid");
   if(!Camera.main||Camera.main.clearFlags!=CameraClearFlags.Skybox)throw new Exception("Player camera not rendering skybox");
   var importer=(TextureImporter)AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(material.mainTexture));
   if(!importer.mipmapEnabled||importer.wrapMode!=TextureWrapMode.Clamp)throw new Exception("Texture sampling settings invalid");
   var p=UnityEngine.Object.FindFirstObjectByType<PhasePresentation>();var old=p.Stage;p.SetStage(VisualStage.Search);p.Evaluate(100);
   if(RenderSettings.skybox!=material)throw new Exception("Phase changed skybox");p.SetStage(old);p.Evaluate(100);
   InstallUndertowSkybox.Capture();Debug.Log("SKYBOX_PLAY_PASS: camera, shader, texture, runtime persistence and phase switch");Finish(null);
  }catch(Exception e){Finish(e);}
 }
 static void Finish(Exception e){SessionState.SetBool("SkyboxChecks",false);if(e!=null)Debug.LogException(e);EditorApplication.Exit(e==null?0:1);}
}
}
