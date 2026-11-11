using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Undertow.EditorTools
{
    public static class ApplyDarkCameraTrial
    {
        private const string Path = "Assets/_Undertow/Art/Blockout/PlayerDarkCameraTrial.asset";
        [MenuItem("Undertow/Camera/Apply dark camera trial (once)")]
        public static void Apply()
        {
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            var scene = EditorSceneManager.OpenScene(BuildInteractionBlockout.ScenePath);
            if (File.Exists(Path)) throw new Exception("Dark camera trial already exists; adjust its Volume weight/profile.");
            var camera = Camera.main;
            var profile = ScriptableObject.CreateInstance<VolumeProfile>();
            var color = profile.Add<ColorAdjustments>();
            color.postExposure.Override(-.45f); color.contrast.Override(12); color.saturation.Override(-30);
            color.colorFilter.Override(new Color(.97f,.98f,.92f,1));
            var white = profile.Add<WhiteBalance>(); white.temperature.Override(-7); white.tint.Override(-8);
            var tone = profile.Add<Tonemapping>(); tone.mode.Override(TonemappingMode.Neutral);
            var grain = profile.Add<FilmGrain>(); grain.type.Override(FilmGrainLookup.Thin1); grain.intensity.Override(.26f); grain.response.Override(.65f);
            var vignette = profile.Add<Vignette>(); vignette.intensity.Override(.25f); vignette.smoothness.Override(.65f);
            var bloom = profile.Add<Bloom>(); bloom.intensity.Override(.08f); bloom.threshold.Override(1.2f);
            var chromatic = profile.Add<ChromaticAberration>(); chromatic.intensity.Override(.025f);
            AssetDatabase.CreateAsset(profile,Path);
            foreach(var component in profile.components) AssetDatabase.AddObjectToAsset(component,profile);
            var go = new GameObject("Camera_DarkTrial");
            go.transform.SetParent(camera.transform,false);
            // Existing Ignore Raycast layer: no project layer edits, no collision objects.
            // Only the player's Volume mask is extended to see this camera look.
            go.layer=2;
            var volume=go.AddComponent<Volume>(); volume.isGlobal=true; volume.priority=20; volume.weight=.85f; volume.sharedProfile=profile;
            var data=camera.GetUniversalAdditionalCameraData(); data.renderPostProcessing=true; data.volumeLayerMask |= 1<<2;
            EditorSceneManager.SaveScene(scene); AssetDatabase.SaveAssets();
            RenderPreviews(); Validate();
        }
        public static void CheckExisting()
        {
            EditorSceneManager.OpenScene(BuildInteractionBlockout.ScenePath);
            RenderPreviews(); Validate();
        }
        public static void Validate()
        {
            var camera=Camera.main; var data=camera.GetUniversalAdditionalCameraData();
            var volume=camera.transform.Find("Camera_DarkTrial").GetComponent<Volume>();
            float weight=volume.weight;
            VolumeManager.instance.Update(camera.transform,data.volumeLayerMask);
            float active=VolumeManager.instance.stack.GetComponent<ColorAdjustments>().postExposure.value;
            volume.weight=0;
            VolumeManager.instance.Update(camera.transform,data.volumeLayerMask);
            float baseline=VolumeManager.instance.stack.GetComponent<ColorAdjustments>().postExposure.value;
            volume.weight=weight;
            if(active>=baseline-.2f || !data.renderPostProcessing) throw new Exception("Camera trial not applied or reset failed.");
            VolumeManager.instance.Update(camera.transform,data.volumeLayerMask);
            InstallDealerModel.Validate();
            Debug.Log($"DARK_CAMERA_VALID: active exposure={active}, baseline={baseline}; weight 0 restores baseline. Dealer and interaction references preserved.");
        }
        public static void RenderPreviews()
        {
            var camera=Camera.main;
            var data=camera.GetUniversalAdditionalCameraData();
            var volume=camera.transform.Find("Camera_DarkTrial").GetComponent<Volume>();
            var oldPosition=camera.transform.position; var oldRotation=camera.transform.rotation;
            var oldTarget=camera.targetTexture; var oldActive=RenderTexture.active; float weight=volume.weight;
            var rt=new RenderTexture(1280,720,24,RenderTextureFormat.ARGBHalf);
            Directory.CreateDirectory("Artifacts/CameraDarkPreview");
            try
            {
                camera.targetTexture=rt;
                foreach (var shot in new[] { ("Home",new Vector3(-23,1.65f,-9.1f),Quaternion.Euler(8,165,0)), ("Alley",new Vector3(8,1.65f,-9),Quaternion.Euler(0,180,0)) })
                {
                    camera.transform.SetPositionAndRotation(shot.Item2,shot.Item3);
                    foreach(var enabled in new[]{false,true})
                    {
                        volume.weight=enabled ? weight : 0;
                        // First render initializes URP's volume component defaults in a fresh batch editor.
                        camera.Render();
                        VolumeManager.instance.Update(camera.transform,data.volumeLayerMask);
                        camera.Render(); RenderTexture.active=rt;
                        var image=new Texture2D(1280,720,TextureFormat.RGB24,false);
                        image.ReadPixels(new Rect(0,0,1280,720),0,0); image.Apply();
                        File.WriteAllBytes("Artifacts/CameraDarkPreview/"+shot.Item1+(enabled ? "-Dark.png" : "-Before.png"),image.EncodeToPNG());
                        UnityEngine.Object.DestroyImmediate(image);
                    }
                }
            }
            finally
            {
                volume.weight=weight; camera.transform.SetPositionAndRotation(oldPosition,oldRotation);
                camera.targetTexture=oldTarget; RenderTexture.active=oldActive; UnityEngine.Object.DestroyImmediate(rt);
            }
        }
    }
}
